using System;
using MySql.Data.MySqlClient; 

namespace Progra3Card.Administrativo
{
    class Program
    {
        private static string connectionString = "Server=localhost;Database=mi_banco_db;Uid=root;Pwd=root;";

        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    SISTEMA ADMINISTRATIVO PROGRA3CARD   ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Emitir Nueva Tarjeta (Alta de Cliente)");
                Console.WriteLine("2. Listar Tarjetas");
                Console.WriteLine("3. Ver Detalle de una Tarjeta / Cliente");
                Console.WriteLine("4. Eliminar Tarjeta (Baja de Sistema)");
                Console.WriteLine("5. Emitir Nueva Liquidación Mensual");
                Console.WriteLine("6. Salir");
                Console.WriteLine("========================================");
                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1": MenuEmitirTarjeta(); break;
                    case "2": MenuListarTarjetas(); break;
                    case "3": MenuVerDetalleTarjeta(); break;
                    case "4": MenuEliminarTarjeta(); break;
                    case "5": MenuEmitirLiquidacion(); break;
                    case "6": salir = true; break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Funciones a completar:

        static void MenuListarTarjetas()
        {
            Console.Clear();
            Console.WriteLine("--- LISTADO GENERAL DE TARJETAS ---");
            Console.WriteLine("{0,-12} {1,-18} {2,-20} {3,-15}", "Nro Cuenta", "Nro Tarjeta", "Banco Emisor", "DNI Titular");
            Console.WriteLine("----------------------------------------------------------------------");

            // === A realizar ===
            // Aquí deben implementar un SELECT sobre la tabla 'tarjetas'
            // para recorrer las filas e imprimirlas en la consola.
            
            ObtenerYMostrarTarjetas();

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }

        static void MenuVerDetalleTarjeta()
        {
            Console.Clear();
            Console.WriteLine("--- DETALLE DE TARJETA Y CLIENTE ---");
            Console.Write("Ingrese el Número de Cuenta a consultar: ");
            int numCuenta = Convert.ToInt32(Console.ReadLine());

            // === A realizar ===
            // Aquí deben realizar un SELECT con un JOIN entre 'tarjetas' y 'usuarios' 
            // filtrando por el numCuenta para traer todos los campos (Nombre, Apellido, Email, Saldo, etc.)
            
            MostrarDetalleCompleto(numCuenta);

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }

        static void MenuEliminarTarjeta()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR TARJETA DEL SISTEMA ---");
            Console.Write("Ingrese el Número de Cuenta de la tarjeta a dar de baja: ");
            int numCuenta = Convert.ToInt32(Console.ReadLine());

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n⚠️ ADVERTENCIA: Se eliminará la tarjeta, sus liquidaciones y los datos de acceso web vinculados.");
            Console.ResetColor();
            Console.Write("¿Está seguro de continuar? (S/N): ");
            
            if (Console.ReadLine().ToUpper() == "S")
            {
                // === A realizar ===
                // Aquí deben ejecutar un DELETE sobre la tabla 'tarjetas' donde num_cuenta = numCuenta.
                // Como definimos ON DELETE CASCADE en la base de datos, las liquidaciones se borrarán solas.
                // Opcional: Evaluar si también eliminan al usuario de la tabla 'usuarios' o si lo mantienen.
                
                bool exito = DarDeBajaTarjeta(numCuenta);

                if (exito)
                    Console.WriteLine("\nTarjeta eliminada correctamente del sistema.");
                else
                    Console.WriteLine("\nError al intentar eliminar la tarjeta. Verifique el número de cuenta.");
            }
            else
            {
                Console.WriteLine("\nOperación cancelada.");
            }

            Console.WriteLine("\nPresione una tecla para volver al menú...");
            Console.ReadKey();
        }


