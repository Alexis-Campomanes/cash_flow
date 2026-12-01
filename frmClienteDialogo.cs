using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using FarmaciaVentas.Datos;
using FarmaciaVentas.Interfaz;

namespace FarmaciaVentas.Formularios
{
    // Modal para agregar (id = 0) o editar un cliente.
    // Muestra entradas, reglas y salida del requisito de clientes.
    public class frmClienteDialogo : Form
    {
        readonly int _id;
        readonly ComboBox cboTipo = new ComboBox { Location = new Point(30, 150), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
        readonly TextBox txtNumero = new TextBox { Location = new Point(160, 150), Width = 250 };
        readonly TextBox txtNombre = new TextBox { Location = new Point(30, 214), Width = 380 };
        readonly Label lblReglas = new Label
        {
            Location = new Point(30, 268),
            Size = new Size(380, 80),
            ForeColor = Tema.Suave,
            Text = "Entradas: tipo de documento, numero y nombre o razon social.\n" +
                   "Reglas: nombre obligatorio; DNI de 8 digitos; el documento no puede repetirse.\n" +
                   "Salida: el cliente queda registrado y aparece en la lista."
        };
        readonly Button btnGuardar = Tema.Boton("Guardar", Tema.IcoGuardar, Tema.Primario, 30, 380, 180);
        readonly Button btnCancelar = Tema.Boton("Cancelar", Tema.IcoCancelar, Color.FromArgb(100, 116, 139), 230, 380, 180);

        // Mensaje de salida que se muestra al guardar con exito
        public string Mensaje { get; private set; }

        public frmClienteDialogo(int id = 0, string tipo = "DNI", string numero = "", string nombre = "")
        {
            _id = id;
            Text = id == 0 ? "Agregar cliente" : "Editar cliente";
            ClientSize = new Size(440, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Tema.AplicarFormulario(this);

            cboTipo.Items.AddRange(new object[] { "DNI", "RUC", "CE" });
            cboTipo.SelectedItem = tipo;
            if (cboTipo.SelectedIndex < 0) cboTipo.SelectedIndex = 0;
            txtNumero.Text = numero;
            txtNombre.Text = nombre;

            Controls.AddRange(new Control[]
            {
                Tema.Titulo(id == 0 ? "Agregar cliente" : "Editar cliente", 30, 18),
                Tema.Etiqueta("Ingresa el nombre y el documento del cliente.", 30, 58),
                Tema.Etiqueta("Tipo de documento", 30, 128),
                Tema.Etiqueta("Numero de documento", 160, 128),
                Tema.Etiqueta("Nombre / Razon social", 30, 192),
                cboTipo, txtNumero, txtNombre, lblReglas, btnGuardar, btnCancelar
            });

            btnGuardar.Click += (s, e) => Guardar();
            btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
        }

        void Guardar()
        {
            string tipo = cboTipo.SelectedItem.ToString();
            string numero = txtNumero.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            if (numero.Length == 0 || nombre.Length == 0)
            {
                Aviso("Completa el numero de documento y el nombre.");
                return;
            }
            if (tipo == "DNI" && (numero.Length != 8 || !IsDigits(numero)))
            {
                Aviso("El DNI debe tener 8 digitos.");
                return;
            }

            try
            {
                if (_id == 0) Db.InsertarCliente(tipo, numero, nombre);
                else Db.ActualizarCliente(_id, tipo, numero, nombre);
                Mensaje = (_id == 0 ? "Cliente registrado: " : "Cliente actualizado: ") + nombre + " (" + tipo + " " + numero + ")";
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                Aviso(ex.Number == 2627 || ex.Number == 2601
                    ? "Ya existe un cliente con ese numero de documento."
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
