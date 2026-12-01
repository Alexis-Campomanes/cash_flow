using System;
using System.Windows.Forms;
using FarmaciaVentas.Formularios;

namespace FarmaciaVentas
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Cerrar sesion vuelve al login; Salir (o la X de la ventana) termina la aplicacion.
            while (true)
            {
                using var login = new frmLogin();
                if (login.ShowDialog() != DialogResult.OK) return;

                var menu = new frmMenu(login.UsuarioActual);
                Application.Run(menu);
                if (!menu.CerrarSesion) return;
            }
        }
    }
}
