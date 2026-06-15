using System;
using Microsoft.Data.SqlClient;

namespace PracticoIntegrador.Datos
{
    public class AccesoSqlServer : IAccesoDatos
    {
        // Cadenas de conexión para SQL Server en Docker
        private const string CadenaAdmin = "Server=localhost;Database=master;User Id=sa;Password=Curso.NET2026;TrustServerCertificate=True;";
        private const string CadenaDB = "Server=localhost;Database=practico;User Id=sa;Password=Curso.NET2026;TrustServerCertificate=True;";

        public void CrearEstructura()
        {
            Console.WriteLine("Motor Elegido: SQL Server");
            Console.WriteLine("Requisito Funcional 2: Creación de la estructura");

            using (var conexionAdmin = new SqlConnection(CadenaAdmin))
            {
                conexionAdmin.Open();

                // Se busca la base de datos 'practico' en el catálogo de sys.databases
                var verificarBase = new SqlCommand("SELECT 1 FROM sys.databases WHERE name = 'practico'", conexionAdmin);
                var existe = verificarBase.ExecuteScalar() != null;

                if (!existe)
                {
                    var crearDB = new SqlCommand("CREATE DATABASE practico;", conexionAdmin);
                    crearDB.ExecuteNonQuery();
                    Console.WriteLine("La Base de Datos 'practico' ha sido creada.");
                }
            }

            // Se crea la conexion a la base de datos 'practico' y se crean las tablas
            using (var conexionBase = new SqlConnection(CadenaDB))
            {
                conexionBase.Open();

                var querySqlServer = new SqlCommand(@"
                -- Se eliminan las tablas.
                DROP TABLE IF EXISTS detalle_pedido;
                DROP TABLE IF EXISTS pedidos;
                DROP TABLE IF EXISTS productos;
                DROP TABLE IF EXISTS clientes;
                DROP TABLE IF EXISTS categorias;

                -- Se Crean las tablas
                CREATE TABLE categorias (
                    id INT IDENTITY(1,1) PRIMARY KEY,
                    nombre VARCHAR(50) NOT NULL UNIQUE,
                    descripcion TEXT
                );

                CREATE TABLE clientes (
                    id INT IDENTITY(1,1) PRIMARY KEY,
                    nombre VARCHAR(80) NOT NULL,
                    email VARCHAR(120) NOT NULL UNIQUE,
                    fecha_alta DATE NOT NULL DEFAULT GETDATE(),
                    activo BIT NOT NULL DEFAULT 1
                );

                CREATE TABLE productos (
                    id INT IDENTITY(1,1) PRIMARY KEY,
                    nombre VARCHAR(100) NOT NULL,
                    precio NUMERIC(10,2) NOT NULL CHECK (precio >= 0),
                    stock INT NOT NULL DEFAULT 0 CHECK (stock >= 0),
                    categoria_id INT NOT NULL,
                    CONSTRAINT fk_productos_categoria FOREIGN KEY (categoria_id) REFERENCES categorias(id) ON DELETE NO ACTION
                );

                CREATE TABLE pedidos (
                    id INT IDENTITY(1,1) PRIMARY KEY,
                    cliente_id INT NOT NULL,
                    fecha DATETIME NOT NULL DEFAULT GETDATE(),
                    estado VARCHAR(20) NOT NULL DEFAULT 'pendiente' CHECK (estado IN ('pendiente','pagado','enviado','cancelado')),
                    CONSTRAINT fk_pedidos_cliente FOREIGN KEY (cliente_id) REFERENCES clientes(id) ON DELETE CASCADE
                );

                CREATE TABLE detalle_pedido (
                    pedido_id INT NOT NULL,
                    producto_id INT NOT NULL,
                    cantidad INT NOT NULL CHECK (cantidad > 0),
                    precio_unitario NUMERIC(10,2) NOT NULL CHECK (precio_unitario >= 0),
                    CONSTRAINT pk_detalle_pedido PRIMARY KEY (pedido_id, producto_id),
                    CONSTRAINT fk_detalle_pedido FOREIGN KEY (pedido_id) REFERENCES pedidos(id) ON DELETE CASCADE,
                    CONSTRAINT fk_detalle_producto FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE NO ACTION
                );
            ", conexionBase);

                try
                {
                    querySqlServer.ExecuteNonQuery();
                    Console.WriteLine("Estructura (5 tablas) creada.");
                }
                catch (SqlException ex)
                {
                    Console.WriteLine($"\nError de SQL al intentar crear las tablas. (Linea Nro: {ex.LineNumber})");
                    Console.WriteLine($"Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nOcurrió un error inesperado de conexión:");
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        public void InsertarDatosPrueba()
        {
            Console.WriteLine("\nRequisito Funcional 3: Insertar datos de prueba");

            using (var conexionBase = new SqlConnection(CadenaDB))
            {
                conexionBase.Open();

                // INICIO DE LA TRANSACCIÓN
                using (var transaccion = conexionBase.BeginTransaction())
                {
                    try
                    {
                        // ****** Categorias ******
                        // En SQL Server se utiliza OUTPUT INSERTED.id para recuperar la PK autogenerada
                        using var queryCategoria = new SqlCommand("INSERT INTO categorias (nombre, descripcion) OUTPUT INSERTED.id VALUES (@nombre, @descripcion);", conexionBase, transaccion);

                        queryCategoria.Parameters.Clear();
                        queryCategoria.Parameters.AddWithValue("@nombre", "Electrónica");
                        queryCategoria.Parameters.AddWithValue("@descripcion", "Computadoras y accesorios");
                        int idCategoria1 = Convert.ToInt32(queryCategoria.ExecuteScalar());

                        queryCategoria.Parameters.Clear();
                        queryCategoria.Parameters.AddWithValue("@nombre", "Hogar");
                        queryCategoria.Parameters.AddWithValue("@descripcion", "Muebles e iluminación");
                        int idCategoria2 = Convert.ToInt32(queryCategoria.ExecuteScalar());

                        queryCategoria.Parameters.Clear();
                        queryCategoria.Parameters.AddWithValue("@nombre", "Libros");
                        queryCategoria.Parameters.AddWithValue("@descripcion", "Programación y ciencia");
                        int idCategoria3 = Convert.ToInt32(queryCategoria.ExecuteScalar());

                        // ****** Productos ******
                        using var queryProducto = new SqlCommand("INSERT INTO productos (nombre, precio, stock, categoria_id) OUTPUT INSERTED.id VALUES (@nombre, @precio, @stock, @cid);", conexionBase, transaccion);

                        queryProducto.Parameters.Clear();
                        queryProducto.Parameters.AddWithValue("@nombre", "Notebook HP 14");
                        queryProducto.Parameters.AddWithValue("@precio", 850000.00m);
                        queryProducto.Parameters.AddWithValue("@stock", 10);
                        queryProducto.Parameters.AddWithValue("@cid", idCategoria1);
                        int idProducto1 = Convert.ToInt32(queryProducto.ExecuteScalar());

                        queryProducto.Parameters.Clear();
                        queryProducto.Parameters.AddWithValue("@nombre", "Mouse Inalámbrico");
                        queryProducto.Parameters.AddWithValue("@precio", 12000.00m);
                        queryProducto.Parameters.AddWithValue("@stock", 25);
                        queryProducto.Parameters.AddWithValue("@cid", idCategoria1);
                        int idProducto2 = Convert.ToInt32(queryProducto.ExecuteScalar());

                        queryProducto.Parameters.Clear();
                        queryProducto.Parameters.AddWithValue("@nombre", "Teclado Mecánico");
                        queryProducto.Parameters.AddWithValue("@precio", 35000.00m);
                        queryProducto.Parameters.AddWithValue("@stock", 15);
                        queryProducto.Parameters.AddWithValue("@cid", idCategoria1);
                        int idProducto3 = Convert.ToInt32(queryProducto.ExecuteScalar());

                        queryProducto.Parameters.Clear();
                        queryProducto.Parameters.AddWithValue("@nombre", "Clean Code");
                        queryProducto.Parameters.AddWithValue("@precio", 28000.00m);
                        queryProducto.Parameters.AddWithValue("@stock", 50);
                        queryProducto.Parameters.AddWithValue("@cid", idCategoria3);
                        int idProducto4 = Convert.ToInt32(queryProducto.ExecuteScalar());

                        queryProducto.Parameters.Clear();
                        queryProducto.Parameters.AddWithValue("@nombre", "Lámpara LED escritorio");
                        queryProducto.Parameters.AddWithValue("@precio", 15000.00m);
                        queryProducto.Parameters.AddWithValue("@stock", 20);
                        queryProducto.Parameters.AddWithValue("@cid", idCategoria2);
                        int idProducto5 = Convert.ToInt32(queryProducto.ExecuteScalar());

                        // ****** Clientes ******
                        using var commandCliente = new SqlCommand("INSERT INTO clientes (nombre, email) OUTPUT INSERTED.id VALUES (@nombre, @email);", conexionBase, transaccion);

                        commandCliente.Parameters.AddWithValue("@nombre", "Pablo Bejas");
                        commandCliente.Parameters.AddWithValue("@email", "pmbejas@gmail.com");
                        int idCliente1 = Convert.ToInt32(commandCliente.ExecuteScalar());

                        commandCliente.Parameters.Clear();
                        commandCliente.Parameters.AddWithValue("@nombre", "Florencia Gomez Isa");
                        commandCliente.Parameters.AddWithValue("@email", "mumi@gmail.com");
                        int idCliente2 = Convert.ToInt32(commandCliente.ExecuteScalar());

                        // ****** Pedidos ******
                        using var commandPedido = new SqlCommand("INSERT INTO pedidos (cliente_id, estado) OUTPUT INSERTED.id VALUES (@cid, @estado);", conexionBase, transaccion);

                        commandPedido.Parameters.AddWithValue("@cid", idCliente1);
                        commandPedido.Parameters.AddWithValue("@estado", "pagado");
                        int idPed1 = Convert.ToInt32(commandPedido.ExecuteScalar());

                        commandPedido.Parameters.Clear();
                        commandPedido.Parameters.AddWithValue("@cid", idCliente2);
                        commandPedido.Parameters.AddWithValue("@estado", "pendiente");
                        int idPed2 = Convert.ToInt32(commandPedido.ExecuteScalar());

                        // ****** Detalle Pedido ******
                        using var queryDetalle = new SqlCommand("INSERT INTO detalle_pedido (pedido_id, producto_id, cantidad, precio_unitario) VALUES (@pid, @prid, @cantidad, @precio_unitario);", conexionBase, transaccion);

                        // Pedido 1 (Pablo)
                        queryDetalle.Parameters.AddWithValue("@pid", idPed1);
                        queryDetalle.Parameters.AddWithValue("@prid", idProducto2);
                        queryDetalle.Parameters.AddWithValue("@cantidad", 2);
                        queryDetalle.Parameters.AddWithValue("@precio_unitario", 12000.00m);
                        queryDetalle.ExecuteNonQuery();

                        queryDetalle.Parameters.Clear();
                        queryDetalle.Parameters.AddWithValue("@pid", idPed1);
                        queryDetalle.Parameters.AddWithValue("@prid", idProducto1);
                        queryDetalle.Parameters.AddWithValue("@cantidad", 1);
                        queryDetalle.Parameters.AddWithValue("@precio_unitario", 850000.00m);
                        queryDetalle.ExecuteNonQuery();

                        // Pedido 2 (Mumi)
                        queryDetalle.Parameters.Clear();
                        queryDetalle.Parameters.AddWithValue("@pid", idPed2);
                        queryDetalle.Parameters.AddWithValue("@prid", idProducto4);
                        queryDetalle.Parameters.AddWithValue("@cantidad", 1);
                        queryDetalle.Parameters.AddWithValue("@precio_unitario", 28000.00m);
                        queryDetalle.ExecuteNonQuery();

                        queryDetalle.Parameters.Clear();
                        queryDetalle.Parameters.AddWithValue("@pid", idPed2);
                        queryDetalle.Parameters.AddWithValue("@prid", idProducto5);
                        queryDetalle.Parameters.AddWithValue("@cantidad", 1);
                        queryDetalle.Parameters.AddWithValue("@precio_unitario", 15000.00m);
                        queryDetalle.ExecuteNonQuery();

                        transaccion.Commit();
                        Console.WriteLine("Commit Realizado: Datos agregados a la DB.");
                    }
                    catch (SqlException ex)
                    {
                        transaccion.Rollback();
                        Console.WriteLine($"\nError de SQL al insertar. Transacción revertida. (Linea Nro: {ex.LineNumber})");
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        Console.WriteLine($"\nOcurrió un error inesperado. Transacción revertida.");
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
        }

        public void EjecutarOperaciones()
        {
            Console.WriteLine("\nRequisito Funcional 4: Ejecutar operaciones (C1, C2, U1, D1)");

            using (var conexionBase = new SqlConnection(CadenaDB))
            {
                conexionBase.Open();

                using (var transaccion = conexionBase.BeginTransaction())
                {
                    try
                    {
                        // ****** [C1] Productos con su categoría (INNER JOIN) ===
                        Console.WriteLine("\n[C1] Productos con su categoría:");

                        string querySqlC1 = @"
                               SELECT p.id, p.nombre, p.precio, c.nombre AS categoria
                               FROM productos p
                               INNER JOIN categorias c ON p.categoria_id = c.id
                               ORDER BY p.id DESC;";

                        using (var comandoC1 = new SqlCommand(querySqlC1, conexionBase, transaccion))
                        {
                            using (var LectorDB = comandoC1.ExecuteReader())
                            {
                                Console.WriteLine($"┌─{"───"}─┬─{"──────────────────────────────"}─┬──{"───────────────"}─┬─{"───────────────"}─┐");
                                while (LectorDB.Read())
                                {
                                    int id = LectorDB.GetInt32(0);
                                    string nombre = LectorDB.GetString(1);
                                    decimal precio = LectorDB.GetDecimal(2);
                                    string categoria = LectorDB.GetString(3);

                                    Console.WriteLine($"│ {id,-3} │ {nombre,-30} │ ${precio,-15:F2} │ {categoria,-15} │");
                                    Console.WriteLine($"├─{"───"}─┼─{"──────────────────────────────"}─┼──{"───────────────"}─┼─{"───────────────"}─┤");
                                }
                                Console.SetCursorPosition(0, Console.CursorTop - 1);
                                Console.WriteLine($"└─{"───"}─┴─{"──────────────────────────────"}─┴──{"───────────────"}─┴─{"───────────────"}─┘");
                            }
                        }

                        // === [C2] Detalle y total del pedido #1 (JOIN + SUM/GROUP BY) ===
                        Console.WriteLine("\n[C2] Detalle y total del pedido #1:");

                        int idPedido = 1;

                        string querySqlC2 = @"
                                SELECT pr.nombre, d.cantidad, d.precio_unitario, (d.cantidad * d.precio_unitario) as subtotal
                                FROM detalle_pedido d
                                INNER JOIN productos pr ON d.producto_id = pr.id
                                WHERE d.pedido_id = @pid;";

                        using (var comandoC2 = new SqlCommand(querySqlC2, conexionBase, transaccion))
                        {
                            comandoC2.Parameters.AddWithValue("@pid", idPedido);

                            using (var lectorDB = comandoC2.ExecuteReader())
                            {
                                while (lectorDB.Read())
                                {
                                    string nombre = lectorDB.GetString(0);
                                    int cantidad = lectorDB.GetInt32(1);
                                    decimal precioUnitario = lectorDB.GetDecimal(2);
                                    decimal precioTotal = lectorDB.GetDecimal(3);

                                    Console.WriteLine($"  {nombre,-30} x{cantidad,-3} @ ${precioUnitario,-15:F2} = ${precioTotal:F2}");
                                }
                            }
                        }

                        string querySqlTotalC2 = @"
                                SELECT SUM(cantidad * precio_unitario) 
                                FROM detalle_pedido 
                                WHERE pedido_id = @pid 
                                GROUP BY pedido_id;";

                        using (var comandoC2 = new SqlCommand(querySqlTotalC2, conexionBase, transaccion))
                        {
                            comandoC2.Parameters.AddWithValue("@pid", idPedido);
                            decimal totalPedido = Convert.ToDecimal(comandoC2.ExecuteScalar());
                            Console.WriteLine($"\n  TOTAL pedido Nro {idPedido}: ${totalPedido:F2}");
                        }

                        // ****** [U1] Subir un 10% el precio de la categoría 1 (UPDATE) ******
                        int idCategoria = 1;
                        string querySqlU1 = @"
                                UPDATE productos
                                SET precio = precio * 1.10 
                                WHERE categoria_id = @cid;";
                        using (var comandoU1 = new SqlCommand(querySqlU1, conexionBase, transaccion))
                        {
                            comandoU1.Parameters.AddWithValue("@cid", idCategoria);
                            int filasAfectadas = comandoU1.ExecuteNonQuery();
                            Console.WriteLine($"\n[U1] Se aumento un 10% a los precios de la categoría #1 -> {filasAfectadas} cambio(s) realizados.");
                        }

                        // ****** [D1] Borrar una fila de detalle_pedido (DELETE) ******
                        string querySqlD1 = @"
                                DELETE FROM detalle_pedido 
                                WHERE pedido_id = @pid AND 
                                      producto_id = @prid;";
                        using (var comandoD1 = new SqlCommand(querySqlD1, conexionBase, transaccion))
                        {
                            comandoD1.Parameters.AddWithValue("@pid", 1);
                            comandoD1.Parameters.AddWithValue("@prid", 2);
                            int filasAfectadas = comandoD1.ExecuteNonQuery();
                            Console.WriteLine($"[D1] Se elimino la fila correspondiente al pedido 1, producto 2 -> {filasAfectadas} cambio(s) realizados.");
                        }

                        transaccion.Commit();
                        Console.WriteLine("Operaciones confirmadas (commit).");
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        Console.WriteLine($"\nError al ejecutar operaciones. Transacción revertida.");
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            }
        }

        public void DemostrarRollback()
        {
            Console.WriteLine("\nRequisito Funcional 5: Demostrar Rollback (Prueba de Atomicidad)");

            using (var conexionBase = new SqlConnection(CadenaDB))
            {
                conexionBase.Open();

                int idProductoPrueba = 5;
                int stockInicial = 0;

                // ****** Se muestra primero el estado inicial (para verificación) ******
                string queryEstadoInicial = @"
                        SELECT stock 
                        FROM productos 
                        WHERE id = @pid;";
                using (var comandoInicial = new SqlCommand(queryEstadoInicial, conexionBase))
                {
                    comandoInicial.Parameters.AddWithValue("@pid", idProductoPrueba);
                    stockInicial = Convert.ToInt32(comandoInicial.ExecuteScalar());

                    Console.WriteLine($"\n  [ESTADO INICIAL]  El producto #{idProductoPrueba} tiene un stock real de: {stockInicial} unidades.");
                }

                // ****** Se realiza el cambio y luego se simula una excepcion para forzar el Rollback ******
                using (var transaccion = conexionBase.BeginTransaction())
                {
                    try
                    {
                        string queryUpdate = @"
                                UPDATE productos 
                                SET stock = 999 
                                WHERE id = @pid;";
                        using (var comandoUpdate = new SqlCommand(queryUpdate, conexionBase, transaccion))
                        {
                            comandoUpdate.Parameters.AddWithValue("@pid", idProductoPrueba);
                            comandoUpdate.ExecuteNonQuery();
                            Console.WriteLine($"  [TRANSACCIÓN] Se actualizó el stock del producto {idProductoPrueba} a 999 unidades.");
                        }

                        Console.WriteLine("  [TRANSACCIÓN] Se produjo un error crítico en el sistema!!!");
                        throw new Exception("Se cayó el sistema.");

                        transaccion.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();
                        Console.WriteLine($"\n  [ERROR CAPTURADO] {ex.Message}");
                        Console.WriteLine("  [ROLLBACK]        Transacción revertida exitosamente. Deshaciendo el stock de 999...");
                    }
                }

                // ****** Se verifica que no se realizaron los cambios en el stock del producto. rollback exitoso! ******
                string queryEstadoFinal = "SELECT stock FROM productos WHERE id = @pid;";
                using (var comandoFinal = new SqlCommand(queryEstadoFinal, conexionBase))
                {
                    comandoFinal.Parameters.AddWithValue("@pid", idProductoPrueba);
                    int stockFinal = Convert.ToInt32(comandoFinal.ExecuteScalar());

                    Console.WriteLine($"\n  [ESTADO FINAL]    El producto #{idProductoPrueba} mantiene su stock real de {stockFinal} unidades.");

                    if (stockInicial == stockFinal)
                    {
                        Console.WriteLine("\n¡Prueba exitosa! El Rollback funcionó y protegió la integridad de la base de datos.");
                    }
                }
            }
        }
    }
}