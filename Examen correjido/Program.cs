using ClosedXML.Excel;
using Examen_correjido;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas_genericas
{
    internal class Program
    {
        static void Main(string[] args)
        {            
            while (true)
            {

                switch (Menu())
                {
                    case 1:
                        acc.Agregar();
                        Console.WriteLine("Nombres agregados correctamente.");
                        string nombre = Console.ReadLine();
                        acc.Agregar(nombre);
                        break;
                    case 2:
                        acc.Mostrar();
                        break;
                    case 3:
                        Console.Write("Ingrese el índice a actualizar: ");
                        int indiceActualizar;
                        if (int.TryParse(Console.ReadLine(), out indiceActualizar))
                        {
                            Console.Write("Ingrese el nuevo nombre: ");
                            string nuevoNombre = Console.ReadLine();
                            if (acc.Actualizar(indiceActualizar, nuevoNombre))
                                Console.WriteLine("Nombre actualizado.");
                            else
                                Console.WriteLine("Índice o nombre inválido.");
                        }
                        else
                        {
                            Console.WriteLine("Índice inválido.");
                        }
                        break;
                    case 4:
                        Console.Write("Ingrese el nombre a eliminar: ");
                        string nombreEliminar = Console.ReadLine();
                        acc.Eliminar(nombreEliminar);
                        break;
                    case 5:
                        Console.WriteLine("El minimo es: " + acc.Minimo());
                        break;
                    case 6:
                        Console.WriteLine("El primer valor es: " + acc.Primero());
                        break;
                    case 7:
                        Console.WriteLine("El maximo es: " + acc.Maximo());
                        break;
                    case 8:
                        acc.invertir();
                        break;
                    case 9:
                        acc.OrdenarAscendente();
                        acc.OrdenarDescendente();
                        break;
                    case 10:
                        acc.ConvertirAArreglo();
                        break;
                    case 11:
                        Console.Write("Ingrese la ruta del archivo para exportar: ");
                        string ruta = Console.ReadLine();
                        try
                        {
                            acc.ExportarExcel(ruta);
                            Console.WriteLine("Lista exportada correctamente.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al exportar: {ex.Message}");
                        }
                        break;
                    case 12:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }
        static int Menu()
        {
            Console.WriteLine("--------Menu--------");
            Console.WriteLine("1. Agregar");
            Console.WriteLine("2. Mostrar");
            Console.WriteLine("3. ActualizaR");
            Console.WriteLine("4. Eliminar");
            Console.WriteLine("5. Minimi");
            Console.WriteLine("6. Maximo");
            Console.WriteLine("7. Primero");
            Console.WriteLine("8. Ordenar");
            Console.WriteLine("10. Invertir asc/desc");
            Console.WriteLine("11. Convertir lista a arreglo");
            Console.WriteLine("12. Exportar a excel");
            Console.Write("13.Salir");
            Console.WriteLine("-----------------------");
            int opcion = Convert.ToInt32(Console.ReadLine());
            return opcion;
        }
    }
}
