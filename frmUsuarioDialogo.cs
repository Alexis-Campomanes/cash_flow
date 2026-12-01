using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Interfaz;

namespace FarmaciaVentas.Formularios
{
    // Modal para agregar (id = 0) o editar un usuario.
    // Muestra entradas, reglas y salida del requisito de usuarios.
    public class frmUsuarioDialogo : Form
    {
        readonly int _id;
        readonly int _idActual;
        readonly TextBox txtNombre = new TextBox { Location = new Point(30, 120), Width = 380 };
        readonly TextBox txtUsuario = new TextBox { Location = new Point(30, 180), Width = 180 };
        readonly ComboBox cboRol = new ComboBox { Location = new Point(230, 180), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        readonly TextBox txtClave = new TextBox { Location = new Point(30, 240), Width = 240, UseSystemPasswordChar = true };
        readonly CheckBox chkActivo = new CheckBox { Text = "Activo", Location = new Point(300, 242), AutoSize = true, Checked = true };
        readonly Label lblReglas = new Label
        {
            Location = new Point(30, 292),
            Size = new Size(380, 100),
            ForeColor = Tema.Suave,
            Text = "Entradas: nombre, usuario, rol y clave.\n" +
                   "Reglas: usuario sin repetir; clave obligatoria al crear (al editar, vacia = no cambia); no puedes desactivar tu propio usuario.\n" +
                   "Salida: el usuario queda registrado con la clave cifrada y puede iniciar sesion."
        };
        readonly Button btnGuardar = Tema.Boton("Guardar", Tema.IcoGuardar, Tema.Primario, 30, 410, 180);
        readonly Button btnCancelar = Tema.Boton("Cancelar", Tema.IcoCancelar, Color.FromArgb(100, 116, 139), 230, 410, 180);

        // Mensaje de salida que se muestra al guardar con exito
        public string Mensaje { get; private set; }

        public frmUsuarioDialogo(int idActual, int id = 0, string nombre = "", string usuario = "", int idRol = 0, bool activo = true)
        {
            _id = id;
            _idActual = idActual;
            Text = id == 0 ? "Agregar usuario" : "Editar usuario";
            ClientSize = new Size(440, 470);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Tema.AplicarFormulario(this);

            cboRol.DisplayMember = "nombre";
            cboRol.ValueMember = "id_rol";
            cboRol.DataSource = Db.ListarRoles();
            if (idRol > 0) cboRol.SelectedValue = idRol;

            txtNombre.Text = nombre;
            txtUsuario.Text = usuario;
            chkActivo.Checked = activo;

            Controls.AddRange(new Control[]
            {
                Tema.Titulo(id == 0 ? "Agregar usuario" : "Editar usuario", 30, 18),
                Tema.Etiqueta("Ingresa los datos de acceso del usuario.", 30, 58),
                Tema.Etiqueta("Nombre completo", 30, 100),
                Tema.Etiqueta("Usuario", 30, 160),
                Tema.Etiqueta("Rol", 230, 160),
                Tema.Etiqueta(id == 0 ? "Clave" : "Clave (vacia = no cambia)", 30, 220),
                txtNombre, txtUsuario, cboRol, txtClave, chkActivo, lblReglas, btnGuardar, btnCancelar
            });

            btnGuardar.Click += (s, e) => Guardar();
            btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
        }

        void Guardar()
        {
            string nombre = txtNombre.Text.Trim();
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (nombre.Length == 0 || usuario.Length == 0)
            {
                Aviso("Completa el nombre y el usuario.");
                return;
            }
            if (cboRol.SelectedValue == null)
            {
                Aviso("Selecciona un rol.");
                return;
            }
            if (_id == 0 && clave.Length == 0)
            {
                Aviso("El usuario nuevo necesita una clave.");
                return;
            }
            if (_id != 0 && _id == _idActual && !chkActivo.Checked)
            {
                Aviso("No puedes desactivar tu propio usuario.");
                return;
            }

            try
            {
                int rol = Convert.ToInt32(cboRol.SelectedValue);
                if (_id == 0)
                {
                    Db.InsertarUsuario(nombre, usuario, rol, clave);
                }
                else
                {
                    Db.ActualizarUsuario(_id, nombre, usuario, rol, chkActivo.Checked);
                    if (clave.Length > 0) Db.CambiarClave(_id, clave);
                }
                Mensaje = (_id == 0 ? "Usuario registrado: " : "Usuario actualizado: ") + usuario + " (" + cboRol.Text + ")";
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                Aviso(ex.Number == 2627 || ex.Number == 2601
                    ? "Ya existe un usuario con ese nombre de usuario."
                    : ex.Message);
            }
        }

        void Aviso(string mensaje) =>
            MessageBox.Show(this, mensaje, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
