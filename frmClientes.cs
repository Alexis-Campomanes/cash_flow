using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Interfaz;

namespace FarmaciaVentas.Formularios
{
    public class frmClientes : Form
    {
        readonly DataGridView grid = new DataGridView
        {
            Location = new Point(20, 56),
            Size = new Size(840, 380),
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        readonly Button btnNuevo = Tema.Boton("Nuevo", Tema.IcoNuevo, Tema.Primario, 20, 450);
        readonly Button btnEditar = Tema.Boton("Editar", Tema.IcoEditar, Tema.Primario, 180, 450);
        readonly Button btnEliminar = Tema.Boton("Eliminar", Tema.IcoEliminar, Tema.Peligro, 340, 450);

        public frmClientes()
        {
            Text = "Clientes";
            ClientSize = new Size(880, 510);
            StartPosition = FormStartPosition.CenterParent;
            Tema.AplicarFormulario(this);
            Tema.EstilizarGrilla(grid);

            Controls.AddRange(new Control[]
            {
                Tema.Titulo("Clientes", 20, 14),
                grid, btnNuevo, btnEditar, btnEliminar
            });

            btnNuevo.Click += (s, e) => Nuevo();
            btnEditar.Click += (s, e) => Editar();
            btnEliminar.Click += (s, e) => Eliminar();
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Editar(); };

            Cargar();
        }

        void Cargar()
        {
            grid.DataSource = Db.ListarClientes();
            grid.Columns["id_cliente"].Visible = false;
            grid.Columns["tipo_documento"].HeaderText = "Tipo";
            grid.Columns["numero_documento"].HeaderText = "Documento";
            grid.Columns["nombre_razon_social"].HeaderText = "Nombre / Razon social";
        }

        int IdSeleccionado() =>
            grid.CurrentRow == null ? 0 : Convert.ToInt32(grid.CurrentRow.Cells["id_cliente"].Value);

        void Nuevo()
        {
            using var dlg = new frmClienteDialogo();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                Cargar();
                MessageBox.Show(this, dlg.Mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void Editar()
        {
            if (grid.CurrentRow == null)
            {
                Aviso("Selecciona un cliente de la tabla.");
                return;
            }
            var f = grid.CurrentRow;
            using var dlg = new frmClienteDialogo(
                IdSeleccionado(),
                f.Cells["tipo_documento"].Value.ToString(),
                f.Cells["numero_documento"].Value.ToString(),
                f.Cells["nombre_razon_social"].Value.ToString());
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                Cargar();
                MessageBox.Show(this, dlg.Mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void Eliminar()
        {
            int id = IdSeleccionado();
            if (id == 0)
            {
                Aviso("Selecciona un cliente de la tabla.");
                return;
            }
            if (MessageBox.Show(this, "Eliminar el cliente seleccionado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Db.EliminarCliente(id);
                Cargar();
            }
            catch (SqlException)
            {
                Aviso("No se puede eliminar: el cliente tiene ventas registradas.");
            }
        }

        void Aviso(string mensaje) =>
            MessageBox.Show(this, mensaje, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
