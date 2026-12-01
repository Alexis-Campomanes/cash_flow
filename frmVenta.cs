using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Modelos;

namespace FarmaciaVentas.Formularios
{
    public class frmVenta : Form
    {
        readonly Usuario _u;
        readonly int _idCaja;
        DataTable _lotes = new DataTable();
        readonly BindingList<ItemCarrito> _carrito = new BindingList<ItemCarrito>();

        readonly TextBox txtBuscar = new TextBox { Location = new Point(10, 32), Width = 400 };
        readonly Button btnBuscar = new Button { Text = "Buscar", Location = new Point(420, 30), Size = new Size(80, 26) };
        readonly DataGridView gridProductos = Grilla(new Point(10, 65), new Size(480, 200));
        readonly DataGridView gridLotes = Grilla(new Point(500, 65), new Size(470, 200));
        readonly NumericUpDown nudCantidad = new NumericUpDown { Location = new Point(75, 275), Width = 70, Minimum = 1, Maximum = 1000, Value = 1 };
        readonly Button btnAgregar = new Button { Text = "Agregar al carrito", Location = new Point(160, 273), Size = new Size(170, 28) };
        readonly Button btnQuitar = new Button { Text = "Quitar item", Location = new Point(340, 273), Size = new Size(120, 28) };
        readonly DataGridView gridCarrito = Grilla(new Point(10, 310), new Size(960, 200));
        readonly ComboBox cboCliente = new ComboBox { Location = new Point(70, 525), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        readonly ComboBox cboMedio = new ComboBox { Location = new Point(450, 525), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
        readonly TextBox txtRecibido = new TextBox { Location = new Point(670, 525), Width = 100 };
        readonly Label lblVuelto = new Label { Location = new Point(790, 528), AutoSize = true };
        readonly Label lblTotal = new Label { Location = new Point(10, 560), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
        readonly Button btnCobrar = new Button { Text = "COBRAR", Location = new Point(500, 560), Size = new Size(200, 40) };
        readonly Button btnCancelar = new Button { Text = "Cancelar venta", Location = new Point(720, 560), Size = new Size(200, 40) };

        public frmVenta(Usuario u)
        {
            _u = u;
            _idCaja = Db.CajaAbierta(u.Id);

            Text = "Nueva venta - " + u.Nombre;
            ClientSize = new Size(990, 620);
            StartPosition = FormStartPosition.CenterParent;

            Controls.AddRange(new Control[]
            {
                Etiqueta("Buscar (nombre, codigo de barras o principio activo):", 10, 10),
                txtBuscar, btnBuscar, gridProductos, gridLotes,
                Etiqueta("Cantidad:", 10, 278), nudCantidad, btnAgregar, btnQuitar, gridCarrito,
                Etiqueta("Cliente:", 10, 528), cboCliente,
                Etiqueta("Medio:", 390, 528), cboMedio,
                Etiqueta("Recibido:", 600, 528), txtRecibido, lblVuelto,
                lblTotal, btnCobrar, btnCancelar
            });

            // Clientes (con opción "Consumidor final" = id 0)
            var clientes = Db.ListarClientes();
            var fila = clientes.NewRow();
            fila["id_cliente"] = 0;
            fila["nombre_razon_social"] = "Consumidor final";
            clientes.Rows.InsertAt(fila, 0);
            cboCliente.DataSource = clientes;
            cboCliente.DisplayMember = "nombre_razon_social";
            cboCliente.ValueMember = "id_cliente";

            cboMedio.Items.AddRange(new object[] { "EFECTIVO", "TARJETA", "YAPE", "PLIN" });
            cboMedio.SelectedIndex = 0;

            gridCarrito.DataSource = _carrito;
            gridProductos.DataSource = Db.BuscarProductos("");

            btnBuscar.Click += (s, e) => BuscarProductos();
            txtBuscar.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BuscarProductos(); };
            gridProductos.SelectionChanged += (s, e) => CargarLotes();
            btnAgregar.Click += (s, e) => AgregarAlCarrito();
            btnQuitar.Click += (s, e) => QuitarItem();
            cboMedio.SelectedIndexChanged += (s, e) => ActualizarVuelto();
            txtRecibido.TextChanged += (s, e) => ActualizarVuelto();
            _carrito.ListChanged += (s, e) => ActualizarTotal();
            btnCobrar.Click += (s, e) => Cobrar();
            btnCancelar.Click += (s, e) => { _carrito.Clear(); txtRecibido.Clear(); };

            if (_idCaja == 0)
            {
                Aviso("El usuario " + u.NombreUsuario + " no tiene una caja abierta. Usa cajero01 o admin.");
                btnAgregar.Enabled = false;
                btnCobrar.Enabled = false;
            }

            ActualizarTotal();
        }

        static DataGridView Grilla(Point ubicacion, Size tamano) => new DataGridView
        {
            Location = ubicacion,
            Size = tamano,
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        static Label Etiqueta(string texto, int x, int y) =>
            new Label { Text = texto, Location = new Point(x, y), AutoSize = true };

        void BuscarProductos()
        {
            gridProductos.DataSource = Db.BuscarProductos(txtBuscar.Text.Trim());
        }

        void CargarLotes()
        {
            if (gridProductos.CurrentRow == null)
            {
                gridLotes.DataSource = null;
                return;
            }
            int idProd = Convert.ToInt32(gridProductos.CurrentRow.Cells["id_producto"].Value);
            _lotes = Db.LotesFEFO(idProd);
            gridLotes.DataSource = _lotes;
        }

        void AgregarAlCarrito()
        {
            if (gridProductos.CurrentRow == null)
            {
                Aviso("Selecciona un producto.");
                return;
            }

            var fila = gridProductos.CurrentRow;
            int idProd = Convert.ToInt32(fila.Cells["id_producto"].Value);
            string nombre = fila.Cells["nombre"].Value.ToString();
            decimal precio = Convert.ToDecimal(fila.Cells["precio"].Value);
            bool receta = Convert.ToBoolean(fila.Cells["requiere_receta"].Value);
            int cantidad = (int)nudCantidad.Value;

            if (receta)
            {
                var r = MessageBox.Show(
                    "Este medicamento requiere receta.\nEl quimico farmaceutico valido la receta?",
                    "Receta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return;
            }

            // Reparto FEFO: primero el lote que vence antes, descontando lo ya reservado en el carrito
            var asignados = new List<ItemCarrito>();
            int resto = cantidad;
            foreach (DataRow lote in _lotes.Rows)
            {
                if (resto == 0) break;
                int idLote = Convert.ToInt32(lote["id_lote"]);
                int stock = Convert.ToInt32(lote["stock_disponible"]);
                int reservado = _carrito.Where(i => i.IdLote == idLote).Sum(i => i.Cantidad);
                int disponible = stock - reservado;
                int tomar = Math.Min(disponible, resto);
                if (tomar <= 0) continue;

                asignados.Add(new ItemCarrito
                {
                    IdLote = idLote,
                    IdProducto = idProd,
                    Producto = nombre,
                    NumeroLote = lote["numero_lote"].ToString(),
                    Cantidad = tomar,
                    PrecioUnitario = precio
                });
                resto -= tomar;
            }

            if (resto > 0)
            {
                Aviso("Stock insuficiente. Disponible para agregar: " + (cantidad - resto) + " unidades.");
                return;
            }

            foreach (var a in asignados) _carrito.Add(a);
        }

        void QuitarItem()
        {
            if (gridCarrito.CurrentRow == null) return;
            _carrito.RemoveAt(gridCarrito.CurrentRow.Index);
        }

        decimal Total() => _carrito.Sum(i => i.Subtotal);

        void ActualizarTotal()
        {
            decimal total = Total();
            lblTotal.Text = "TOTAL: S/ " + total.ToString("0.00");
            btnCobrar.Text = "COBRAR S/ " + total.ToString("0.00");
            ActualizarVuelto();
        }

        void ActualizarVuelto()
        {
            if (cboMedio.SelectedItem?.ToString() != "EFECTIVO" || !decimal.TryParse(txtRecibido.Text, out decimal rec))
            {
                lblVuelto.Text = "";
                return;
            }
            lblVuelto.Text = "Vuelto: S/ " + (rec - Total()).ToString("0.00");
        }

        void Cobrar()
        {
            if (_carrito.Count == 0)
            {
                Aviso("El carrito esta vacio.");
                return;
            }

            string medio = cboMedio.SelectedItem.ToString();
            decimal total = Total();
            decimal recibido = total;
            decimal vuelto = 0;

            if (medio == "EFECTIVO")
            {
                if (!decimal.TryParse(txtRecibido.Text, out recibido) || recibido < total)
                {
                    Aviso("El monto recibido debe ser igual o mayor al total.");
                    return;
                }
                vuelto = recibido - total;
            }

            int idClienteValor = Convert.ToInt32(cboCliente.SelectedValue);
            int? idCliente = idClienteValor == 0 ? (int?)null : idClienteValor;

            try
            {
                int idVenta = Db.RegistrarVenta(_u.Id, _idCaja, idCliente, _carrito.ToList(), medio, recibido, vuelto);
                string detalle = "Venta #" + idVenta + " registrada.\nTotal: S/ " + total.ToString("0.00");
                if (medio == "EFECTIVO") detalle += "\nVuelto: S/ " + vuelto.ToString("0.00");
                MessageBox.Show(detalle, "Venta completada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _carrito.Clear();
                txtRecibido.Clear();
                BuscarProductos();
                CargarLotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo registrar la venta:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static void Aviso(string mensaje) =>
            MessageBox.Show(mensaje, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
