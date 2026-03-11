using System;
using System.Collections.Generic;

namespace tarea_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            menu();
        }

        static void menu()
        {
            Console.WriteLine("----Menú principal----");
            Console.WriteLine("1. Costo de un viaje escolar ");
            Console.WriteLine("2. Desglose de Papel moneda ");
            Console.WriteLine("3. Verificar Números perfectos ");
            Console.WriteLine("4. Verificar edad mínima ");
            Console.WriteLine("5. Clasificación de números enteros ");
            Console.WriteLine("6. Volumen de un cilindro ");
            Console.WriteLine("7. Resultado de un deporte ");
            Console.WriteLine("8. Conversion de Escala térmica ");
            Console.WriteLine("9. Evaluación de Rendimiento académico ");
            Console.WriteLine("10. Cálculo de índice de masa corporal ");
            Console.WriteLine("Ingrese una opción: ");

            int opcion;
            if (!int.TryParse(Console.ReadLine(), out opcion)) return;

            switch (opcion)
            {
                case 1: costoViaje(); menu(); break;
                case 2: papelMoneda(); menu(); break;
                case 3: numPerfectos(); menu(); break;
                case 4: edadMinima(); menu(); break;
                case 5: numEnteros(); menu(); break;
                case 6: cilindro(); menu(); break;
                case 7: resultDeporte(); menu(); break;
                case 8: Escalatermica(); menu(); break;
                case 9: Rendimientoacademcio(); menu(); break;
                case 10: masaCorporal(); menu(); break;

            }
        }

        static void costoViaje()
        {
            Console.Clear();
            Console.WriteLine("-----1. Costo de un viaje escolar-----");
            Console.WriteLine("Ingrese el número de estudiantes: ");
            int estudiantes = int.Parse(Console.ReadLine());

            double costoTotal = csViaje.CalcularCostoViaje(estudiantes);

            double costoPorAlumno = costoTotal / estudiantes;

            Console.WriteLine($"El costo total del viaje escolar es: ${costoTotal:F2}");
            Console.WriteLine($"El costo por estudiante del viaje escolar es: ${costoPorAlumno:F2}");

            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }

        static void papelMoneda()
        {
            Console.Clear();
            Console.WriteLine("-----2. Desglose de Papel moneda-----");
            Console.WriteLine("Ingrese una cantidad de dinero en Q: ");
            double cantidad = double.Parse(Console.ReadLine());

            csDinero.Calcularbilletes(cantidad);

            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }

        static void numPerfectos()
        {
            Console.Clear();
            Console.WriteLine("-----3. Verificar Números perfectos-----");
            Console.WriteLine("Ingrese un número : ");
            int numero = int.Parse(Console.ReadLine());

            if (numero <= 0)
            {
                Console.WriteLine("Debe ingresar un número entero positivo.");
            }
            else
            {
                bool sPerfecto = csPerfecto.EsNumeroPerfecto(numero);

                if (sPerfecto)
                {
                    Console.WriteLine($"El número {numero} ES un número perfecto.");
                }
                else
                {
                    Console.WriteLine($"El número {numero} NO es un número perfecto.");
                }
            }
            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }

        static void edadMinima()
        {
            Console.Clear();
            Console.WriteLine("-----4. Verificar edad mínima-----");
            Console.WriteLine("Ingrese el nombrede la primera persona:");
            string persona1 = Console.ReadLine();
            Console.WriteLine("Ingrese la edad de la primera persona:");
            int edad1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el nombre de la segunda persona:");
            string persona2 = Console.ReadLine();
            Console.WriteLine("Ingrese la edad de la segunda persona:");
            int edad2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el nombre de la tercera persona:");
            string persona3 = Console.ReadLine();
            Console.WriteLine("Ingrese la edad de la tercera persona:");
            int edad3 = int.Parse(Console.ReadLine());

            string resultado = csEdad.VerificarEdadMinima(persona1, edad1, persona2, edad2, persona3, edad3);
            Console.WriteLine(resultado);
            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }

        static void numEnteros()
        {
            Console.Clear();
            Console.WriteLine("-----5. Clasificación de números enteros-----");
            Console.WriteLine("Ingrese un número:");
            int numero = int.Parse(Console.ReadLine());

            Console.WriteLine(csEntero.ClasificarNumeroEntero(numero));
            Console.ReadKey();

            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }

        static void cilindro()
        {
            Console.Clear();
            Console.WriteLine("-----6. Volumen de un cilindro-----");
            Console.WriteLine("Ingrese el radio del cilindro: ");
            double radio = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la altura del cilindro: ");
            double altura = double.Parse(Console.ReadLine());
            double volumen = csCilindro.CalcularVolumenCilindro(radio, altura);
            Console.WriteLine($"El volumen del cilindro es: {volumen:F2}");
            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }

        static void resultDeporte()
        {
            Console.Clear();
            Console.WriteLine("-----7. Resultado de un deporte-----");
            Console.WriteLine("Ingrese el nombre del equipo local: ");
            string local = Console.ReadLine();
            Console.WriteLine("Ingrese el número de goles del equipo local: ");
            int golesLocal = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el nombre del equipo visitante: ");
            string visitante = Console.ReadLine();
            Console.WriteLine("Ingrese el número de goles del equipo visitante: ");
            int golesVisitante = int.Parse(Console.ReadLine());


            string resultado = csFutbol.SolucionResultado(local, visitante, golesLocal, golesVisitante);

            Console.WriteLine(resultado);
            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }

        static void Escalatermica()
        {
            Console.Clear();
            Console.WriteLine("-----8. Conversion de Escala térmica-----");
            Console.WriteLine("Ingrese la temperatura en grados Celsius: ");
            double celsius = double.Parse(Console.ReadLine());

            double fahrenheit = csTemperatura.ConvertirCelsiusAFahrenheit(celsius);

            Console.WriteLine($"{celsius} grados Celsius equivalen a {fahrenheit:F2} grados Fahrenheit.");

            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();
        }
        static void Rendimientoacademcio()
        {
            Console.Clear();
            Console.WriteLine("-----9. Evaluación de Rendimiento académico-----");
            Console.WriteLine("Ingrese la primera nota del estudiamnte: ");
            double nota1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la segunda nota del estudiamnte: ");
            double nota2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la tercera nota del estudiamnte: ");
            double nota3 = double.Parse(Console.ReadLine());

            string rendimiento=csAcademico. EvaluarRendimientoAcademico(nota1, nota2, nota3);

            Console.WriteLine(rendimiento);
            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();

            Console.Clear();
        }
        static void masaCorporal()
        {
            Console.Clear();
            Console.WriteLine("-----10. Cálculo de índice de masa corporal-----");
            Console.WriteLine("Ingrese el peso de la persona en kilogramos: ");
            double peso = double.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la altura de la persona en metros: ");
            double altura = double.Parse(Console.ReadLine());

            string IMC = csSalud.CalcularIMC(peso, altura);

            Console.WriteLine(IMC);
            Console.WriteLine("Presione cualquier tecla para volver al menú...");
            Console.ReadKey();
            Console.Clear();



        }

        // --- DEFINICIÓN DE LAS CLASES  ---

        public class csViaje
        {
            public static double CalcularCostoViaje(int estudiantes)
            {
                if (estudiantes >= 100) return estudiantes * 65.00;
                else if (estudiantes >= 50 && estudiantes <= 99) return estudiantes * 70.00;
                else if (estudiantes >= 30 && estudiantes <= 49) return estudiantes * 95.00;
                else return 4000.00;
            }
        }

        public class csDinero
        {
            public static void Calcularbilletes(double cantidad)
            {
                int valor = (int)cantidad;
                int[] billetes = { 100, 50, 20, 10, 5, 1 };
                int[] cantidadBilletes = new int[billetes.Length];

                for (int i = 0; i < billetes.Length; i++)
                {
                    while (valor >= billetes[i])
                    {
                        cantidadBilletes[i]++;
                        valor -= billetes[i];
                    }
                }
                Console.WriteLine("Cantidad de billetes necesarios:");
                for (int i = 0; i < billetes.Length; i++)
                {
                    if (cantidadBilletes[i] > 0)
                    {
                        Console.WriteLine($"{cantidadBilletes[i]} billete(s) de {billetes[i]} GTQ");
                    }
                }
            }
        }

        public class csPerfecto
        {
            public static bool EsNumeroPerfecto(int numero)
            {
                int sumaDivisores = 0;
                for (int i = 1; i < numero; i++)
                {
                    if (numero % i == 0) sumaDivisores += i;
                }
                return sumaDivisores == numero;
            }
        }

        public class csEdad
        {
            public static string VerificarEdadMinima(string persona1, int edad1, string persona2, int edad2, string persona3, int edad3)
            {
                int edadMinima = 18;
                List<string> personasCumplen = new List<string>();
                if (edad1 >= edadMinima) personasCumplen.Add(persona1);
                if (edad2 >= edadMinima) personasCumplen.Add(persona2);
                if (edad3 >= edadMinima) personasCumplen.Add(persona3);

                if (personasCumplen.Count > 0)
                    return $"Las siguientes personas cumplen con la edad mínima de {edadMinima} años: {string.Join(", ", personasCumplen)}.";
                else
                    return $"Ninguna de las personas cumple con la edad mínima de {edadMinima} años.";
            }
        }

        public class csEntero
        {
            public static string ClasificarNumeroEntero(int numero)
            {
                if (numero > 0) return $"El número {numero} es positivo.";
                else if (numero < 0) return $"El número {numero} es negativo.";
                else return "El número es cero.";
            }
        }

        public class csCilindro
        {
            public static double CalcularVolumenCilindro(double radio, double altura)
            {
                return Math.PI * Math.Pow(radio, 2) * altura;
            }
        }

        public class csFutbol
        {
            public static string SolucionResultado(string local, string visitante, int golesLocal, int golesVisitante)
            {
                if (golesLocal > golesVisitante)
                    return $"El equipo {local} ganó con un marcador de {golesLocal} a {golesVisitante}.";
                else if (golesVisitante > golesLocal)
                    return $"El equipo {visitante} ganó con un marcador de {golesVisitante} a {golesLocal}.";
                else
                    return $"El partido entre {local} y {visitante} terminó en empate con un marcador de {golesLocal} a {golesVisitante}.";
            }
        }

        public class csTemperatura
        {
            public static double ConvertirCelsiusAFahrenheit(double celsius)
            {
                return (celsius * 9 / 5) + 32;
            }
        }

        public class csAcademico {
        
        public static string EvaluarRendimientoAcademico(double nota1, double nota2, double nota3)
            {
                double promedio = (nota1 + nota2 + nota3) / 3;
                if (promedio >= 61) return $"El alumno esta aprobado {promedio:F2}.";
                else return $"El alumno esta reprobado {promedio:F2}.";
            }

        }



        public class csSalud {
        
        public static string CalcularIMC(double peso, double altura)
            {
                double imc = peso / Math.Pow(altura, 2);
                if (imc < 18.5) return $"El IMC es {imc:F2}. Bajo peso.";
                else if (imc >= 18.5 && imc < 25) return $"El IMC es {imc:F2}. Peso normal.";
                else if (imc >= 25 && imc < 30) return $"El IMC es {imc:F2}. Sobrepeso.";
                else return $"El IMC es {imc:F2}. Obesidad.";
            }

        }



    }
}