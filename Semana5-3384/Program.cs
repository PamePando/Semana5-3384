using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace Semana5_3384
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Implementar una cuenta regresiva usando FOR, desde 5 

            for (int i = 5; i >= 0; i--)
            {
                Console.Clear();
                Console.Beep(910, 675);
                Console.WriteLine("▓▓" + i + "▓▓");
                Thread.Sleep(600);
            }
            //Un programa que pida las notas de n alumnos y muestre: el promedio grupal,
            //el números de aprobados y desaprobados >=11.5
            int desaprobados = 0; int aprobados = 0;
            float Acumulado = 0;
            Console.WriteLine("cuantas notas se van a registrar?: ");
            int cantidad = int.Parse(Console.ReadLine());  //cantidad = 50

            for (int i = 0; i < cantidad; i++) //iterancion = repeticion
            { 
                Console.WriteLine("ingrese la nota "+(i+1)+": ");
                float nota = float.Parse(Console.ReadLine());
                if (nota >= 11.5)
                {
                    aprobados++;
                }
                else
                {
                    desaprobados++;
                }    
                Acumulado += nota;

            }
            Console.WriteLine("el N° de aprobados es: " + aprobados);
            Console.WriteLine("el N° de desaprobados es: " + desaprobados);
            Console.WriteLine("el promedio grupal es: " + (Acumulado / cantidad));




        }
        



    



    }



}
