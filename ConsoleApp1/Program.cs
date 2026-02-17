using System.ComponentModel.Design;
using System.Diagnostics;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ControlDeTemperatura();
        }

        static void Factorial()
        {
            // Realizar un algoritmo que calcule el factorial de un número

            Console.WriteLine("Ingrese un número para calcular su factorial:");
            int numero = Convert.ToInt32(Console.ReadLine());

            int factorial = 1;

            for (int i = 1; i <= numero; i++)
            {
                factorial *= i;
                Console.WriteLine(factorial);
            }


        }



        static void Tiquetes()
        {
            int medellinM = 0;
            int medellinBR = 0;
            int medellinPL = 0;
            int medellinBM = 0;
            int medellinMT = 0;
            int medellinB = 0;

            int totalTiquetes = 0;
            int tiquetesDisponibles = 200;


            while (true)

            {
                if (tiquetesDisponibles == 0)
                {
                    Console.WriteLine("No hay más tiquetes disponibles.");
                    break;
                }
                Console.WriteLine("ingresa la ruta a la cual se dirige");
                Console.WriteLine("1. Medellin - Miami ");
                Console.WriteLine("2. Medellin - Bogota - Roma ");
                Console.WriteLine("3. Medellin - Panama - Los Angeles ");
                Console.WriteLine("4. Medellin - Bogota - Madrid ");
                Console.WriteLine("5. Medellin - Miami - Toronto ");
                Console.WriteLine("6. Medellin - Buenos Aires ");
                Console.WriteLine("7. Salir ");

                int opc = Convert.ToInt32(Console.ReadLine());

                if (opc == 7)
                    break;

                Console.WriteLine("cuantos tiquetes vas a comprar : ");
                int tiquetes = Convert.ToInt32(Console.ReadLine());


                if (tiquetes > tiquetesDisponibles)
                {
                    Console.WriteLine("tiquetes insuficientes ");
                    return;

                }

                switch (opc)
                {
                    case 1:
                        medellinM += tiquetes;
                        break;
                    case 2:
                        medellinBR += tiquetes;
                        break;
                    case 3:
                        medellinPL += tiquetes;
                        break;
                    case 4:
                        medellinBM += tiquetes;
                        break;
                    case 5:
                        medellinBR += tiquetes;
                        break;
                    case 6:
                        medellinPL += tiquetes;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, ingrese una opción del 1 al 7.");
                        break;

                }
                totalTiquetes += tiquetes;
                tiquetesDisponibles -= tiquetes;

                Console.WriteLine("compra realizada con exito");

            }
            Console.WriteLine("\n===== RESUMEN DEL DÍA =====");
            Console.WriteLine($"Medellin - Miami: {medellinM}");
            Console.WriteLine($"Medellin - Bogota - Roma: {medellinBR}");
            Console.WriteLine($"Medellin - Panama - Los Angeles: {medellinPL}");
            Console.WriteLine($"Medellin - Bogota - Madrid: {medellinBM}");
            Console.WriteLine($"Medellin - Miami - Toronto: {medellinMT}");
            Console.WriteLine($"Medellin - Buenos Aires: {medellinB}");
            Console.WriteLine("---------------------------");
            Console.WriteLine($"TOTAL TIQUETES VENDIDOS: {totalTiquetes}");
            Console.WriteLine($"TIQUETES NO VENDIDOS: {tiquetesDisponibles}");

        }



        static void Matricula()
        {
            int estudiantes = 100;
            int cargoFijo = 12500;
            int cargoVariableMinimo = 18000;
            int totalMatriculas = 0;

            for (int i = 1; i <= estudiantes; i++)
            {
                Console.WriteLine($"\nEstudiante #{i}");

                Console.Write("Ingrese N° de Carnet: ");
                string carnet = Console.ReadLine() ?? "NN";

                Console.Write("Ingrese valor del crédito: ");
                int valorCredito = Convert.ToInt32(Console.ReadLine());

                Console.Write("Ingrese número de créditos: ");
                int numeroCreditos = Convert.ToInt32(Console.ReadLine());


                int cargoVariable = valorCredito * numeroCreditos;


                if (cargoVariable < cargoVariableMinimo)
                {
                    cargoVariable = cargoVariableMinimo;
                }


                int totalPagar = cargoFijo + cargoVariable;


                totalMatriculas += totalPagar;


                Console.WriteLine("\n--- Detalle de Matrícula ---");
                Console.WriteLine($"Carnet: {carnet}");
                Console.WriteLine($"Cargo fijo: ${cargoFijo}");
                Console.WriteLine($"Cargo variable: ${cargoVariable}");
                Console.WriteLine($"Total a pagar: ${totalPagar}");
            }
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine($"TOTAL DE TODAS LAS MATRÍCULAS: ${totalMatriculas}");
        }



        static void Cajero()
        {
            // Valor decimal correcto: sin coma y con sufijo 'm' para tipo decimal.
            int salarioInicial = 1000;
            bool salir = true;
            while (salir)
            {
                Console.WriteLine("************* Menu *************");
                Console.WriteLine("1. Consultar");
                Console.WriteLine("2. Depositar Dienero");
                Console.WriteLine("3. Retirar Dienero");
                Console.WriteLine("4. Salir");
                if (int.TryParse(Console.ReadLine(), out int opc))
                {
                    if (opc == 1)
                    {
                        Console.WriteLine($"Su saldo disponible es de: ${salarioInicial}");
                    }
                    else if (opc == 2)
                    {
                        Console.WriteLine("Ingrese el monto a depositar: ");
                        if (int.TryParse(Console.ReadLine(), out int deposito))
                        {
                            salarioInicial += deposito;
                            Console.WriteLine($"todo salio bien su nuevo saldo es de : ${salarioInicial}");

                        }
                        else
                        {
                            Console.WriteLine("Por favor, ingrese un número entero, monto no valido.");
                        }
                    }
                    else if (opc == 3)
                    {
                        Console.WriteLine("ingresa el monto a retirar: ");
                        if (int.TryParse(Console.ReadLine(), out int retiro))
                        {
                            if (retiro > salarioInicial)
                            {
                                Console.WriteLine("saldo insuficiente");
                            }
                            else
                            {
                                salarioInicial -= retiro;
                                Console.WriteLine($"todo salio bien su nuevo saldo es de : ${salarioInicial}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Monto de retiro no válido. Por favor, ingrese un número entero.");
                        }

                    }
                    else if (opc == 4)
                    {
                        salir = false;
                        Console.WriteLine("muchas gracias por simular tener plata Feliz noche ");

                    }
                    else
                    {
                        Console.WriteLine("Opción no válida. Por favor, ingrese un número del 1 al 4.");

                    }
                }
            }
        }



        static void ControlDeTemperatura()
        {
            int dias = 1;
            int i = 1;
            int temperatura;
            int sumaTemperatura = 0;
            int calurosos = 0;
            int frios = 0;
            Console.Write("de cuantos dias quiere ingresar la temperatura : ");
            if (int.TryParse(Console.ReadLine(), out dias))
            {
                for (; i <= dias;)
                {
                    Console.Write($"Digite la temperatura del dia {i} =   ");
                    if (int.TryParse(Console.ReadLine(), out temperatura))
                    {
                        if (temperatura >= -10 && temperatura <= 50)
                        {
                            Console.WriteLine();
                            Console.WriteLine($"Temperatura del dia {i} = {temperatura}");
                            if (temperatura >= 30)
                            {
                                calurosos++;
                            }
                            else
                            {
                                frios++;
                            }
                            sumaTemperatura += temperatura;
                            i++;
                        }
                        else
                        {
                            Console.WriteLine("*******************************************************************");
                            Console.WriteLine("digite una temperatura valida");
                            Console.WriteLine("*******************************************************************");
                        }

                    }
                        
                }
                double promedio = (double)sumaTemperatura / dias;

                Console.WriteLine("*******************************************************************");
                Console.WriteLine($"calurosos = {calurosos}\nfrios = {frios}");
                Console.WriteLine();
                Console.WriteLine($"el promedio de las temperaturas es de {promedio}");
            } else
            {
                Console.WriteLine("DIGITE UN NUMERO NO UNA LETRA CARE NALGA ");
            }

        }



        static void Tienda()
        {
            int productos ;
            int precio ;
            double total = 0;
            double descuento = 0;

            Console.WriteLine("cuantos productos quiere registrar: ");
            //Este while hace que el programa no continúe hasta que el usuario escriba un número entero válido y mayor que 0.
            while (!int.TryParse(Console.ReadLine(), out productos) || productos <= 0)
            {
                Console.WriteLine("Digite una cantidad válida:");
            }

            for (int i = 1; i <= productos;i++)
            {
                Console.WriteLine($"digita el precio del producto {i}");
                //Este while hace que el programa no avance hasta que el usuario escriba un número válido y que no sea negativo.
                while (!int.TryParse(Console.ReadLine(), out precio) || precio < 0) 
                { 
                    Console.WriteLine("Digite un precio valido care nalga") ;
                }
                total += precio ;
            }

            if (total >= 500)
            {
                descuento = total * 0.20;

            }
            else if (total >= 200 && total < 500)
            {
                descuento = total * 0.10;
            }
            else
            {
                descuento = 0;
            }

            double totalPagar = total - descuento;
            Console.WriteLine();
            Console.WriteLine("*************************************");
            Console.WriteLine($"Total sin descuento: {total}");
            Console.WriteLine($"Valor del descuento: {descuento}");
            Console.WriteLine($"Total final a pagar: {totalPagar}");

        }
    }
}

