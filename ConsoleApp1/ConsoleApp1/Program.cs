using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Lista fixa de números secretos
        List<int> secretos = new List<int> { 3, 4, 7, 8, 11, 13, 16 };

        Console.WriteLine("Digite palpites (um por vez). Informe número negativo para sair:");

        while (true)
        {
            Console.Write("Seu palpite: ");
            if (!int.TryParse(Console.ReadLine(), out int palpite))
            {
                Console.WriteLine("Entrada inválida. Tente novamente.");
                continue;
            }

            // Se o palpite for negativo, encerra o programa
            if (palpite < 0)
            {
                Console.WriteLine("Programa encerrado.");
                return;
            }

            bool acertou = false;

            foreach (int secreto in secretos)
            {
                // pula secret number par
                if (secreto % 2 == 0)
                    continue;

                if (palpite == secreto)
                {
                    Console.WriteLine("Acertou!");
                    acertou = true;
                    break;
                }
            }

            if (!acertou)
            {
                Console.WriteLine("Não acertou, tente outro.");
            }
        }
    }
}
