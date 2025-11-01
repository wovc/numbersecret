using System;

class Progam
{
    static void Main()
    {
        bool play = true;
        Random Random = new Random();
        while (play)
        {
            Console.Clear();
            Console.WriteLine("=======================================");
            Console.WriteLine("     CONSOLE DEVELOPER CONSTING        ");
            Console.WriteLine("=======================================");

            int NumberSecreto = Random.Next(1, 11);
            int Contador = 0;
            bool IsCorreto = false;

            while (!IsCorreto)
            {
                Console.Write("Digite seu palpite: ");
                string? msg = Console.ReadLine();
                Contador++;

                if (int.TryParse(msg, out int player))
                {
                    if (player == NumberSecreto)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n✅ Parabéns você acertou em {Contador} tentativas");
                        Console.ResetColor();
                        IsCorreto = true;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"❌ Ops.. Número incorreto\n");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n⚠️  Opa amigão, digita um número valido ai mn\n");
                    Console.ResetColor();
                }
                Console.Write("Você ainda deseja continuar com o jogo? Digite (y) para sim, e (n) para não: ");
                string? MsgUser = Console.ReadLine()?.Trim()?.ToLower();
                play = (MsgUser == "y");
                if(MsgUser == "n") { break; }
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n Obrigado pela partida!!");
        }
    }
}