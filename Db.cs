using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using FarmaciaVentas.Modelos;

namespace FarmaciaVentas.Datos
{
    public static class Db
    {
        // Cambia el servidor si el tuyo es distinto (por ejemplo: solano\SQLEXPRESS)
        public const string Cadena =
            "Data Source=localhost;Initial Catalog=BD_FARMACIA;Integrated Security=True;TrustServerCertificate=True";

        static SqlConnection Conectar()
        {
            var cn = new SqlConnection(Cadena);
            cn.Open();
            return cn;
        }

        static SqlParameter P(string nombre, object valor)
        {
            if (valor is string s && s.Length == 0) valor = null;
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        static DataTable Tabla(string sql, params SqlParameter[] parametros)
        {
            using var cn = Conectar();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddRange(parametros);
            var dt = new DataTable();
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        static int Ejecutar(string sql, params SqlParameter[] parametros)
        {
            using var cn = Conectar();
            using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddRange(parametros);
            return cmd.ExecuteNonQuery();
        }

        // ================= LOGIN =================
        public static Usuario Login(string usuario, string clave)
        {
            using var cn = Conectar();
            using var cmd = new SqlCommand(@"
                SELECT u.id_usuario, u.nombre, u.usuario, r.nombre AS rol
                FROM TBL_USUARIO u
                INNER JOIN TBL_ROL r ON r.id_rol = u.id_rol
                WHERE u.usuario = @usuario
                  AND u.estado = 1
                  AND u.contrasena_hash = HASHBYTES('SHA2_256', u.sal + CONVERT(VARBINARY(256), @clave))", cn);
            cmd.Parameters.Add("@usuario", SqlDbType.VarChar, 50).Value = usuario;
            cmd.Parameters.Add("@clave", SqlDbType.VarChar, 50).Value = clave;
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;
            return new Usuario
            {
                Id = rd.GetInt32(0),
                Nombre = rd.GetString(1),
                NombreUsuario = rd.GetString(2),
                Rol = rd.GetString(3)
            };
        }

        // ================= CLIENTES =================
        public static DataTable ListarClientes() => Tabla(
            "SELECT id_cliente, tipo_documento, numero_documento, nombre_razon_social FROM TBL_CLIENTE ORDER BY nombre_razon_social");

        public static void InsertarCliente(string tipo, string numero, string nombre) => Ejecutar(
            "INSERT INTO TBL_CLIENTE (tipo_documento, numero_documento, nombre_razon_social) VALUES (@t, @n, @r)",
            P("@t", tipo), P("@n", numero), P("@r", nombre));

        public static void ActualizarCliente(int id, string tipo, string numero, string nombre) => Ejecutar(
            "UPDATE TBL_CLIENTE SET tipo_documento = @t, numero_documento = @n, nombre_razon_social = @r WHERE id_cliente = @id",
            P("@t", tipo), P("@n", numero), P("@r", nombre), P("@id", id));

        public static void EliminarCliente(int id) => Ejecutar(
            "DELETE FROM TBL_CLIENTE WHERE id_cliente = @id", P("@id", id));

        // ================= USUARIOS =================
        public static DataTable ListarRoles() =>
            Tabla("SELECT id_rol, nombre FROM TBL_ROL ORDER BY id_rol");

        public static DataTable ListarUsuarios() => Tabla(@"
            SELECT u.id_usuario, u.nombre, u.usuario, u.id_rol, r.nombre AS rol, u.estado
            FROM TBL_USUARIO u
            INNER JOIN TBL_ROL r ON r.id_rol = u.id_rol
            ORDER BY u.id_usuario");

        // La clave se hashea igual que en Login: HASHBYTES('SHA2_256', sal + clave)
        public static void InsertarUsuario(string nombre, string usuario, int idRol, string clave)
        {
            using var cn = Conectar();
            using var cmd = new SqlCommand(@"
                DECLARE @sal VARBINARY(64) = CRYPT_GEN_RANDOM(16);
                INSERT INTO TBL_USUARIO (id_rol, nombre, usuario, contrasena_hash, sal, estado)
                VALUES (@rol, @nombre, @usuario, HASHBYTES('SHA2_256', @sal + CONVERT(VARBINARY(256), @clave)), @sal, 1)", cn);
            cmd.Parameters.Add("@rol", SqlDbType.Int).Value = idRol;
            cmd.Parameters.Add("@nombre", SqlDbType.VarChar, 100).Value = nombre;
            cmd.Parameters.Add("@usuario", SqlDbType.VarChar, 50).Value = usuario;
            cmd.Parameters.Add("@clave", SqlDbType.VarChar, 50).Value = clave;
            cmd.ExecuteNonQuery();
        }

        public static void ActualizarUsuario(int id, string nombre, string usuario, int idRol, bool activo) =>
            Ejecutar(@"UPDATE TBL_USUARIO SET nombre = @nombre, usuario = @usuario, id_rol = @rol, estado = @estado
                       WHERE id_usuario = @id",
                P("@nombre", nombre), P("@usuario", usuario), P("@rol", idRol), P("@estado", activo), P("@id", id));

        public static void CambiarClave(int id, string clave)
        {
            using var cn = Conectar();
            using var cmd = new SqlCommand(@"
                DECLARE @sal VARBINARY(64) = CRYPT_GEN_RANDOM(16);
                UPDATE TBL_USUARIO
                SET sal = @sal, contrasena_hash = HASHBYTES('SHA2_256', @sal + CONVERT(VARBINARY(256), @clave))
                WHERE id_usuario = @id", cn);
            cmd.Parameters.Add("@clave", SqlDbType.VarChar, 50).Value = clave;
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
            cmd.ExecuteNonQuery();
        }

        // ================= PROVEEDORES =================
        public static DataTable ListarProveedores() => Tabla(
            "SELECT id_proveedor, ruc, razon_social, telefono, direccion, estado FROM TBL_PROVEEDOR ORDER BY razon_social");

        public static void InsertarProveedor(string ruc, string razon, string telefono, string direccion) => Ejecutar(
            "INSERT INTO TBL_PROVEEDOR (ruc, razon_social, telefono, direccion) VALUES (@ruc, @raz, @tel, @dir)",
            P("@ruc", ruc), P("@raz", razon), P("@tel", telefono), P("@dir", direccion));

        public static void ActualizarProveedor(int id, string ruc, string razon, string telefono, string direccion) => Ejecutar(
            "UPDATE TBL_PROVEEDOR SET ruc = @ruc, razon_social = @raz, telefono = @tel, direccion = @dir WHERE id_proveedor = @id",
            P("@ruc", ruc), P("@raz", razon), P("@tel", telefono), P("@dir", direccion), P("@id", id));

        public static void SetEstadoProveedor(int id, bool activo) => Ejecutar(
            "UPDATE TBL_PROVEEDOR SET estado = @e WHERE id_proveedor = @id", P("@e", activo), P("@id", id));

        // ================= PRODUCTOS Y LOTES =================
        public static DataTable BuscarProductos(string texto) => Tabla(@"
            SELECT p.id_producto, p.codigo_barras, p.nombre, p.principio_activo, p.precio, p.requiere_receta,
                   ISNULL((SELECT SUM(l.stock_disponible) FROM TBL_LOTE_PRODUCTO l
                           WHERE l.id_producto = p.id_producto
                             AND l.stock_disponible > 0
                             AND l.fecha_vencimiento >= CAST(GETDATE() AS DATE)), 0) AS stock
            FROM TBL_PRODUCTO p
            WHERE p.nombre LIKE @t OR p.codigo_barras LIKE @t OR p.principio_activo LIKE @t
            ORDER BY p.nombre",
            P("@t", "%" + texto + "%"));

        // FEFO: solo lotes con stock y no vencidos, el que vence primero va al inicio
        public static DataTable LotesFEFO(int idProducto) => Tabla(@"
            SELECT id_lote, numero_lote, fecha_vencimiento, stock_disponible
            FROM TBL_LOTE_PRODUCTO
            WHERE id_producto = @p
              AND stock_disponible > 0
              AND fecha_vencimiento >= CAST(GETDATE() AS DATE)
            ORDER BY fecha_vencimiento", P("@p", idProducto));

        // ================= COMPRAS =================
        public static DataTable ListarProductosCompra() =>
            Tabla("SELECT id_producto, nombre FROM TBL_PRODUCTO ORDER BY nombre");

        public static DataTable ListarProveedoresActivos() =>
            Tabla("SELECT id_proveedor, razon_social FROM TBL_PROVEEDOR WHERE estado = 1 ORDER BY razon_social");

        public static DataTable ListarCompras() => Tabla(@"
            SELECT c.id_compra, c.fecha, p.razon_social AS proveedor, u.nombre AS usuario, c.total, c.estado
            FROM TBL_COMPRA c
            INNER JOIN TBL_PROVEEDOR p ON p.id_proveedor = c.id_proveedor
            INNER JOIN TBL_USUARIO u ON u.id_usuario = c.id_usuario
            ORDER BY c.id_compra DESC");

        // Registra la compra y suma el stock a los lotes (todo en una transaccion).
        // Si el lote ya existe para el producto con la misma fecha de vencimiento, se incrementa;
        // si no existe, se crea. Un mismo lote con otra fecha de vencimiento se rechaza.
        public static int RegistrarCompra(int idUsuario, int idProveedor, IList<ItemCompra> items)
        {
            decimal total = items.Sum(i => i.Subtotal);

            using var cn = Conectar();
            using var tx = cn.BeginTransaction();
            try
            {
                int idCompra;
                using (var cmd = new SqlCommand(@"
                    INSERT INTO TBL_COMPRA (id_proveedor, id_usuario, total)
                    OUTPUT INSERTED.id_compra
                    VALUES (@prov, @usu, @total)", cn, tx))
                {
                    cmd.Parameters.Add("@prov", SqlDbType.Int).Value = idProveedor;
                    cmd.Parameters.Add("@usu", SqlDbType.Int).Value = idUsuario;
                    cmd.Parameters.Add("@total", SqlDbType.Decimal).Value = total;
                    idCompra = (int)cmd.ExecuteScalar();
                }

                foreach (var it in items)
                {
                    using (var lote = new SqlCommand(@"
                        UPDATE TBL_LOTE_PRODUCTO
                        SET stock_disponible = stock_disponible + @cant
                        WHERE id_producto = @prod AND numero_lote = @lote AND fecha_vencimiento = @venc;
                        IF @@ROWCOUNT = 0
                        BEGIN
                            IF EXISTS (SELECT 1 FROM TBL_LOTE_PRODUCTO WHERE id_producto = @prod AND numero_lote = @lote)
                                THROW 50001, 'El lote ya existe con otra fecha de vencimiento.', 1;
                            INSERT INTO TBL_LOTE_PRODUCTO (id_producto, numero_lote, fecha_vencimiento, stock_disponible)
                            VALUES (@prod, @lote, @venc, @cant);
                        END", cn, tx))
                    {
                        lote.Parameters.Add("@cant", SqlDbType.Int).Value = it.Cantidad;
                        lote.Parameters.Add("@prod", SqlDbType.Int).Value = it.IdProducto;
                        lote.Parameters.Add("@lote", SqlDbType.VarChar, 30).Value = it.NumeroLote;
                        lote.Parameters.Add("@venc", SqlDbType.Date).Value = it.FechaVencimiento.Date;
                        lote.ExecuteNonQuery();
                    }

                    using (var det = new SqlCommand(@"
                        INSERT INTO TBL_DETALLE_COMPRA (id_compra, id_producto, numero_lote, fecha_vencimiento, cantidad, costo_unitario)
                        VALUES (@compra, @prod, @lote, @venc, @cant, @costo)", cn, tx))
                    {
                        det.Parameters.Add("@compra", SqlDbType.Int).Value = idCompra;
                        det.Parameters.Add("@prod", SqlDbType.Int).Value = it.IdProducto;
                        det.Parameters.Add("@lote", SqlDbType.VarChar, 30).Value = it.NumeroLote;
                        det.Parameters.Add("@venc", SqlDbType.Date).Value = it.FechaVencimiento.Date;
                        det.Parameters.Add("@cant", SqlDbType.Int).Value = it.Cantidad;
                        det.Parameters.Add("@costo", SqlDbType.Decimal).Value = it.CostoUnitario;
                        det.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return idCompra;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        // ================= CAJA =================
        public static int CajaAbierta(int idUsuario)
        {
            var dt = Tabla("SELECT TOP 1 id_caja FROM TBL_CAJA WHERE id_usuario = @u AND estado = 'ABIERTA' ORDER BY id_caja DESC",
                P("@u", idUsuario));
            return dt.Rows.Count == 0 ? 0 : (int)dt.Rows[0][0];
        }

        // ================= VENTAS =================
        public static int RegistrarVenta(int idUsuario, int idCaja, int? idCliente,
            IList<ItemCarrito> items, string medio, decimal recibido, decimal vuelto)
        {
            decimal total = items.Sum(i => i.Subtotal);
            decimal igv = Math.Round(total - total / 1.18m, 2);   // precios con IGV incluido
            decimal subtotal = total - igv;

            using var cn = Conectar();
            using var tx = cn.BeginTransaction();
            try
            {
                int idVenta;
                using (var cmd = new SqlCommand(@"
                    INSERT INTO TBL_VENTA (id_usuario, id_caja, id_cliente, subtotal, igv, total, estado)
                    OUTPUT INSERTED.id_venta
                    VALUES (@usu, @caja, @cli, @sub, @igv, @total, 'COMPLETADA')", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@usu", idUsuario);
                    cmd.Parameters.AddWithValue("@caja", idCaja);
                    cmd.Parameters.AddWithValue("@cli", (object)idCliente ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sub", subtotal);
                    cmd.Parameters.AddWithValue("@igv", igv);
                    cmd.Parameters.AddWithValue("@total", total);
                    idVenta = (int)cmd.ExecuteScalar();
                }

                foreach (var it in items)
                {
                    using (var stock = new SqlCommand(@"
                        UPDATE TBL_LOTE_PRODUCTO
                        SET stock_disponible = stock_disponible - @cant
                        WHERE id_lote = @lote
                          AND stock_disponible >= @cant
                          AND fecha_vencimiento >= CAST(GETDATE() AS DATE)", cn, tx))
                    {
                        stock.Parameters.AddWithValue("@cant", it.Cantidad);
                        stock.Parameters.AddWithValue("@lote", it.IdLote);
                        if (stock.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("Stock insuficiente o lote vencido: " + it.Producto);
                    }

                    using (var det = new SqlCommand(@"
                        INSERT INTO TBL_DETALLE_VENTA (id_venta, id_lote, cantidad, precio_unitario, subtotal)
                        VALUES (@venta, @lote, @cant, @precio, @sub)", cn, tx))
                    {
                        det.Parameters.AddWithValue("@venta", idVenta);
                        det.Parameters.AddWithValue("@lote", it.IdLote);
                        det.Parameters.AddWithValue("@cant", it.Cantidad);
                        det.Parameters.AddWithValue("@precio", it.PrecioUnitario);
                        det.Parameters.AddWithValue("@sub", it.Subtotal);
                        det.ExecuteNonQuery();
                    }
                }

                using (var pago = new SqlCommand(@"
                    INSERT INTO TBL_PAGO (id_venta, medio, monto, monto_recibido, vuelto, estado)
                    VALUES (@venta, @medio, @monto, @rec, @vuelto, 'APROBADO')", cn, tx))
                {
                    pago.Parameters.AddWithValue("@venta", idVenta);
                    pago.Parameters.AddWithValue("@medio", medio);
                    pago.Parameters.AddWithValue("@monto", total);
                    pago.Parameters.AddWithValue("@rec", recibido);
                    pago.Parameters.AddWithValue("@vuelto", vuelto);
                    pago.ExecuteNonQuery();
                }

                tx.Commit();
                return idVenta;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static DataTable ListarVentas() => Tabla(@"
            SELECT v.id_venta, v.fecha, ISNULL(c.nombre_razon_social, 'Consumidor final') AS cliente, v.total, v.estado
            FROM TBL_VENTA v
            LEFT JOIN TBL_CLIENTE c ON c.id_cliente = v.id_cliente
            ORDER BY v.id_venta DESC");

        // Anulación: devuelve el stock de cada lote y marca la venta como ANULADA (todo en una transacción)
        public static void AnularVenta(int idVenta, string motivo)
        {
            using var cn = Conectar();
            using var tx = cn.BeginTransaction();
            try
            {
                string estado;
                using (var chk = new SqlCommand("SELECT estado FROM TBL_VENTA WHERE id_venta = @v", cn, tx))
                {
                    chk.Parameters.AddWithValue("@v", idVenta);
                    estado = chk.ExecuteScalar() as string;
                }
                if (estado != "COMPLETADA")
                    throw new InvalidOperationException("Solo se pueden anular ventas completadas.");

                var detalles = new List<(int lote, int cant)>();
                using (var det = new SqlCommand("SELECT id_lote, cantidad FROM TBL_DETALLE_VENTA WHERE id_venta = @v", cn, tx))
                {
                    det.Parameters.AddWithValue("@v", idVenta);
                    using var rd = det.ExecuteReader();
                    while (rd.Read()) detalles.Add((rd.GetInt32(0), rd.GetInt32(1)));
                }

                foreach (var (lote, cant) in detalles)
                {
                    using var up = new SqlCommand(
                        "UPDATE TBL_LOTE_PRODUCTO SET stock_disponible = stock_disponible + @c WHERE id_lote = @l", cn, tx);
                    up.Parameters.AddWithValue("@c", cant);
                    up.Parameters.AddWithValue("@l", lote);
                    up.ExecuteNonQuery();
                }

                using (var upd = new SqlCommand(
                    "UPDATE TBL_VENTA SET estado = 'ANULADA', motivo_anulacion = @m WHERE id_venta = @v", cn, tx))
                {
                    upd.Parameters.AddWithValue("@m", motivo);
                    upd.Parameters.AddWithValue("@v", idVenta);
                    upd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
