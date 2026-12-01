using System;
using System.Drawing;
using System.Windows.Forms;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Interfaz;

namespace FarmaciaVentas.Formularios
{
    public class frmProveedores : Form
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
        readonly Button btnEstado = Tema.Boton("Activar / Desactivar", Tema.IcoProveedores, Color.FromArgb(100, 116, 139), 340, 450, 200);

        public frmProveedores()
        {
            Text = "Proveedores";
            ClientSize = new Size(880, 510);
            StartPosition = FormStartPosition.CenterParent;
            Tema.AplicarFormulario(this);
            Tema.EstilizarGrilla(grid);

            Controls.AddRange(new Control[]
            {
                Tema.Titulo("Proveedores", 20, 14),
                grid, btnNuevo, btnEditar, btnEstado
            });

            btnNuevo.Click += (s, e) => Nuevo();
            btnEditar.Click += (s, e) => Editar();
            btnEstado.Click += (s, e) => CambiarEstado();
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Editar(); };

            Cargar();
        }

        void Cargar()
        {
            grid.DataSource = Db.ListarProveedores();
            grid.Columns["id_proveedor"].Visible = false;
            grid.Columns["ruc"].HeaderText = "RUC";
            grid.Columns["razon_social"].HeaderText = "Razon social";
            grid.Columns["telefono"].HeaderText = "Telefono";
            grid.Columns["direccion"].HeaderText = "Direccion";
            grid.Columns["estado"].HeaderText = "Activo";
        }

        int IdSeleccionado() =>
            grid.CurrentRow == null ? 0 : Convert.ToInt32(grid.CurrentRow.Cells["id_proveedor"].Value);

        void Nuevo()
        {
            using var dlg = new frmProveedorDialogo();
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
                Aviso("Selecciona un proveedor de la tabla.");
                return;
            }
            var f = grid.CurrentRow;
            using var dlg = new frmProveedorDialogo(
                IdSeleccionado(),
                f.Cells["ruc"].Value.ToString(),
                f.Cells["razon_social"].Value.ToString(),
                f.Cells["telefono"].Value?.ToString() ?? "",
                f.Cells["direccion"].Value?.ToString() ?? "");
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                Cargar();
                MessageBox.Show(this, dlg.Mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Los proveedores no se borran: se desactivan para conservar el historial
        void CambiarEstado()
        {
            if (grid.CurrentRow == null)
            {
                Aviso("Selecciona un proveedor de la tabla.");
                return;
            }
            bool activo = Convert.ToBoolean(grid.CurrentRow.Cells["estado"].Value);
            Db.SetEstadoProveedor(IdSeleccionado(), !activo);
            Cargar();
        }

        void Aviso(string mensaje) =>
            MessageBox.Show(this, mensaje, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
