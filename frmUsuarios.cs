using System;
using System.Drawing;
using System.Windows.Forms;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Interfaz;
using FarmaciaVentas.Modelos;

namespace FarmaciaVentas.Formularios
{
    public class frmUsuarios : Form
    {
        readonly Usuario _actual;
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

        public frmUsuarios(Usuario actual)
        {
            _actual = actual;
            Text = "Usuarios";
            ClientSize = new Size(880, 510);
            StartPosition = FormStartPosition.CenterParent;
            Tema.AplicarFormulario(this);
            Tema.EstilizarGrilla(grid);

            Controls.AddRange(new Control[]
            {
                Tema.Titulo("Usuarios", 20, 14),
                grid, btnNuevo, btnEditar
            });

            btnNuevo.Click += (s, e) => Nuevo();
            btnEditar.Click += (s, e) => Editar();
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Editar(); };

            Cargar();
        }

        void Cargar()
        {
            grid.DataSource = Db.ListarUsuarios();
            grid.Columns["id_usuario"].Visible = false;
            grid.Columns["id_rol"].Visible = false;
            grid.Columns["nombre"].HeaderText = "Nombre";
            grid.Columns["usuario"].HeaderText = "Usuario";
            grid.Columns["rol"].HeaderText = "Rol";
            grid.Columns["estado"].HeaderText = "Activo";
        }

        void Nuevo()
        {
            using var dlg = new frmUsuarioDialogo(_actual.Id);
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
                MessageBox.Show(this, "Selecciona un usuario de la tabla.", "Atencion",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var f = grid.CurrentRow;
            using var dlg = new frmUsuarioDialogo(
                _actual.Id,
                Convert.ToInt32(f.Cells["id_usuario"].Value),
                f.Cells["nombre"].Value.ToString(),
                f.Cells["usuario"].Value.ToString(),
                Convert.ToInt32(f.Cells["id_rol"].Value),
                Convert.ToBoolean(f.Cells["estado"].Value));
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                Cargar();
                MessageBox.Show(this, dlg.Mensaje, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
