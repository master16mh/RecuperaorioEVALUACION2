using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace RecuperaorioEVALUACION2
{
    public class Recuperacion
    {
        public static void Leer()
        {
            var txt = "C:\\Users\\Estudiante\\Desktop\\DatosRecuperacion.txt";

            var leer = File.ReadAllLines(txt);

            // Mostrar CANTIDAD de productos. OK
            var cantProd = leer.Count();
            Console.WriteLine($"Cantidad de productos:{cantProd}");


            Console.WriteLine("---------------------");
            Console.WriteLine("");

            // Mostrar CANTIDAD de productosDistintos. OK
            var cantProdDistintos = leer.Distinct().Count();
            Console.WriteLine($"Cantidad de productos distintos:{cantProdDistintos}");

            // Mostrar la lista ordenada descendnte. OK
            Console.WriteLine("---------------------");
            Console.WriteLine("Ordenado descendente:");
            Console.WriteLine("");
            var ordendescendente = leer.OrderByDescending(n => n).ToList();
            foreach ( var orden in ordendescendente )
            {
                Console.WriteLine(orden);
            }


            //Mostrar una lista que contenga los productos que comiencen con "C" y termina con "a", //ok
            Console.WriteLine("---------------------");
            Console.WriteLine("Empiezan con C y terminan con A:");

            var listaEmpiezaCyterminaconA = leer.Where(n => n.StartsWith("C") && n.EndsWith("a")).ToList();

            foreach (var emp in listaEmpiezaCyterminaconA)
            {
                Console.WriteLine(emp);
            }

            //Mostrar el primero de la lista anterior. Ok

            var primero = leer.Where(n => n.StartsWith("C") && n.EndsWith("a")).FirstOrDefault();
            Console.WriteLine($"Primero de la lista anterior:{primero}");

            //Ordenar la lista en forma Ascendente listarla mostrando el índice de cada uno.
            Console.WriteLine("Ordenar la lista en forma Ascendente listarla mostrando el índice de cada uno.");
            var ordenado = leer.OrderBy(n => n).Select((nombre, indice) => new{Indice = indice,Nombre = nombre});
            foreach(var item in ordenado)
            { 
                Console.WriteLine($"{item.Indice}: {item.Nombre}");
            }

           var nuevoArchivo = @"C:\Users\Estudiante\Desktop\ResultadoRecuperacion.txt";

            using (StreamWriter sw = new StreamWriter(nuevoArchivo))
            {
                sw.WriteLine($"Cantidad de productos: {cantProd}");
                sw.WriteLine();

                sw.WriteLine($"Cantidad de productos distintos: {cantProdDistintos}");
                sw.WriteLine();

                sw.WriteLine("Ordenado descendente:");
                foreach (var orden in ordendescendente)
                {
                    sw.WriteLine(orden);
                }

                sw.WriteLine();

                sw.WriteLine("Empiezan con C y terminan con A:");
                foreach (var emp in listaEmpiezaCyterminaconA)
                {
                    sw.WriteLine(emp);
                }

                sw.WriteLine();

                sw.WriteLine($"Primero de la lista anterior: {primero}");
                sw.WriteLine();

                sw.WriteLine("Lista ascendente con índice:");
                foreach (var item in ordenado)
                {
                    sw.WriteLine($"{item.Indice}: {item.Nombre}");
                }
            }

            Console.WriteLine($"Archivo generado: {nuevoArchivo}");
        }
    }
}
