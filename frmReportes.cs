using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Interfaz;

namespace FarmaciaVentas.Formularios
{
    public class frmReportes : Form
    {
        readonly DateTimePicker dtDesde = new DateTimePicker { Location = new Point(20, 76), Width = 160, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30) };
        readonly DateTimePicker dtHasta = new DateTimePicker { Location = new Point(200, 76), Width = 160, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
        readonly Button btnActualizar = Tema.Boton("Actualizar", Tema.IcoRefrescar, Tema.Primario, 380, 72, 160);
        readonly Label lblResumen = new Label { Location = new Point(20, 118), AutoSize = true, Font = Tema.FuenteBoton, ForeColor = Tema.Texto };
        readonly DataGridView grid = new DataGridView
        {
            Location = new Point(20, 150),
            Size = new Size(840, 320),
            ReadOnly = true,
            AllowUserToAddRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        public frmReportes()
        {
            Text = "Reportes de ventas";
            ClientSize = new Size(880, 500);
            StartPosition = FormStartPosition.CenterParent;
            Tema.AplicarFormulario(this);
            Tema.EstilizarGrilla(grid);

            Controls.AddRange(new Control[]
            {
                Tema.Titulo("Reporte de ventas", 20, 14),
                Tema.Etiqueta("Desde", 20, 54),
                Tema.Etiqueta("Hasta", 200, 54),
                dtDesde, dtHasta, btnActualizar, lblResumen, grid
            });

            btnActualizar.Click += (s, e) => Filtrar();
            Filtrar();
        }

        void Filtrar()
        {
            // Filtro inclusivo por dia: fecha >= desde AND fecha < hasta + 1 dia
            string desde = dtDesde.Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string hasta = dtHasta.Value.Date.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            var vista = new DataView(Db.ListarVentas())
            {
                RowFilter = $"fecha >= #{desde}# AND fecha < #{hasta}#",
                Sort = "id_venta DESC"
            };
            grid.DataSource = vista;
            grid.Columns["id_venta"].HeaderText = "Venta";
            grid.Columns["fecha"].HeaderText = "Fecha";
            grid.Columns["fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            grid.Columns["cliente"].HeaderText = "Cliente";
            grid.Columns["total"].HeaderText = "Total (S/)";
            grid.Columns["total"].DefaultCellStyle.Format = "N2";
            grid.Columns["total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns["estado"].HeaderText = "Estado";

            int validas = 0, anuladas = 0;
            decimal total = 0;
            foreach (DataRowView fila in vista)
            {
                if (fila["estado"].ToString() == "ANULADA") anuladas++;
                else
                {
                    validas++;
                    total += Convert.ToDecimal(fila["total"]);
                }
            }
            lblResumen.Text = $"Ventas: {validas}     Total vendido: S/ {total:N2}     Anuladas: {anuladas}";
        }
    }
}
