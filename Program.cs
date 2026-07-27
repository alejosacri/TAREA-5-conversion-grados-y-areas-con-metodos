using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TAREA_5_conversion_grados_y_areas_con_metodos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //EJERCICIO 1: Crear un método para transformar de grados a radianes

            double conversion, gradosAr;

            Console.WriteLine("Vamos a realizar la conversion de grados a radianes");
            Console.Write("Ingrese el valor en grados: ");
            gradosAr = Convert.ToDouble(Console.ReadLine());

            conversion = Grados_a_Radianes(gradosAr);
            Console.WriteLine($"{gradosAr}° = {conversion} rad");

            Console.WriteLine("-----------------------------------------------------------------------------------");
            //Salto para realizar el otro programa

            //EJERCICIO 2: Crear una aplicación que calcule el área de un círculo, cuadrado o triangulo. Le preguntaremos al usuario a qué figura le quiere calcular el área y dependiendo el caso, ejecutará uno de los 3 métodos.

            Console.WriteLine("Vamor a calcular el area de un circulo, cuadrado o triangulo");
            int seleccion; //Para la seleccion del usuario
            double resultado; //para la devolucion de valores del metodo

            do
            {
                Console.WriteLine("1. Area del circulo");
                Console.WriteLine("2. Area del cuadrado");
                Console.WriteLine("3. Area del triangulo");

                Console.Write("Ingrese la opcion que desea: ");
                seleccion = Convert.ToInt32(Console.ReadLine());
            }
            while (seleccion < 1 || seleccion > 3);

            switch (seleccion)
            {
                case 1:
                    resultado = Area_Circulo();
                    Console.WriteLine($"El area del circulo es: {resultado}");
                break;

                case 2:
                    resultado = Area_Cuadrado();
                    Console.WriteLine($"El area del cuadrado es: {resultado}");
                break;

                case 3:
                    resultado = Area_Triangulo();
                    Console.WriteLine($"El area del triangulo es: {resultado}");
                break;
            }

        }

        static double Grados_a_Radianes(double gradosPa)
        {
            double radianes;

            radianes = gradosPa * (Math.PI / 180); //Math.PI es una constante que representa el valor de π (pi)

            return radianes;
        }

        static double Area_Circulo()
        {
            double radio, area;
            Console.Write("Ingrese el valor del radio del circulo: ");
            radio = Convert.ToDouble(Console.ReadLine());
            area = Math.PI * Math.Pow(radio, 2); //Math.Pow es una funcion que eleva un numero a una potencia
            return area;
        }

        static double Area_Cuadrado()
        {
            double lado, area;
            Console.Write("Ingrese el valor del lado del cuadrado: ");
            lado = Convert.ToDouble(Console.ReadLine());
            area = lado * lado;
            return area;
        }

        static double Area_Triangulo()
        {
            double @base, altura, area;
            Console.Write("Ingrese el valor de la base del triangulo: ");
            @base = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ingrese el valor de la altura del triangulo: ");
            altura = Convert.ToDouble(Console.ReadLine());
            area = (@base * altura) / 2;
            return area;

        }
    }
}
