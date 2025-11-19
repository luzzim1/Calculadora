using System;

namespace CalculadoraConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculadora calc = new Calculadora();
            bool continuar = true;

            Console.WriteLine("=== Calculadora Console ===");

            while (continuar)
            {
                Console.WriteLine("\nEscolha a operação:");
                Console.WriteLine("1 - Soma (+)");
                Console.WriteLine("2 - Subtração (-)");
                Console.WriteLine("3 - Multiplicação (*)");
                Console.WriteLine("4 - Divisão (/)");
                Console.WriteLine("5 - Potência (^)");
                Console.WriteLine("6 - Raiz Quadrada (√)");
                Console.WriteLine("0 - Sair");

                Console.Write("Opção: ");
                string opc = Console.ReadLine();

                double num1, num2;

                switch (opc)
                {
                    case "1":
                        Console.Write("Digite o primeiro número: ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Digite o segundo número: ");
                        num2 = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine($"Resultado: {calc.Somar(num1, num2)}");
                        break;
                    case "2":
                        Console.Write("Digite o primeiro número: ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Digite o segundo número: ");
                        num2 = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine($"Resultado: {calc.Subtrair(num1, num2)}");
                        break;
                    case "3":
                        Console.Write("Digite o primeiro número: ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Digite o segundo número: ");
                        num2 = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine($"Resultado: {calc.Multiplicar(num1, num2)}");
                        break;
                    case "4":
                        Console.Write("Digite o primeiro número: ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Digite o segundo número: ");
                        num2 = Convert.ToDouble(Console.ReadLine());
                        try
                        {
                            Console.WriteLine($"Resultado: {calc.Dividir(num1, num2)}");
                        }
                        catch (DivideByZeroException e)
                        {
                            Console.WriteLine($"Erro: {e.Message}");
                        }
                        break;
                    case "5":
                        Console.Write("Digite a base: ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Digite o expoente: ");
                        num2 = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine($"Resultado: {calc.Potencia(num1, num2)}");
                        break;
                    case "6":
                        Console.Write("Digite o número: ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine($"Resultado: {calc.RaizQuadrada(num1)}");
                        break;
                    case "0":
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }

            Console.WriteLine("Obrigado por usar a Calculadora!");
        }
    }
}
