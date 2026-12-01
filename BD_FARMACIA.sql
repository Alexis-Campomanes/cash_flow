-- =============================================================
-- BD_FARMACIA: modelo del informe (11 tablas) + TBL_PROVEEDOR
-- + columna motivo_anulacion (extensión) + datos dummy
-- Ejecutar completo en SQL Server Management Studio (una sola vez)
-- Contraseña de todos los usuarios de prueba: 1234
-- =============================================================
IF DB_ID('BD_FARMACIA') IS NULL CREATE DATABASE BD_FARMACIA;
GO
USE BD_FARMACIA;
GO

CREATE TABLE TBL_ROL (
    id_rol  INT IDENTITY(1,1) PRIMARY KEY,
    nombre  VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE TBL_USUARIO (
    id_usuario      INT IDENTITY(1,1) PRIMARY KEY,
    id_rol          INT NOT NULL REFERENCES TBL_ROL(id_rol),
    nombre          VARCHAR(100) NOT NULL,
    usuario         VARCHAR(50) NOT NULL UNIQUE,
    contrasena_hash VARBINARY(256) NOT NULL,
    sal             VARBINARY(64) NOT NULL,
    estado          BIT NOT NULL DEFAULT 1
);

CREATE TABLE TBL_CAJA (
    id_caja         INT IDENTITY(1,1) PRIMARY KEY,
    id_usuario      INT NOT NULL REFERENCES TBL_USUARIO(id_usuario),
    fecha_apertura  DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    fecha_cierre    DATETIME2 NULL,
    monto_inicial   DECIMAL(10,2) NOT NULL DEFAULT 0,
    monto_contado   DECIMAL(10,2) NULL,
    estado          VARCHAR(10) NOT NULL DEFAULT 'ABIERTA' CHECK (estado IN ('ABIERTA','CERRADA'))
);

CREATE TABLE TBL_CLIENTE (
    id_cliente          INT IDENTITY(1,1) PRIMARY KEY,
    tipo_documento      VARCHAR(5) NOT NULL CHECK (tipo_documento IN ('DNI','RUC','CE')),
    numero_documento    VARCHAR(15) NOT NULL UNIQUE,
    nombre_razon_social VARCHAR(150) NOT NULL
);

CREATE TABLE TBL_PRODUCTO (
    id_producto     INT IDENTITY(1,1) PRIMARY KEY,
    codigo_barras   VARCHAR(20) UNIQUE,
    nombre          VARCHAR(120) NOT NULL,
    principio_activo VARCHAR(120),
    presentacion    VARCHAR(80),
    precio          DECIMAL(10,2) NOT NULL CHECK (precio >= 0),
    afecto_igv      BIT NOT NULL DEFAULT 1,
    requiere_receta BIT NOT NULL DEFAULT 0
);

CREATE TABLE TBL_LOTE_PRODUCTO (
    id_lote           INT IDENTITY(1,1) PRIMARY KEY,
    id_producto       INT NOT NULL REFERENCES TBL_PRODUCTO(id_producto),
    numero_lote       VARCHAR(30) NOT NULL,
    fecha_vencimiento DATE NOT NULL,
    stock_disponible  INT NOT NULL CHECK (stock_disponible >= 0),
    CONSTRAINT UQ_LOTE UNIQUE (id_producto, numero_lote)
);

CREATE TABLE TBL_VENTA (
    id_venta          INT IDENTITY(1,1) PRIMARY KEY,
    id_usuario        INT NOT NULL REFERENCES TBL_USUARIO(id_usuario),
    id_caja           INT NOT NULL REFERENCES TBL_CAJA(id_caja),
    id_cliente        INT NULL REFERENCES TBL_CLIENTE(id_cliente),
    fecha             DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    subtotal          DECIMAL(10,2) NOT NULL DEFAULT 0,
    igv               DECIMAL(10,2) NOT NULL DEFAULT 0,
    descuento         DECIMAL(10,2) NOT NULL DEFAULT 0,
    motivo_descuento  VARCHAR(200) NULL,
    total             DECIMAL(10,2) NOT NULL DEFAULT 0,
    estado            VARCHAR(12) NOT NULL DEFAULT 'PENDIENTE'
                      CHECK (estado IN ('PENDIENTE','COMPLETADA','ANULADA')),
    motivo_anulacion  VARCHAR(200) NULL          -- extensión: motivo de la anulación
);

CREATE TABLE TBL_DETALLE_VENTA (
    id_detalle      INT IDENTITY(1,1) PRIMARY KEY,
    id_venta        INT NOT NULL REFERENCES TBL_VENTA(id_venta),
    id_lote         INT NOT NULL REFERENCES TBL_LOTE_PRODUCTO(id_lote),
    cantidad        INT NOT NULL CHECK (cantidad > 0),
    precio_unitario DECIMAL(10,2) NOT NULL,
    subtotal        DECIMAL(10,2) NOT NULL
);

CREATE TABLE TBL_VALIDACION_RECETA (
    id_validacion INT IDENTITY(1,1) PRIMARY KEY,
    id_detalle    INT NOT NULL REFERENCES TBL_DETALLE_VENTA(id_detalle),
    id_usuario_qf INT NOT NULL REFERENCES TBL_USUARIO(id_usuario),
    numero_receta VARCHAR(30) NULL,
    fecha         DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    resultado     VARCHAR(10) NOT NULL CHECK (resultado IN ('APROBADA','RECHAZADA'))
);

CREATE TABLE TBL_PAGO (
    id_pago         INT IDENTITY(1,1) PRIMARY KEY,
    id_venta        INT NOT NULL REFERENCES TBL_VENTA(id_venta),
    medio           VARCHAR(10) NOT NULL CHECK (medio IN ('EFECTIVO','TARJETA','YAPE','PLIN')),
    monto           DECIMAL(10,2) NOT NULL CHECK (monto > 0),
    monto_recibido  DECIMAL(10,2) NULL,
    vuelto          DECIMAL(10,2) NULL,
    codigo_operacion VARCHAR(50) NULL,
    estado          VARCHAR(10) NOT NULL DEFAULT 'PENDIENTE'
                    CHECK (estado IN ('PENDIENTE','APROBADO','RECHAZADO'))
);

CREATE TABLE TBL_COMPROBANTE (
    id_comprobante INT IDENTITY(1,1) PRIMARY KEY,
    id_venta       INT NOT NULL UNIQUE REFERENCES TBL_VENTA(id_venta),
    tipo           VARCHAR(8) NOT NULL CHECK (tipo IN ('BOLETA','FACTURA')),
    serie          CHAR(4) NOT NULL,
    numero         INT NOT NULL,
    fecha_emision  DATETIME2 NULL,
    estado         VARCHAR(10) NOT NULL DEFAULT 'PENDIENTE' CHECK (estado IN ('PENDIENTE','EMITIDO','ERROR')),
    intentos       INT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_SERIE_NUMERO UNIQUE (serie, numero)
);

-- Extensión: proveedores (no está en el diagrama del informe)
CREATE TABLE TBL_PROVEEDOR (
    id_proveedor INT IDENTITY(1,1) PRIMARY KEY,
    ruc          VARCHAR(11) NOT NULL UNIQUE,
    razon_social VARCHAR(150) NOT NULL,
    telefono     VARCHAR(20) NULL,
    direccion    VARCHAR(200) NULL,
    estado       BIT NOT NULL DEFAULT 1
);
GO

-- ================= DATOS DUMMY =================
INSERT INTO TBL_ROL (nombre) VALUES ('Cajero'), ('Quimico Farmaceutico'), ('Administrador');

-- Contraseña 1234 para todos (hash SHA2_256 con sal)
INSERT INTO TBL_USUARIO (id_rol, nombre, usuario, contrasena_hash, sal, estado) VALUES
(3, 'Administrador',  'admin',      HASHBYTES('SHA2_256', CONVERT(VARBINARY(64),'sal1') + CONVERT(VARBINARY(256),'1234')), CONVERT(VARBINARY(64),'sal1'), 1),
(1, 'Cajero Uno',     'cajero01',   HASHBYTES('SHA2_256', CONVERT(VARBINARY(64),'sal2') + CONVERT(VARBINARY(256),'1234')), CONVERT(VARBINARY(64),'sal2'), 1),
(2, 'Quimico Demo',   'quimico01',  HASHBYTES('SHA2_256', CONVERT(VARBINARY(64),'sal3') + CONVERT(VARBINARY(256),'1234')), CONVERT(VARBINARY(64),'sal3'), 1);

INSERT INTO TBL_CAJA (id_usuario, monto_inicial, estado) VALUES (1, 100, 'ABIERTA'), (2, 100, 'ABIERTA');

INSERT INTO TBL_CLIENTE (tipo_documento, numero_documento, nombre_razon_social) VALUES
('DNI', '12345678', 'Juan Perez Quispe'),
('DNI', '87654321', 'Maria Lopez Ruiz'),
('RUC', '20456789123', 'Clinica Demo SAC');

INSERT INTO TBL_PRODUCTO (codigo_barras, nombre, principio_activo, presentacion, precio, afecto_igv, requiere_receta) VALUES
('7750000000011', 'Paracetamol 500 mg', 'Paracetamol', 'Caja x 10 tabletas', 3.50, 1, 0),
('7750000000028', 'Amoxicilina 500 mg', 'Amoxicilina', 'Caja x 12 capsulas', 6.00, 1, 1),
('7750000000035', 'Ibuprofeno 400 mg', 'Ibuprofeno', 'Caja x 10 tabletas', 2.50, 1, 0),
('7750000000042', 'Omeprazol 20 mg', 'Omeprazol', 'Caja x 14 capsulas', 4.20, 1, 0),
('7750000000059', 'Vitamina C 1 g', 'Acido ascorbico', 'Tubo x 10 tabletas', 12.00, 1, 0),
('7750000000066', 'Loratadina 10 mg', 'Loratadina', 'Caja x 10 tabletas', 3.00, 1, 0);

-- Lote L2310 ya vencido (se bloquea en la venta)
INSERT INTO TBL_LOTE_PRODUCTO (id_producto, numero_lote, fecha_vencimiento, stock_disponible)
SELECT p.id_producto, v.lote, v.venc, v.stock
FROM (VALUES
    ('7750000000011', 'L2310', '2026-10-30', 15),
    ('7750000000011', 'L2405', '2027-02-28', 40),
    ('7750000000011', 'L2412', '2027-09-30', 120),
    ('7750000000028', 'L5001', '2027-03-31', 30),
    ('7750000000035', 'L3001', '2027-06-30', 60),
    ('7750000000042', 'L4001', '2027-01-31', 0),
    ('7750000000042', 'L4002', '2027-12-31', 25),
    ('7750000000059', 'L6001', '2027-08-31', 10),
    ('7750000000066', 'L7001', '2027-05-31', 50)
) AS v(codigo, lote, venc, stock)
INNER JOIN TBL_PRODUCTO p ON p.codigo_barras = v.codigo;

INSERT INTO TBL_PROVEEDOR (ruc, razon_social, telefono, direccion) VALUES
('20100000001', 'Distribuidora Farmaceutica Demo SAC', '014440000', 'Av. Demo 123'),
('20200000002', 'Laboratorio Demo SAC', '012220000', 'Jr. Ejemplo 456'),
('20300000003', 'Importadora Ejemplo EIRL', NULL, NULL);
GO

-- =============================================================
-- COMPRAS: cabecera + detalle. Cada detalle suma stock a un lote
-- (si el lote ya existe para el producto, se incrementa; si no, se crea).
-- =============================================================
IF OBJECT_ID('TBL_COMPRA') IS NULL
CREATE TABLE TBL_COMPRA (
    id_compra    INT IDENTITY(1,1) PRIMARY KEY,
    id_proveedor INT NOT NULL REFERENCES TBL_PROVEEDOR(id_proveedor),
    id_usuario   INT NOT NULL REFERENCES TBL_USUARIO(id_usuario),
    fecha        DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    total        DECIMAL(12,2) NOT NULL CHECK (total >= 0),
    estado       VARCHAR(15) NOT NULL DEFAULT 'REGISTRADA'
);
GO
IF OBJECT_ID('TBL_DETALLE_COMPRA') IS NULL
CREATE TABLE TBL_DETALLE_COMPRA (
    id_detalle        INT IDENTITY(1,1) PRIMARY KEY,
    id_compra         INT NOT NULL REFERENCES TBL_COMPRA(id_compra),
    id_producto       INT NOT NULL REFERENCES TBL_PRODUCTO(id_producto),
    numero_lote       VARCHAR(30) NOT NULL,
    fecha_vencimiento DATE NOT NULL,
    cantidad          INT NOT NULL CHECK (cantidad > 0),
    costo_unitario    DECIMAL(10,2) NOT NULL CHECK (costo_unitario >= 0)
);
GO
