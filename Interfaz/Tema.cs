using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace FarmaciaVentas.Interfaz
{
    // Estilo visual compartido por todos los formularios.
    // Los iconos usan la fuente Segoe MDL2 Assets, incluida en Windows 10/11.
    public static class Tema
    {
        public static readonly Color Primario = Color.FromArgb(15, 118, 110);
        public static readonly Color Peligro = Color.FromArgb(185, 28, 28);
        public static readonly Color Fondo = Color.FromArgb(244, 247, 250);
        public static readonly Color Texto = Color.FromArgb(31, 41, 55);
        public static readonly Color Suave = Color.FromArgb(100, 116, 139);

        public static readonly Font Fuente = new Font("Segoe UI", 10f);
        public static readonly Font FuenteTitulo = new Font("Segoe UI Semibold", 16f);
        public static readonly Font FuenteBoton = new Font("Segoe UI Semibold", 10f);

        const string FuenteIconos = "Segoe MDL2 Assets";

        public const char IcoNuevo = '';
        public const char IcoGuardar = '';
        public const char IcoEliminar = '';
        public const char IcoCancelar = '';
        public const char IcoClientes = '';
        public const char IcoVentas = '';
        public const char IcoAnular = '';
        public const char IcoProveedores = '';
        public const char IcoSalir = '';
        public const char IcoLogin = '';
        public const char IcoUsuarios = '';
        public const char IcoCompras = '';
        public const char IcoReportes = '';
        public const char IcoRefrescar = '';
        public const char IcoEditar = '';

        public static void AplicarFormulario(Form f)
        {
            f.BackColor = Fondo;
            f.Font = Fuente;
            f.ForeColor = Texto;
        }

        public static Image Icono(char glifo, Color color, int tamano = 18)
        {
            var bmp = new Bitmap(tamano, tamano);
            using var g = Graphics.FromImage(bmp);
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using var fuente = new Font(FuenteIconos, tamano * 0.75f, GraphicsUnit.Pixel);
            using var pincel = new SolidBrush(color);
            using var formato = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(glifo.ToString(), fuente, pincel, new RectangleF(0, 0, tamano, tamano), formato);
            return bmp;
        }

        public static Button Boton(string texto, char icono, Color fondo, int x, int y, int ancho = 150)
        {
            var b = new Button
            {
                Text = texto,
                Image = Icono(icono, Color.White, 18),
                ImageAlign = ContentAlignment.MiddleCenter,
                TextAlign = ContentAlignment.MiddleCenter,
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Location = new Point(x, y),
                Size = new Size(ancho, 38),
                BackColor = fondo,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = FuenteBoton,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(fondo, 0.1f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(fondo, 0.2f);
            return b;
        }

        public static Label Titulo(string texto, int x, int y) =>
            new Label { Text = texto, Font = FuenteTitulo, ForeColor = Primario, AutoSize = true, Location = new Point(x, y) };

        public static Label Etiqueta(string texto, int x, int y) =>
            new Label { Text = texto, ForeColor = Suave, AutoSize = true, Location = new Point(x, y) };

        public static void EstilizarGrilla(DataGridView g)
        {
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Color.FromArgb(226, 232, 240);
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 36;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primario;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = FuenteBoton;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 240, 236);
            g.DefaultCellStyle.SelectionForeColor = Texto;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            g.RowTemplate.Height = 30;
        }
    }
}