        // =========================================================================
        // MÉTODOS BASE QUE DEBEN COMPLETAR CON LA LÓGICA 
        // =========================================================================

static void ObtenerYMostrarTarjetas()
{
    using (MySqlConnection conexion = new MySqlConnection(connectionString))
    {
        conexion.Open();

        string sql = @"SELECT num_cuenta,
                              numero_tarjeta,
                              banco_emisor,
                              dni_titular
                       FROM tarjetas";

        MySqlCommand comando = new MySqlCommand(sql, conexion);

        MySqlDataReader reader = comando.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine(
                "{0,-12} {1,-18} {2,-20} {3,-15}",
                reader["num_cuenta"],
                reader["numero_tarjeta"],
                reader["banco_emisor"],
                reader["dni_titular"]
            );
        }

        reader.Close();
    }
}

static void MostrarDetalleCompleto(int cuenta)
{
    using (MySqlConnection conexion = new MySqlConnection(connectionString))
    {
        conexion.Open();

        string sql = @"
        SELECT *
        FROM usuarios u
        INNER JOIN tarjetas t
        ON u.documento = t.dni_titular
        WHERE t.num_cuenta = @cuenta";

        MySqlCommand comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@cuenta", cuenta);

        MySqlDataReader reader = comando.ExecuteReader();

        if (reader.Read())
        {
            Console.WriteLine();
            Console.WriteLine("Nombre: " + reader["nombre"]);
            Console.WriteLine("Apellido: " + reader["apellido"]);
            Console.WriteLine("Documento: " + reader["documento"]);
            Console.WriteLine("Email: " + reader["email"]);
            Console.WriteLine("Banco: " + reader["banco_emisor"]);
            Console.WriteLine("Tarjeta: " + reader["numero_tarjeta"]);
            Console.WriteLine("Saldo: $" + reader["saldo"]);
            Console.WriteLine("Estado: " + reader["estado"]);
        }
        else
        {
            Console.WriteLine("No existe esa cuenta.");
        }

        reader.Close();
    }
}

static bool DarDeBajaTarjeta(int cuenta)
{
    using (MySqlConnection conexion = new MySqlConnection(connectionString))
    {
        conexion.Open();

        string sql = "DELETE FROM tarjetas WHERE num_cuenta = @cuenta";

        MySqlCommand comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@cuenta", cuenta);

        int filas = comando.ExecuteNonQuery();

        return filas > 0;
    }
}

