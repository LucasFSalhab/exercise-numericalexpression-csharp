
using System;
using System.Diagnostics.CodeAnalysis;
class Program
{
    static void Main(string[] args)
    {
        LerSoma();
        LerSubtracao();
        LerMult();
        LerDiv();
        LerMedia();
    }

    static double LerSoma()
    {
        Console.Write("Digite o primeiro número: ");
        double num1 = double.Parse(Console.ReadLine());

        Console.Write("Digite o segundo número: ");
        double num2 = double.Parse(Console.ReadLine());

        double resultadoSoma = num1 + num2;
        Console.WriteLine($"A soma é: {resultadoSoma}");

        return resultadoSoma;
    }

    static double LerSubtracao()
    {
        Console.WriteLine("Digite o primeiro número: ");
        double num1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o segundo número: ");
        double num2 = double.Parse(Console.ReadLine());

        double resultadoSub = num1 - num2;
        Console.WriteLine($"A subtração é: {resultadoSub}");

        return resultadoSub;
    }

    static double LerMult()
    {
        Console.WriteLine("Digite o primeiro número: ");
        double num1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o segundo número: ");
        double num2 = double.Parse(Console.ReadLine());

        double resultadoMult = num1 * num2;
        Console.WriteLine($"A subtração é: {resultadoMult}");

        return resultadoMult;
    }

    static double LerDiv()
    {
        Console.WriteLine("Digite o primeiro número: ");
        double num1 = double.Parse(Console.ReadLine());

        double num2;
        do
        {
            Console.WriteLine("Digite o segundo número (diferente de 0): ");
            num2 = double.Parse(Console.ReadLine());

            if (num2 == 0)
            {
                Console.WriteLine("O divisor não pode ser zero! Tente novamente.");
            }

        } while (num2 == 0);

        double resultadoDiv = num1 / num2;
        Console.WriteLine($"A divisão é: {resultadoDiv}");

        return resultadoDiv;
    }

    static double LerMedia()
    {
        Console.WriteLine("Digite o primeiro número: ");
        double num1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o segundo número: ");
        double num2 = double.Parse(Console.ReadLine());

        double resultadoMedia = (num1 + num2) / 2;
        Console.WriteLine($"A média desses dois valores é: {resultadoMedia}");

        return resultadoMedia;
    }
}



