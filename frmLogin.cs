using System;
using System.Drawing;
using System.Windows.Forms;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Interfaz;
using FarmaciaVentas.Modelos;

namespace FarmaciaVentas.Formularios
{
    public class frmLogin : Form
    {
        // Panel izquierdo con la imagen de marca (Recursos\logo.png, embebida en el exe)
        readonly PictureBox imgMarca = new PictureBox
        {
            Location = new Point(0, 0),
            Size = new Size(250, 270),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(65, 105, 226),
            Image = CargarLogo()
        };
        readonly TextBox txtUsuario = new TextBox { Location = new Point(280, 92), Width = 290, Font = Tema.Fuente };
        readonly TextBox txtClave = new TextBox { Location = new Point(280, 152), Width = 290, UseSystemPasswordChar = true, Font = Tema.Fuente };
        readonly Button btnIngresar = Tema.Boton("Ingresar", Tema.IcoLogin, Tema.Primario, 280, 205, 140);
        readonly Button btnCancelar = Tema.Boton("Cancelar", Tema.IcoCancelar, Color.FromArgb(100, 116, 139), 430, 205, 140);

        public Usuario UsuarioActual { get; private set; }

        public frmLogin()
        {
            Text = "Sistema de Ventas - Inicio de sesion";
            ClientSize = new Size(600, 270);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Tema.AplicarFormulario(this);

            Controls.Add(imgMarca);
            Controls.Add(Tema.Titulo("Farmacia Ventas", 280, 20));
            Controls.Add(Tema.Etiqueta("Usuario", 280, 70));
            Controls.Add(txtUsuario);
            Controls.Add(Tema.Etiqueta("Contrasena", 280, 130));
            Controls.Add(txtClave);
            Controls.Add(btnIngresar);
            Controls.Add(btnCancelar);

            btnIngresar.Click += (s, e) => Ingresar();
            btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            AcceptButton = btnIngresar;
            CancelButton = btnCancelar;
        }

        static Image CargarLogo()
        {
            using var stream = typeof(frmLogin).Assembly.GetManifestResourceStream("FarmaciaVentas.logo.png");
            if (stream == null) return null;
            using var copia = Image.FromStream(stream);
            return new Bitmap(copia);
        }

        void Ingresar()
        {
            try
            {
                var u = Db.Login(txtUsuario.Text.Trim(), txtClave.Text);
                if (u == null)
                {
                    MessageBox.Show("Usuario o contrasena incorrectos.", "Acceso denegado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Clear();
                    return;
                }
                UsuarioActual = u;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar a la base de datos:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
