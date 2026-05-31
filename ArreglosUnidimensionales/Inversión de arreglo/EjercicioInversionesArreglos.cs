using ArreglosUnidimensionales.IInterfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArreglosUnidimensionales.Inversión_de_arreglo
{
    public class EjercicioInversionesArreglos : IEjercicios
    {
        public void EjecutarEjercicio()
        {
            int[] numeros = new int[6];

            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write($"Ingrese el número {i + 1}: ");
                numeros[i] = int.Parse(Console.ReadLine());
            }


            for (int i = numeros.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(numeros[i]);
            }
        }
    }
}

