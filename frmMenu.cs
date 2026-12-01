using System.Drawing;
using System.Windows.Forms;
using FarmaciaVentas.Interfaz;
using FarmaciaVentas.Modelos;

namespace FarmaciaVentas.Formularios
{
    public class frmMenu : Form
    {
        readonly Usuario _u;

        // true cuando el usuario elige "Cerrar sesion" (y no "Salir")
        public bool CerrarSesion { get; private set; }

        public frmMenu(Usuario u)
        {
            _u = u;
            Text = "Sistema de Ventas - " + u.Nombre + " (" + u.Rol + ")";
            WindowState = FormWindowState.Maximized;
            Tema.AplicarFormulario(this);

            bool admin = u.Rol == "Administrador";

            var ms = new MenuStrip { BackColor = Color.White, Padding = new Padding(8, 4, 0, 4) };
            var mUsuarios = Item("Usuarios", Tema.IcoUsuarios, Tema.Primario, () => Abrir(new frmUsuarios(_u)));
            var mVentas = Item("Ventas", Tema.IcoVentas, Tema.Primario, () => Abrir(new frmVenta(_u)));
            var mCompras = Item("Compras", Tema.IcoCompras, Tema.Primario, () => Abrir(new frmCompras(_u)));
            var mClientes = Item("Clientes", Tema.IcoClientes, Tema.Primario, () => Abrir(new frmClientes()));
            var mProveedores = Item("Proveedores", Tema.IcoProveedores, Tema.Primario, () => Abrir(new frmProveedores()));
            var mReportes = Item("Reportes", Tema.IcoReportes, Tema.Primario, () => Abrir(new frmReportes()));
            var mAnular = Item("Anular venta", Tema.IcoAnular, Tema.Primario, () => Abrir(new frmAnularVenta(_u)));
            var mCerrarSesion = Item("Cerrar sesion", Tema.IcoLogin, Tema.Suave, CerrarSesionClick);
            var mSalir = Item("Salir", Tema.IcoSalir, Tema.Peligro, () => Close());

            mUsuarios.Enabled = admin;
            mVentas.Enabled = u.Rol != "Quimico Farmaceutico";
            mCompras.Enabled = admin;
            mClientes.Enabled = admin;
            mProveedores.Enabled = admin;
            mReportes.Enabled = admin;
            mAnular.Enabled = admin || u.Rol == "Cajero";

            ms.Items.AddRange(new ToolStripItem[]
            {
                mUsuarios, mVentas, mCompras, mClientes, mProveedores, mReportes, mAnular, mCerrarSesion, mSalir
            });
            MainMenuStrip = ms;
            Controls.Add(ms);

            Controls.Add(Tema.Titulo("Bienvenido, " + u.Nombre, 24, 56));
            Controls.Add(Tema.Etiqueta("Rol: " + u.Rol + "   ·   Selecciona una opcion del menu superior", 26, 98));
        }

        static ToolStripMenuItem Item(string texto, char icono, Color color, System.Action accion)
        {
            var item = new ToolStripMenuItem(texto, Tema.Icono(icono, color, 16));
            item.Click += (s, e) => accion();
            return item;
        }

        void Abrir(Form f)
        {
            f.ShowDialog(this);
        }

        void CerrarSesionClick()
        {
            CerrarSesion = true;
            Close();
        }

    }
}
