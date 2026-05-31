using ArreglosUnidimensionales.IInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArreglosUnidimensionales.Ventas_diarias
{
    public class EjercicioVentas : IEjercicios
    {

        public void EjecutarEjercicio()
        {
            
            double [] ventasDiarias = new double[7];
            string[] diasSemana = new string[7] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };


            double totalVendido = 0;
            double promedioDiario;
            double mayor;
            int diaVentaMax = 0;

            for (int i = 0; i < ventasDiarias.Length; i++)
            {
                Console.Write($"Ingrese el monto vendido el día {diasSemana[i]}: ");
                ventasDiarias[i] = Convert.ToDouble(Console.ReadLine());

                if (ventasDiarias[i] < 0)
                {
                    Console.WriteLine("Error: La venta no puede ser negativa.");
                    i--;
                }
            }


            mayor = ventasDiarias[0];

            for (int i = 0; i < ventasDiarias.Length; i++)
            {
                totalVendido =  totalVendido + ventasDiarias[i];

                if (mayor < ventasDiarias[i])
                {
                    mayor = ventasDiarias[i];
                    diaVentaMax = i;
                }

            }

            promedioDiario =  totalVendido / ventasDiarias.Length;

            Console.WriteLine("Resultados de ventas:");
            Console.WriteLine($"El total vendido en la semana es: {totalVendido}");
            Console.WriteLine($"El promedio diario de ventas es: {promedioDiario}");
            Console.WriteLine($"El día con mayor venta fue {diasSemana[diaVentaMax]} con un total de {mayor}");





        }
    }
}
