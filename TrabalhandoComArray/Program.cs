using System;
using System.Threading;

namespace TrabalhandoComArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("=== Trabalhando com Array ===");
                Console.Write("Digite tamanho do Array: ");

                if (int.TryParse(Console.ReadLine(), out int tamanhoArray))
                {
                    if (tamanhoArray <= 0)
                    {
                        Console.WriteLine("\nO tamanho do array deve ser maior que zero.");
                        Thread.Sleep(1000);
                        Console.Clear();
                        continue;
                    }

                    int[] armazenar = new int[tamanhoArray];

                    for (int i = 0; i < armazenar.Length; i++)
                    {
                        while (true)
                        {
                            Console.Write("Digite o número para armazenar: ");
                            if (int.TryParse(Console.ReadLine(), out int num))
                            {
                                armazenar[i] = num;
                            }
                            else
                            {
                                Console.WriteLine("\nValor inválido!");
                                Console.WriteLine("Tente novamente");
                                continue;
                            }

                            break;
                        }
                    }

                    Console.WriteLine("\n=== Resultado ===");

                    for (int i = 0; i < armazenar.Length; i++)
                    {
                        Console.WriteLine($"Valor armazenado na posicão [{i + 1}]: {armazenar[i]}");
                    }

                    int soma = 0;

                    for (int i = 0; i < armazenar.Length; i++)
                    {
                        soma += armazenar[i];
                    }

                    int maior = armazenar[0];
                    int menor = armazenar[0];

                    for (int i = 0; i < armazenar.Length; i++)
                    {
                        if (armazenar[i] > maior)
                        {
                            maior = armazenar[i];
                        }
                        if (armazenar[i] < menor)
                        {
                            menor = armazenar[i];
                        }
                    }

                    int media = soma / armazenar.Length;

                    Console.WriteLine($"Soma dos valores armazenados: {soma}");
                    Console.WriteLine($"Média do valores armazenados: {media}");
                    Console.WriteLine($"Menor valor armazenados: {menor}");
                    Console.WriteLine($"Maior valor armazenados: {maior}");
                    
                    return;

                }
                else
                {
                    Console.WriteLine("\nValor inválido!");
                    Console.WriteLine("Tente novamente");
                    Thread.Sleep(1000);
                    Console.Clear();
                    continue;
                }

            }
        }
    }
}
