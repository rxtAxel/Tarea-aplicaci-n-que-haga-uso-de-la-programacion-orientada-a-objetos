using System;
using System.Collections.Generic;

namespace SistemaVehiculosSimple
{
    class Propietario
    {
        private string nombre;

        public string GetNombre()
        {
            return nombre;
        }

        public void SetNombre(string nuevoNombre)
        {
            if (nuevoNombre != "") 
            {
                nombre = nuevoNombre;
            }
        }
    }

    abstract class Vehiculo
    {
        public string marca;
        public Propietario dueño;

        public abstract void Arrancar();
    }

    class Moto : Vehiculo
    {
        public bool tieneCasco;

        public override void Arrancar()
        {
            Console.WriteLine("La moto arranca y aumenta su velocidad");
        }
    }

    class Coche : Vehiculo
    {
        public int puertas;
        public override void Arrancar()
        {
            Console.WriteLine("El carro arranca y aumenta su velocidad");
        }
    }
    class Concesionario
    {
        public List<Vehiculo> lista = new List<Vehiculo>();
    }
    class Program
    {
        static void Main(string[] args)
        {

            Propietario persona = new Propietario();
            persona.SetNombre("Axel");

            Moto miMoto = new Moto();
            miMoto.marca = "Yamaha";
            miMoto.dueño = persona;
            miMoto.tieneCasco = true;

            Coche miCoche = new Coche();
            miCoche.marca = "Lexus";
            miCoche.dueño = persona;
            miCoche.puertas = 4;

            Concesionario tienda = new Concesionario();
            tienda.lista.Add(miMoto);
            tienda.lista.Add(miCoche);

            Console.WriteLine($"Vehículos de {persona.GetNombre()}:");
            foreach (Vehiculo v in tienda.lista)
            {
                Console.WriteLine($"Marca: {v.marca}");
                v.Arrancar(); 
                Console.WriteLine("---------------------");
            }

            Console.ReadLine();
        }
    }
}