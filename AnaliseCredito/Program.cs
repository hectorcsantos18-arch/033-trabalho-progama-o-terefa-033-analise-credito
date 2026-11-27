using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Análise de Crédito ---\n");

        Console.Write("Valor solicitado (R$): ");
        decimal valorEmprestimo = decimal.Parse(Console.ReadLine());

        Console.Write("Quantidade de parcelas: ");
        int parcelas = int.Parse(Console.ReadLine());

        Console.Write("Renda mensal comprovada (R$): ");
        decimal rendaMensal = decimal.Parse(Console.ReadLine());

        Console.WriteLine();

        // Validação básica para evitar divisão por zero ou valores inválidos
        if (valorEmprestimo <= 0 || parcelas <= 0 || rendaMensal <= 0)
        {
            Console.WriteLine("Por favor, informe valores maiores que zero.");
            return;
        }

        decimal valorParcela = valorEmprestimo / parcelas;
        decimal limiteParcela = rendaMensal * 0.30m;

        Console.WriteLine($"Valor da parcela: {valorParcela:C2}");
        Console.WriteLine($"Limite máximo permitido (30% da renda): {limiteParcela:C2}\n");

        if (valorParcela <= limiteParcela)
        {
            Console.WriteLine("Empréstimo AUTORIZADO!");
        }
        else
        {
            Console.WriteLine("Empréstimo NEGADO! O valor da parcela ultrapassa 30% da sua renda.");
        }
    }
}
