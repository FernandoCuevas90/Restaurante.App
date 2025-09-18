using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurante.App
{
    public class Flor
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int CantidadVendida { get; set; }

        


        public Flor()
        {

        }

        public Flor(string nombre, decimal precio, int cantidadVendida, int id)
        {
            Nombre = nombre;
            Precio = precio;
            CantidadVendida = cantidadVendida;
            Id = id;
        }

        public override string ToString()
        {
            return $"Flor: {Nombre}, Precio: ${Precio}, Vendidas: {CantidadVendida}, Id: {Id}";   
        }
    }
}
