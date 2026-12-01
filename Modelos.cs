using System;

namespace FarmaciaVentas.Modelos
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string NombreUsuario { get; set; }
        public string Rol { get; set; }
    }

    public class ItemCompra
    {
        public int IdProducto { get; set; }
        public string Producto { get; set; }
        public string NumeroLote { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int Cantidad { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal Subtotal => Cantidad * CostoUnitario;
    }

    public class ItemCarrito
    {
        public int IdLote { get; set; }
        public int IdProducto { get; set; }
        public string Producto { get; set; }
        public string NumeroLote { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