static void MenuEmitirTarjeta()
{
    Console.Clear();
    Console.WriteLine("=== EMISIÓN DE NUEVA TARJETA ===");

    Console.Write("Documento: ");
    string documento = Console.ReadLine();

    Console.Write("Tipo de documento (DNI/PASAPORTE): ");
    string tipoDoc = Console.ReadLine().ToUpper();

    Console.Write("Nombre: ");
    string nombre = Console.ReadLine();

    Console.Write("Apellido: ");
    string apellido = Console.ReadLine();

    Console.Write("Fecha de nacimiento (AAAA-MM-DD): ");
    string fechaNacimiento = Console.ReadLine();

    Console.Write("Email: ");
    string email = Console.ReadLine();

    Console.WriteLine();
    Console.WriteLine("Seleccione Banco Emisor:");
    Console.WriteLine("1 - Banco Nación");
    Console.WriteLine("2 - Banco Provincia");
    Console.WriteLine("3 - Banco Galicia");
    Console.WriteLine("4 - Banco Santander");
    Console.WriteLine("5 - Banco BBVA");
    Console.WriteLine("6 - Banco Macro");

    Console.Write("Opción: ");

    string banco = "";

    switch (Console.ReadLine())
    {
        case "1": banco = "Banco Nación"; break;
        case "2": banco = "Banco Provincia"; break;
        case "3": banco = "Banco Galicia"; break;
        case "4": banco = "Banco Santander"; break;
        case "5": banco = "Banco BBVA"; break;
        case "6": banco = "Banco Macro"; break;
        default:
            Console.WriteLine("Banco inválido.");
            Console.ReadKey();
            return;
    }

    Random rnd = new Random();

    string numeroTarjeta = "";

    for (int i = 0; i < 16; i++)
        numeroTarjeta += rnd.Next(0, 10);

    using (MySqlConnection conexion = new MySqlConnection(connectionString))
    {
        conexion.Open();

        MySqlTransaction transaccion = conexion.BeginTransaction();

        try
        {
            string sqlUsuario = @"INSERT INTO usuarios
            (documento,tipo_doc,nombre,apellido,fecha_nacimiento,email,usuario,password)
            VALUES
            (@doc,@tipo,@nom,@ape,@fecha,@mail,NULL,NULL)";

            MySqlCommand cmdUsuario = new MySqlCommand(sqlUsuario, conexion, transaccion);

            cmdUsuario.Parameters.AddWithValue("@doc", documento);
            cmdUsuario.Parameters.AddWithValue("@tipo", tipoDoc);
            cmdUsuario.Parameters.AddWithValue("@nom", nombre);
            cmdUsuario.Parameters.AddWithValue("@ape", apellido);
            cmdUsuario.Parameters.AddWithValue("@fecha", fechaNacimiento);
            cmdUsuario.Parameters.AddWithValue("@mail", email);

            cmdUsuario.ExecuteNonQuery();

            string sqlTarjeta = @"INSERT INTO tarjetas
            (numero_tarjeta,banco_emisor,estado,saldo,dni_titular)
            VALUES
            (@numero,@banco,'Activa',0,@doc)";

            MySqlCommand cmdTarjeta = new MySqlCommand(sqlTarjeta, conexion, transaccion);

            cmdTarjeta.Parameters.AddWithValue("@numero", numeroTarjeta);
            cmdTarjeta.Parameters.AddWithValue("@banco", banco);
            cmdTarjeta.Parameters.AddWithValue("@doc", documento);

            cmdTarjeta.ExecuteNonQuery();

            transaccion.Commit();

            Console.WriteLine();
            Console.WriteLine("Cliente y tarjeta creados correctamente.");
        }
        catch (Exception ex)
        {
            transaccion.Rollback();

            Console.WriteLine(ex.Message);
        }
    }

    Console.WriteLine("\nPresione una tecla...");
    Console.ReadKey();
}

static void MenuEmitirLiquidacion()
{
    Console.Clear();

    Console.WriteLine("=== EMITIR NUEVA LIQUIDACIÓN ===");

    Console.Write("Número de Cuenta: ");
    int cuenta = Convert.ToInt32(Console.ReadLine());

    Console.Write("Período (AAAA-MM): ");
    string periodo = Console.ReadLine();

    Console.Write("Fecha de vencimiento (AAAA-MM-DD): ");
    string vencimiento = Console.ReadLine();

    Console.Write("Total a pagar: ");
    decimal total = Convert.ToDecimal(Console.ReadLine());

    Console.Write("Pago mínimo: ");
    decimal minimo = Convert.ToDecimal(Console.ReadLine());

    using (MySqlConnection conexion = new MySqlConnection(connectionString))
    {
        conexion.Open();

        string sql = @"INSERT INTO liquidaciones
        (num_cuenta,periodo,fecha_vencimiento,total_a_pagar,pago_minimo)
        VALUES
        (@cuenta,@periodo,@vencimiento,@total,@minimo)";

        MySqlCommand cmd = new MySqlCommand(sql, conexion);

        cmd.Parameters.AddWithValue("@cuenta", cuenta);
        cmd.Parameters.AddWithValue("@periodo", periodo);
        cmd.Parameters.AddWithValue("@vencimiento", vencimiento);
        cmd.Parameters.AddWithValue("@total", total);
        cmd.Parameters.AddWithValue("@minimo", minimo);

        if (cmd.ExecuteNonQuery() > 0)
            Console.WriteLine("\nLiquidación emitida correctamente.");
        else
            Console.WriteLine("\nNo pudo emitirse la liquidación.");
    }

    Console.WriteLine("\nPresione una tecla...");
    Console.ReadKey();
}

    }
}