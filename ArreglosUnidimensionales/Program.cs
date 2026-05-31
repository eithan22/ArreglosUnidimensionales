using ArreglosUnidimensionales.IInterfaces;
using ArreglosUnidimensionales.Inversión_de_arreglo;
using ArreglosUnidimensionales.Temperaturas;
using ArreglosUnidimensionales.Ventas_diarias;

class Program
{
    static void Main()
    {
        IEjercicios ventas = new EjercicioVentas();
        IEjercicios temperaturas = new EjercicioTemperatura();
        IEjercicios inversion = new EjercicioInversionesArreglos();


        while (true) {
            Console.WriteLine("Seleccione un ejercicio:");
            Console.WriteLine("1. Ventas");
            Console.WriteLine("2. Temperaturas");
            Console.WriteLine("3. Inversión de arreglos");
            Console.WriteLine("4. Salir");
            Console.Write("Ingrese su opción: ");

            string opcion = Console.ReadLine();
            Console.Clear();

            

            switch (opcion)
            {
                case "1":
                    
                    Console.WriteLine("Ventas");
                    ventas.EjecutarEjercicio();
                    break;

                case "2":
                    Console.WriteLine("Temperaturas");
                    temperaturas.EjecutarEjercicio();
                    break;

                case "3":
                    Console.WriteLine("Inversión de arreglos");
                    inversion.EjecutarEjercicio();
                    break;

                case "4":
                    Console.WriteLine("sALIENDO .....");
                    return;

                default:
                    Console.WriteLine("Opción no válida. Intente nuevamente.");
                    break;
            }
           

        }
    }
}