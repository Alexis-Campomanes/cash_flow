using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Interfaz;
using FarmaciaVentas.Modelos;

namespace FarmaciaVentas.Formularios
{
    // Registro de compras: cada producto comprado suma stock a un lote.
    public class frmCompras : Form
    {
        readonly Usuario _u;
        readonly BindingList<ItemCompra> _items = new BindingList<ItemCompra>();

        readonly ComboBox cboProveedor = new ComboBox { Location = new Point(20, 76), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
        readonly ComboBox cboProducto = new ComboBox { Location = new Point(20, 140), Width = 290, DropDownStyle = ComboBoxStyle.DropDownList };
        readonly TextBox txtLote = new TextBox { Location = new Point(330, 140), Width = 120, MaxLength = 30 };
        readonly DateTimePicker dtVence = new DateTimePicker
        {
            Location = new Point(470, 140), Width = 150, Format = DateTimePickerFormat.Short,
            MinDate = DateTime.Today.AddDays(1), Value = DateTime.Today.AddYears(1)
        };
        readonly NumericUpDown numCantidad = new NumericUpDown { Location = new Point(640, 140), Width = 90, Minimum = 1, Maximum = 100000, Value = 1 };
        readonly NumericUpDown numCosto = new NumericUpDown { Location = new Point(750, 140), Width = 100, DecimalPlaces = 2, Maximum = 100000, Minimum = 0 };
        readonly Button btnAgregar = Tema.Boton("Agregar", Tema.IcoNuevo, Tema.Primario, 870, 133, 110);
        readonly DataGridView grid = new DataGridView
        {
            Location = new Point(20, 190),
            Size = new Size(960, 250),
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        readonly Button btnQuitar = Tema.Boton("Quitar", Tema.IcoEliminar, Tema.Peligro, 20, 452, 140);
        readonly Label lblTotal = new Label { Location = new Point(400, 460), AutoSize = true, Font = Tema.FuenteTitulo, ForeColor = Tema.Texto };
        readonly Button btnRegistrar = Tema.Boton("Registrar compra", Tema.IcoGuardar, Tema.Primario, 730, 452, 250);
        readonly Label lblReglas = new Label
        {
            Location = new Point(20, 510),
            Size = new Size(960, 70),
            ForeColor = Tema.Suave,
            Text = "Entradas: proveedor, producto, lote, vencimiento, cantidad y costo unitario.\n" +
                   "Reglas: proveedor activo; al menos un producto; cantidad mayor a 0; vencimiento futuro; el lote suma stock si ya existe con la misma fecha.\n" +
                   "Salida: compra registrada y stock actualizado por lote."
        };

        public frmCompras(Usuario u)
        {
            _u = u;
            Text = "Compras";
            ClientSize = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterParent;
            Tema.AplicarFormulario(this);
            Tema.EstilizarGrilla(grid);

            cboProveedor.DisplayMember = "razon_social";
            cboProveedor.ValueMember = "id_proveedor";
            cboProveedor.DataSource = Db.ListarProveedoresActivos();
            cboProducto.DisplayMember = "nombre";
            cboProducto.ValueMember = "id_producto";
            cboProducto.DataSource = Db.ListarProductosCompra();

            // Columnas explicitas: con una lista vacia la grilla no las genera sola
            grid.AutoGenerateColumns = false;
            grid.Columns.Add(Columna("Producto", "Producto", fill: true));
            grid.Columns.Add(Columna("NumeroLote", "Lote"));
            grid.Columns.Add(Columna("FechaVencimiento", "Vence", "dd/MM/yyyy"));
            grid.Columns.Add(Columna("Cantidad", "Cantidad"));
            grid.Columns.Add(Columna("CostoUnitario", "Costo unit. (S/)", "N2"));
            grid.Columns.Add(Columna("Subtotal", "Subtotal (S/)", "N2"));
            grid.DataSource = _items;

            Controls.AddRange(new Control[]
            {
                Tema.Titulo("Compras", 20, 14),
                Tema.Etiqueta("Proveedor", 20, 56),
                Tema.Etiqueta("Producto", 20, 120),
                Tema.Etiqueta("Lote", 330, 120),
                Tema.Etiqueta("Vencimiento", 470, 120),
                Tema.Etiqueta("Cantidad", 640, 120),
                Tema.Etiqueta("Costo unit. (S/)", 750, 120),
                cboProveedor, cboProducto, txtLote, dtVence, numCantidad, numCosto, btnAgregar,
                grid, btnQuitar, lblTotal, btnRegistrar, lblReglas
            });

            btnAgregar.Click += (s, e) => Agregar();
            btnQuitar.Click += (s, e) => Quitar();
            btnRegistrar.Click += (s, e) => Registrar();
            _items.ListChanged += (s, e) => ActualizarTotal();
            ActualizarTotal();
        }

        static DataGridViewTextBoxColumn Columna(string propiedad, string titulo, string formato = null, bool fill = false)
        {
            var c = new DataGridViewTextBoxColumn { DataPropertyName = propiedad, HeaderText = titulo, Name = propiedad };
            if (formato != null) c.DefaultCellStyle.Format = formato;
            if (fill) c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            return c;
        }

        void Agregar()
        {
            string lote = txtLote.Text.Trim();
            if (cboProducto.SelectedValue == null) { Aviso("Selecciona un producto."); return; }
            if (lote.Length == 0) { Aviso("Escribe el numero de lote."); return; }
            if (dtVence.Value.Date <= DateTime.Today) { Aviso("La fecha de vencimiento debe ser futura."); return; }

            int idProducto = Convert.ToInt32(cboProducto.SelectedValue);
            var existente = _items.FirstOrDefault(i =>
                i.IdProducto == idProducto && i.NumeroLote.Equals(lote, StringComparison.OrdinalIgnoreCase));
            if (existente != null && existente.FechaVencimiento.Date != dtVence.Value.Date)
            {
                Aviso("Ese lote ya esta en la compra con otra fecha de vencimiento.");
                return;
            }

            _items.Add(new ItemCompra
            {
                IdProducto = idProducto,
                Producto = cboProducto.Text,
                NumeroLote = lote,
                FechaVencimiento = dtVence.Value.Date,
                Cantidad = (int)numCantidad.Value,
                CostoUnitario = numCosto.Value
            });
            txtLote.Clear();
            numCantidad.Value = 1;
            numCosto.Value = 0;
            txtLote.Focus();
        }

        void Quitar()
        {
            if (grid.CurrentRow == null) { Aviso("Selecciona un producto de la lista."); return; }
            _items.RemoveAt(grid.CurrentRow.Index);
        }

        void ActualizarTotal() =>
            lblTotal.Text = "Total: S/ " + _items.Sum(i => i.Subtotal).ToString("N2");

        void Registrar()
        {
            if (cboProveedor.SelectedValue == null)
            {
                Aviso("No hay un proveedor activo seleccionado. Activa o agrega un proveedor primero.");
                return;
            }
            if (_items.Count == 0) { Aviso("Agrega al menos un producto a la compra."); return; }

            try
            {
                int id = Db.RegistrarCompra(_u.Id, Convert.ToInt32(cboProveedor.SelectedValue), _items.ToList());
                MessageBox.Show(this,
                    "Compra N° " + id + " registrada.\nProveedor: " + cboProveedor.Text +
                    "\nTotal: S/ " + _items.Sum(i => i.Subtotal).ToString("N2") +
                    "\nEl stock de los lotes fue actualizado.",
                    "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _items.Clear();
            }
            catch (SqlException ex)
            {
                Aviso(ex.Message);
            }
        }

        void Aviso(string mensaje) =>
            MessageBox.Show(this, mensaje, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
