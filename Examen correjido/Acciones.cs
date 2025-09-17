using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listas_genericas
{
    internal class Acciones
    {
        private List<double> Calificaciones = new List<double>();
        public string Nombre { get; set; }
        public string Carrera { get; set; }
        public int Edad { get; set; }
        public Acciones()
        {
            Carrera = "Ingeniería en sistemas";
            Nombre = "Diego";
            Edad = 18;
        }
        public Acciones(string carrera, string nombre, int edad)
        {
            Carrera = carrera;
            Nombre = nombre;
            Edad = edad;
        }
        public void Agregar(double calificacion)
        {
            if (calificacion>=0 && calificacion <= 10)
            {
                Calificaciones.Add(calificacion);
                Console.WriteLine("Calificacion agregada");
            }
        }
        public void Mostrar()
        {
            foreach (var item in Calificaciones)
            {
                Console.WriteLine(item);
            }
        }
        public void Eliminar(double item)
        {
            if (Calificaciones.Contains(item))
            {
                Calificaciones.Remove(item);
            }
            else
            {
                Console.WriteLine("El elemento no existe en la lista.");
            }
        }
        public void Buscar(double item)
        {
            if (Calificaciones.Contains(item))
            {
                Console.WriteLine("El elemento existe en la lista.");
            }
            else
            {
                Console.WriteLine("El elemento no existe en la lista.");
            }
        }
        public double Minimo()
        {
            return Calificaciones.Min();
        }
        public double Maximo()
        {
            return Calificaciones.Max();
        }
        public void OrdenarAscendente()
        {
            Calificaciones.Sort();
        }
        public void OrdenarDescendente()
        {
            Calificaciones.Sort();
            Calificaciones.Reverse();
        }
        public double Primero()
        {
            return Calificaciones.FirstOrDefault();
        }
        public void invertir()
        {
            Calificaciones.Reverse();
        }
        public void Limpiar()
        {
            Calificaciones.Clear();
        }
        public bool Actualizar(int indice, double nuevoNombre)
        {
            if (indice >= 0 && indice < Calificaciones.Count && string.IsNullOrWhiteSpace(nuevoNombre))
            {
                Calificaciones[indice] = nuevoNombre;
                return true;
            }
            return false;
        }
        public void ConvertirAArreglo()
        {
            double[] arreglo = Calificaciones.ToArray();
            Console.WriteLine("Arreglo: ");
            foreach (var item in arreglo)
            {
                Console.WriteLine(item);
            }
        }
        public string ExportarExcel(string nombreArchivo)
        {
            try
            {
                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Lista");
                    for (int i = 0; i < Calificaciones.Count; i++)
                    {
                        worksheet.Cell(i + 1, 1).Value = Calificaciones[i];
                    }
                    workbook.SaveAs(nombreArchivo);
                }
                return "Archivo exportado exitosamente.";
            }
            catch (Exception ex)
            {
                return "Error al exportar el archivo: " + ex.Message;
            }
        }

    }
}