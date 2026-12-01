using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Interfaz;

namespace FarmaciaVentas.Formularios
{
    // Modal para agregar (id = 0) o editar un proveedor.
    // Muestra entradas, reglas y salida del requisito de proveedores.
    public class frmProveedorDialogo : Form
    {
        readonly int _id;
        readonly TextBox txtRuc = new TextBox { Location = new Point(30, 120), Width = 200 };
        readonly TextBox txtRazon = new TextBox { Location = new Point(30, 180), Width = 420 };
        readonly TextBox txtTelefono = new TextBox { Location = new Point(30, 240), Width = 190 };
        readonly TextBox txtDireccion = new TextBox { Location = new Point(250, 240), Width = 200 };
        readonly Label lblReglas = new Label
        {
            Location = new Point(30, 292),
            Size = new Size(420, 80),
            ForeColor = Tema.Suave,
            Text = "Entradas: RUC, razon social, telefono y direccion.\n" +
                   "Reglas: RUC de 11 digitos y sin repetir; razon social obligatoria; telefono y direccion opcionales.\n" +
                   "Salida: el proveedor queda registrado como activo y aparece en la lista."
        };
        readonly Button btnGuardar = Tema.Boton("Guardar", Tema.IcoGuardar, Tema.Primario, 30, 400, 200);
        readonly Button btnCancelar = Tema.Boton("Cancelar", Tema.IcoCancelar, Color.FromArgb(100, 116, 139), 250, 400, 200);

        // Mensaje de salida que se muestra al guardar con exito
        public string Mensaje { get; private set; }

        public frmProveedorDialogo(int id = 0, string ruc = "", string razon = "", string telefono = "", string direccion = "")
        {
            _id = id;
            Text = id == 0 ? "Agregar proveedor" : "Editar proveedor";
            ClientSize = new Size(480, 460);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Tema.AplicarFormulario(this);

            txtRuc.Text = ruc;
            txtRazon.Text = razon;
            txtTelefono.Text = telefono;
            txtDireccion.Text = direccion;

            Controls.AddRange(new Control[]
            {
                Tema.Titulo(id == 0 ? "Agregar proveedor" : "Editar proveedor", 30, 18),
                Tema.Etiqueta("Ingresa el RUC y la razon social del proveedor.", 30, 58),
                Tema.Etiqueta("RUC (11 digitos)", 30, 100),
                Tema.Etiqueta("Razon social", 30, 160),
                Tema.Etiqueta("Telefono", 30, 220),
                Tema.Etiqueta("Direccion", 250, 220),
                txtRuc, txtRazon, txtTelefono, txtDireccion, lblReglas, btnGuardar, btnCancelar
            });

            btnGuardar.Click += (s, e) => Guardar();
            btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
        }

        void Guardar()
        {
            string ruc = txtRuc.Text.Trim();
            string razon = txtRazon.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string direccion = txtDireccion.Text.Trim();

            if (ruc.Length != 11 || !IsDigits(ruc) || razon.Length == 0)
            {
                Aviso("El RUC debe tener 11 digitos y la razon social es obligatoria.");
                return;
            }

            try
            {
                if (_id == 0) Db.InsertarProveedor(ruc, razon, telefono, direccion);
                else Db.ActualizarProveedor(_id, ruc, razon, telefono, direccion);
                Mensaje = (_id == 0 ? "Proveedor registrado: " : "Proveedor actualizado: ") + razon + " (RUC " + ruc + ")";
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                Aviso(ex.Number == 2627 || ex.Number == 2601
                    ? "Ya existe un proveedor con ese RUC."
                    : ex.Message);
            }
        }

        static bool IsDigits(string s)
        {
            foreach (char c in s) if (!char.IsDigit(c)) return false;
            return true;
        }

        void Aviso(string mensaje) =>
            MessageBox.Show(this, mensaje, "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
