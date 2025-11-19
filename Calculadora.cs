using System;

namespace CalculadoraConsole
{
    public class Calculadora
    {
        public double Somar(double a, double b) => a + b;
        public double Subtrair(double a, double b) => a - b;
        public double Multiplicar(double a, double b) => a * b;

        public double Dividir(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Não é possível dividir por zero.");
            return a / b;
        }

        public double Potencia(double baseNum, double expoente) => Math.Pow(baseNum, expoente);
        public double RaizQuadrada(double num) => Math.Sqrt(num);
    }
}
