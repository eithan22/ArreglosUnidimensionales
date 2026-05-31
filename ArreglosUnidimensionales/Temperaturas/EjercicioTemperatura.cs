using ArreglosUnidimensionales.IInterfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace ArreglosUnidimensionales.Temperaturas
{
    public class EjercicioTemperatura : IEjercicios
    {
        public void EjecutarEjercicio()
        {
            double[] Temperaturas = new double[10];
            double TempAlta = 0;
            double TempBaja = 0;
            double PromedioTemp = 0;
            int DiasEncima30 = 0;
            double suma = 0;

            for (int i = 0; i < Temperaturas.Length; i++)
            {
                Console.Write($"Ingrese la temperatura del día {i + 1}: ");
                Temperaturas[i] = Convert.ToDouble(Console.ReadLine());

                if (Temperaturas[i] < -273.15)
                {
                    Console.WriteLine("Error: La temperatura no puede ser menor que el cero absoluto.");
                    i--;
                }
            }

            TempAlta = Temperaturas[0];
            TempBaja = Temperaturas[0];

            for (int i = 0;i < Temperaturas.Length; i++)
            {
                suma = suma + Temperaturas[i];

                

                if (TempAlta < Temperaturas[i])
                {
                    TempAlta = Temperaturas[i];
                }

                if (TempBaja > Temperaturas[i])
                {
                    TempBaja = Temperaturas[i];
                }

                if (Temperaturas[i] > 30)
                {
                    DiasEncima30++;
                }

            }

            PromedioTemp = suma / Temperaturas.Length;

            Console.WriteLine("Resultados: ");
            Console.WriteLine($"La temperatura más alta registrada es: {TempAlta}");
            Console.WriteLine($"La temperatura más baja registrada es: {TempBaja}");
            Console.WriteLine($"El promedio de las temperaturas es: {PromedioTemp}");
            Console.WriteLine($"La cantidad de días con temperatura superior a 30 grados es: {DiasEncima30}");

        }
    }
}
