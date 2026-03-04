using System;

int quantidade;
string input;

Console.WriteLine("SÉRIE DE FIBONACCI");
Console.Write("Quantos termos deseja ver? ");
input = Console.ReadLine();

if (int.TryParse(input, out quantidade) && quantidade > 0)
{
    Console.WriteLine("\nSérie de Fibonacci:");
    
    int primeiro = 0;
    int segundo = 1;
    
       Console.Write($"{primeiro} ");
    
      if (quantidade == 1)
    {
        Console.WriteLine();
        return;
    }
    
        Console.Write($"{segundo} ");
    quantidade -= 2;  
    
    int i = 3;  
    while (i <= quantidade)
    {
        int proximo = primeiro + segundo;
        Console.Write($"{proximo} ");
        
        primeiro = segundo;
        segundo = proximo;
        i++;
    }
}
else
{
    Console.WriteLine("Digite um número válido!");
}

Console.WriteLine("\nFim da série.");
Console.ReadKey();
