using System;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Data;

namespace Restaurante.App
{
    public class FlorManager
    {

        private string connectionString = "Server=FERSLAYER90\\SQLEXPRESS;Database=FloristeriaDB;Trusted_Connection=True;";


        public void AgregarFlorDesdeBD()
        {
            Console.WriteLine("Nombre de la flor: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Cantidad Vendida: ");
            int cantidad = int.Parse(Console.ReadLine());

            Console.Write("Precio unitario: ");
            decimal precio = decimal.Parse(Console.ReadLine());

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "INSERT INTO Flores(Nombre, CantidadVendida, Precio) VALUES(@nombre, @cantidad, @precio)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombre", nombre);
                    command.Parameters.AddWithValue("@cantidad", cantidad);
                    command.Parameters.AddWithValue("@precio", precio);

                    int filasAfectadas = command.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        Console.WriteLine("Flor agregada exitosamente a la base de datos.");
                    }
                    else
                    {
                        Console.WriteLine("Error al agregar la flor.");
                    }
                }
            }
        }
        public void MostrarFloresDesdeBD()
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Nombre, Precio, CantidadVendida FROM Flores";

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    Console.WriteLine("\nFlores registradas en la base de datos:");
                    Console.WriteLine("-------------------------------------------");


                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string nombre = reader.GetString(1);
                        decimal precio = reader.GetDecimal(2);
                        int cantidad = reader.GetInt32(3);

                        Console.WriteLine($"{id}\t{nombre}\t\t{precio:C}\t{cantidad}");
                    }
                }
            }
        }

        public void MostrarFlorMasVendidaDesdeBD()
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT TOP 1 Id, Nombre, Precio, CantidadVendida FROM flores ORDER BY CantidadVendida DESC";

                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string nombre = reader.GetString(1);
                    decimal precio = reader.GetDecimal(2);
                    int cantidadVendida = reader.GetInt32(3);
                   

                    Flor florMasVendida = new Flor(nombre, precio, cantidadVendida, id);
                    Console.WriteLine("\n🌸 Flor más vendida del mes:");
                    Console.WriteLine(florMasVendida);

                }
                else
                {
                    Console.WriteLine("No hay flores registradas");
                }
                reader.Close();
            }
        }

        public void IngresoTotalDeMesDesdeBD()
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT SUM(Precio * CantidadVendida) AS IngresoTotal FROM Flores";
                SqlCommand command = new SqlCommand(query, connection);

                object result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    double ingresoTotal = Convert.ToDouble(result);
                    Console.WriteLine($"\n💰 Ingreso total del mes: ${ingresoTotal}");
                }
                else
                {
                    Console.WriteLine("No hay datos para calcular ingresos");
                }


            }
        }

        public void MostrarTotalFloresVendidasDesdeBD()
        {

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT SUM(CantidadVendida) AS TotalVendidas FROM Flores";
                SqlCommand command = new SqlCommand(query, connection);

                object result = command.ExecuteScalar();

                if (result != DBNull.Value)
                {
                    int totalVendidas = Convert.ToInt32(result);
                    Console.WriteLine($"\n🌼 Total de flores vendidas en el mes: {totalVendidas}");
                }
                else
                {
                    Console.WriteLine("No hay flores registradas");
                }
            }
        }

        public void BuscarFlorPorIDDesdeBD()
        {
            do
            {
                Console.WriteLine("Ingresa el id del producto: ");
                string entrada = Console.ReadLine();

                bool esNumero = int.TryParse(entrada, out int id);

                if(!esNumero)
                {
                    Console.WriteLine("Por favor, ingresa un número válido");
                    continue;
                }

                bool encontrado = false;

                using(SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT Id, Nombre, Precio, CantidadVendida FROM Flores WHERE Id = @id";

                    using(SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if(reader.Read())
                            {
                                encontrado = true;

                                int florId = reader.GetInt32(0);
                                string nombre = reader.GetString(1);
                                decimal precio = reader.GetDecimal(2);
                                int cantidad = reader.GetInt32(3);

                                Console.WriteLine($"Id: {florId}, Nombre: {nombre}, Precio: {precio}, Cantidad Vendida: {cantidad}");
                            }
                        }
                    }
                }
                
                if(!encontrado)
                {
                    Console.WriteLine("No se encontró un artículo con ese ID");
                }
                Console.WriteLine("Desea hacer otra búsqueda? (S/N)");
                string op = Console.ReadLine();

                if(op.Equals("N", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

            } while (true);
        }

        public void EliminarPorIdDesdeBD()
        {
            do
            {
                Console.WriteLine("Ingresa el id del producto: ");
                string entry = Console.ReadLine();

                bool esNume = int.TryParse(entry, out int id);

                if (!esNume)
                {
                    Console.WriteLine("Por favor, ingresa un número válido");
                    continue;
                }

                bool encuentra = false;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM flores WHERE id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            Console.WriteLine("Flor eliminada exitosamente.");
                        }
                        else
                        {
                            Console.WriteLine("No se encontró una flor con ese ID");
                        }
                    }
                }

                Console.WriteLine("Desea hacer otra búsqueda? (S/N)");
                string op = Console.ReadLine();

                if (op.Equals("N", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
            } while (true);
        }
    }
}