using System;

class Program
{
    static readonly Random Sorteio = new();
    static int vida = 30, energia = 12, pocoes = 2, ouro = 3;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "A Lenda da Lua Partida";
        Console.WriteLine("================================");
        Console.WriteLine("   A LENDA DA LUA PARTIDA");
        Console.WriteLine("================================");
        Console.WriteLine("A lua se rachou e sombras cobrem a floresta.");
        Console.WriteLine("Sua missão: recuperar a luz e salvar Brumafria.\n");

        if (Escolher("1) Seguir pela floresta", "2) Visitar o vilarejo primeiro") == 2)
        {
            Console.WriteLine("\nA ferreira lhe dá uma poção e palavras de coragem.");
            pocoes++;
            vida = Math.Min(30, vida + 5);
        }

        Console.WriteLine("\nUm lobo de olhos violetas guarda a ponte.");
        int caminho = Escolher("1) Enfrentar o lobo", "2) Pagar 2 moedas para passar", "3) Usar uma poção e correr");
        if (caminho == 1)
        {
            if (!Combate("Lobo das Sombras", 18, 5)) return;
        }
        else if (caminho == 2 && ouro >= 2)
        {
            ouro -= 2;
            Console.WriteLine("\nO lobo pega as moedas e deixa você passar.");
        }
        else if (caminho == 3 && pocoes > 0)
        {
            pocoes--;
            vida = Math.Min(30, vida + 12);
            Console.WriteLine("\nVocê recupera vida e atravessa a ponte.");
        }
        else
        {
            Console.WriteLine("\nVocê não tem moedas suficientes. O lobo ataca!");
            vida -= 6;
            if (vida <= 0) { Fim(false); return; }
            if (!Combate("Lobo das Sombras", 18, 5)) return;
        }

        Console.WriteLine("\nNa ponte, um fragmento lunar brilha entre as pedras.");
        if (Escolher("1) Guardar o fragmento (+4 energia)", "2) Procurar moedas (+2 ouro)") == 1)
            energia = Math.Min(12, energia + 4);
        else
            ouro += 2;

        Console.WriteLine("\nNo castelo vazio, um dragão de fumaça protege o último fragmento.");
        if (Escolher("1) Entrar no combate", "2) Beber uma poção antes") == 2 && pocoes > 0)
        {
            pocoes--;
            vida = Math.Min(30, vida + 12);
            Console.WriteLine("Você recupera um pouco de vida.");
        }

        if (!Combate("Dragão de Fumaça", 30, 6)) return;
        Fim(true);
    }

    static bool Combate(string inimigo, int vidaInimigo, int danoInimigo)
    {
        Console.WriteLine($"\nCombate: {inimigo}!");
        while (vidaInimigo > 0 && vida > 0)
        {
            Console.WriteLine($"\nSua vida: {vida}/30 | Energia: {energia} | Poções: {pocoes}");
            Console.WriteLine($"{inimigo}: {vidaInimigo} de vida");
            int acao = Escolher("1) Atacar com a espada (8 a 11 dano)",
                               "2) Raio arcano (13 a 16 dano, custa 6 energia)",
                               "3) Usar poção (+12 vida)");
            int dano = 0;

            if (acao == 1)
            {
                dano = 8 + Sorteio.Next(4);
                Console.WriteLine("Você acerta o inimigo!");
            }
            else if (acao == 2 && energia >= 6)
            {
                energia -= 6;
                dano = 13 + Sorteio.Next(4);
                Console.WriteLine("Um raio de luz atinge o inimigo!");
            }
            else if (acao == 2)
            {
                Console.WriteLine("Energia insuficiente! Você perde a vez.");
            }
            else if (pocoes > 0)
            {
                pocoes--;
                vida = Math.Min(30, vida + 12);
                Console.WriteLine("A poção restaura sua vida.");
            }
            else
            {
                Console.WriteLine("Você não tem poções! O inimigo aproveita.");
            }

            vidaInimigo -= dano;
            if (vidaInimigo > 0)
            {
                int recebido = danoInimigo + Sorteio.Next(4);
                vida -= recebido;
                Console.WriteLine($"{inimigo} ataca e causa {recebido} de dano.");
            }
        }

        if (vida <= 0)
        {
            Fim(false);
            return false;
        }

        Console.WriteLine($"\nVocê venceu {inimigo}!");
        return true;
    }

    static int Escolher(params string[] opcoes)
    {
        foreach (string opcao in opcoes) Console.WriteLine(opcao);
        while (true)
        {
            Console.Write("> ");
            string? resposta = Console.ReadLine();
            if (int.TryParse(resposta, out int numero) && numero >= 1 && numero <= opcoes.Length)
                return numero;
            Console.WriteLine("Digite o número de uma opção.");
        }
    }

    static void Fim(bool venceu)
    {
        if (venceu)
        {
            Console.WriteLine("\nA lua volta a brilhar! Brumafria está salva.");
            Console.WriteLine($"Você venceu com {vida} de vida e {ouro} moedas.");
        }
        else
        {
            Console.WriteLine("\nSua aventura termina aqui. Tente novamente!");
        }
        Console.WriteLine("\nAperte Enter para sair.");
        Console.ReadLine();
    }
}
