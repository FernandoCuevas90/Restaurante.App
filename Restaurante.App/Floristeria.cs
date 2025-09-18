using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;
using System.Diagnostics;


/*
namespace Restaurante.App
{

    public class Floristeria
    {
        List<Flor> flores = new List<Flor>();

        public void agregarFlor()
        {

            do
            {
                Console.WriteLine("Ingresa el nombre de la flor ");
                string nombre = Console.ReadLine();
                Console.WriteLine("Ingresa el precio de la flor");
                string entrada = Console.ReadLine();
                double precio;

                while (!double.TryParse(entrada, out precio))
                {
                    Console.WriteLine("Entrada no válida. Ingrese un número decimal: ");
                    entrada = Console.ReadLine();
                }

                Console.WriteLine("Ingrese la cantidad vendida en un mes: ");
                string entry = Console.ReadLine();
                int cantidadVendida;
                while (!int.TryParse(entry, out cantidadVendida) || cantidadVendida < 0)
                {
                    Console.WriteLine("Cantidad inválida. Ingrese un número entero positivo: ");
                    entry = Console.ReadLine();
                }
                Flor nuevaFlor = new Flor(nombre, precio, cantidadVendida);
                flores.Add(nuevaFlor);

                Console.WriteLine("¡Flor agregada a la lista exitosamente!");
                string op;

                do
                {
                    Console.WriteLine("¿Desea agregar otra? (S/N)");
                    op = Console.ReadLine();

                } while (!op.Equals("S", StringComparison.OrdinalIgnoreCase) && !op.Equals("N", StringComparison.OrdinalIgnoreCase));

                if (op.Equals("N", StringComparison.OrdinalIgnoreCase))
                {
                    break; //Sale del ciclo do-while y termina el método
                }

            } while (true);


            Console.WriteLine("Nombre de la flor: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Cantidad Vendida: ");
            int cantidad = int.Parse(Console.ReadLine());

            Console.Write("Precio unitario: ");
            double precio = double.Parse(Console.ReadLine());

            string connectionString = "Data Source=.;Initial Catalog=FloristeriaDB;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "INSERT INTO Flores(Nombre, CantidadVendida, PrecioUnitario) VALUES(@nombre, @cantidad, @precio)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@nombre", nombre);
                    command.Parameters.AddWithValue("@cantidad", cantidad);
                    command.Parameters.AddWithValue("@precio", precio);

                    int filasAfectadas = command.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        Console.WriteLine("✅ Flor agregada exitosamente a la base de datos.");
                    }
                    else
                    {
                        Console.WriteLine("❌ Error al agregar la flor.");
                    }
                }
            }
        }

        public void MostrarFlores()
        {

            if (flores.Count == 0)
            {
                Console.WriteLine("No hay flores registradas");
            }
            else
            {
                foreach (var flor in flores)
                {
                    Console.WriteLine(flor);
                }
            }



            string connnectionString = "Server=localhost;Database=FloristeriaDB;Trusted_Connection=true;";
            using (SqlConnection connection = new SqlConnection(connnectionString))
            {
                connection.Open();
                string query = "SELECT Nombre, Precio, CantidadVendida FROM Flores";
                SqlCommand cmd = new SqlCommand(query, connection);
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows)
                {
                    Console.WriteLine("No hay flores registradas en la base de datos");
                    return;
                }

                Console.WriteLine("\n--- Flores Registradas ---");

                while (reader.Read())
                {
                    string nombre = reader.GetString(0);
                    double precio = reader.GetDouble(1);
                    int cantidadVendida = reader.GetInt32(2);

                    Flor flor = new Flor(nombre, precio, cantidadVendida);
                    Console.WriteLine(flor);
                }
                reader.Close();
            }

        }

        public void MostrarFlorMasVendida()
        {

            if (flores.Count == 0)
            {
                Console.WriteLine("No hay flores registradas");
                return;
            }

            Flor florMasVendida = flores[0]; //Suponemos que la primer flor es la más vendida

            foreach (var flor in flores)
            {
                if (flor.CantidadVendida > florMasVendida.CantidadVendida)
                {
                    florMasVendida = flor; //Actualizamos si encontramos una más vendida
                }
            }
            Console.WriteLine("Flor más vendida del mes: ");
            Console.WriteLine(florMasVendida);



            string conectionstring = "Server=localhost;Database=FloristeriaDB;Trusted_Connection=True;";

            using (SqlConnection connection = new SqlConnection(conectionstring))
            {
                connection.Open();

                string query = "SELECT TOP 1 Nombre, Precio, CantidadVendida FROM flores ORDER BY CantidadVendida DESC";

                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    string nombre = reader.GetString(0);
                    double precio = reader.GetDouble(1);
                    int cantidadVendida = reader.GetInt32(2);

                    Flor florMasVendida = new Flor(nombre, precio, cantidadVendida);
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

        public void IngresoTotalDeMes()
        {
            double totalIngreso = 0;

            if (flores.Count == 0)
            {
                Console.WriteLine("No hay flores registradas");
                return;
            }

            foreach (var flor in flores)
            {
                double ingreso = flor.Precio * flor.CantidadVendida;
                totalIngreso += ingreso;
            }

            Console.WriteLine($"Ingreso total del mes: ${totalIngreso}");


            string connectionString = "Server=localhost;Database=FloristeriaDB;Trusted_Connection=True;";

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

        public void MostrarTotalFloresVendidas()
        {

            int totalFloresVendidas = 0;

            foreach (var flor in flores)
            {
                totalFloresVendidas += flor.CantidadVendida;
            }
            Console.WriteLine($"El total es de: {totalFloresVendidas}");


            string connectionString = "Server=localhost;Database=FloristeriaDB;Trusted_Connection=True;";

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

        public void buscarArticuloPorId()
        {
            do
            {
                bool encontrado = false;

                Console.WriteLine("Ingrese el id del producto: ");
                string entrada = Console.ReadLine();

                bool esNumero = int.TryParse(entrada, out int id);

                if (esNumero)
                {
                    Console.WriteLine("El id ingresado es: " + id);
                    foreach (var flor in flores)
                    {
                        if (flor.Id == id)
                        {
                            Console.WriteLine(flor);
                            encontrado = true;
                            break;
                        }
                    }

                    if (!encontrado)
                    {
                        Console.WriteLine("No se encontró un artículo con ese ID");
                    }
                }
                else
                {
                    Console.WriteLine("Por favor, ingrese un número válido");
                }

                Console.WriteLine("Desea hacer otra búsqueda? (S/N)");
                string op = Console.ReadLine();

                if (op.Equals("N", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

            } while (true);
        }
        public void BuscarFlorPOrIDDesdeBD()
        {
            do
            {
                Console.WriteLine("Ingresa el id del producto: ");
                string entrada = Console.ReadLine();

                bool esNumero = int.TryParse(entrada, out int id);

                if (!esNumero)
                {
                    Console.WriteLine("Por favor, ingresa un número válido");
                    continue;
                }

                bool encontrado = false;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT Id, Nombre, Precio, CantidadVendida FROM Flores WHERE Id = @id";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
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

                if (!encontrado)
                {
                    Console.WriteLine("No se encontró un artículo con ese ID");
                }
                Console.WriteLine("Desea hacer otra búsqueda? (S/N)");
                string op = Console.ReadLine();

                if (op.Equals("N", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }

            } while (true);
        }

        public void eliminarFlorPorId()
        {
            do
            {
                bool find = false;

                Console.WriteLine("Ingrese el id a eliminar: ");
                string entra = Console.ReadLine();

                bool numero = int.TryParse(entra, out int id);

                if (numero)
                {
                    for (int i = 0; i < flores.Count; i++)
                    {
                        if (flores[i].Id == id)
                        {
                            flores.RemoveAt(i);
                            find = true;
                            Console.WriteLine("flor eliminada exitosamente");
                            break;
                        }
                    }

                    if (!find)
                    {
                        Console.WriteLine("No se encontró un artículo con ese ID");
                    }
                }
                else
                {
                    Console.WriteLine("Por favor ingresa un número válido");
                }

                Console.WriteLine("Desea hacer otra búsqueda? (S/N)");
                string option = Console.ReadLine();
                if (option.Equals("N", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }


            } while (true);
        }

        public void EliminarPorId(int id)
        {
            using(SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                string query = "DELETE FROM flores WHERE id = @id";

                using(SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if(filasAfectadas > 0)
                    {
                        Console.WriteLine("Flor eliminada exitosamente.");
                    }
                    else
                    {
                        Console.WriteLine("No se encontro una flor con ese ID");
                    }
                }
            }
        }


    }

}

*/