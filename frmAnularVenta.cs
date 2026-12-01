using System;
using System.Drawing;
using System.Windows.Forms;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Modelos;

namespace FarmaciaVentas.Formularios
{
    public class frmAnularVenta : Form
    {
        readonly Usuario _u;
        readonly DataGridView grid = new DataGridView
        {
            Location = new Point(10, 10),
            Size = new Size(860, 380),
            ReadOnly = true,
            AllowUserToAddRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        readonly Label lblMotivo = new Label { Text = "Motivo de anulacion:", Location = new Point(10, 405), AutoSize = true };
        readonly TextBox txtMotivo = new TextBox { Location = new Point(150, 402), Width = 480 };
        readonly Button btnAnular = new Button { Text = "ANULAR VENTA", Location = new Point(10, 440), Size = new Size(200, 36) };
        readonly Button btnRefrescar = new Button { Text = "Actualizar", Location = new Point(230, 440), Size = new Size(140, 36) };

        public frmAnularVenta(Usuario u)
        {
            _u = u;
            Text = "Anular venta - " + u.Nombre;
            ClientSize = new Size(880, 490);
            StartPosition = FormStartPosition.CenterParent;

            Controls.AddRange(new Control[] { grid, lblMotivo, txtMotivo, btnAnular, btnRefrescar });

            btnAnular.Click += (s, e) => Anular();
            btnRefrescar.Click += (s, e) => Cargar();
            Cargar();
        }

        void Cargar()
        {
            grid.DataSource = Db.ListarVentas();
        }

        void Anular()
        {
            if (grid.CurrentRow == null)
            {
                Aviso("Selecciona una venta de la tabla.");
                return;
            }

            int idVenta = Convert.ToInt32(grid.CurrentRow.Cells["id_venta"].Value);
            string estado = grid.CurrentRow.Cells["estado"].Value.ToString();

            if (estado != "COMPLETADA")
            {
                Aviso("Solo se pueden anular ventas completadas. Esta venta esta " + estado + ".");
                return;
            }
            if (txtMotivo.Text.Trim().Length == 0)
            {
                Aviso("Escribe el motivo de la anulacion.");
                return;
            }
            if (MessageBox.Show("Anular la venta #" + idVenta + "?\nEl stock volvera a los lotes.",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Db.AnularVenta(idVenta, txtMotivo.Text.Trim());
                MessageBox.Show("Venta #" + idVenta + " anulada y stock devuelto.", "Listo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMotivo.Clear();
                Cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo anular la venta:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static void Aviso(string mensaje) =>
            MessageBox.Show(mensaje, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
