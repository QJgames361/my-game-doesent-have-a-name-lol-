import java.util.Random;
import java.util.Scanner;

public class Main {
    private static final Scanner input = new Scanner(System.in);
    private static final Random random = new Random();
    private static int vida = 30;
    private static int energia = 12;
    private static int pocoes = 2;
    private static int ouro = 3;

    public static void main(String[] args) {
        System.out.println("================================");
        System.out.println("   A LENDA DA LUA PARTIDA");
        System.out.println("================================");
        System.out.println("A lua se rachou e sombras cobrem a floresta.");
        System.out.println("Sua missão: recuperar a luz e salvar Brumafria.\n");

        if (escolher("1) Seguir pela floresta", "2) Visitar o vilarejo primeiro") == 2) {
            System.out.println("\nA ferreira lhe dá uma poção e palavras de coragem.");
            pocoes++;
            vida = Math.min(30, vida + 5);
        }

        System.out.println("\n🌲 Um lobo de olhos violetas guarda a ponte.");
        int caminho = escolher("1) Enfrentar o lobo", "2) Pagar 2 moedas para passar", "3) Usar uma poção e correr");
        if (caminho == 1) {
            if (!combate("Lobo das Sombras", 18, 5)) return;
        } else if (caminho == 2 && ouro >= 2) {
            ouro -= 2;
            System.out.println("\nO lobo pega as moedas e deixa você passar.");
        } else if (caminho == 3 && pocoes > 0) {
            pocoes--;
            vida = Math.min(30, vida + 12);
            System.out.println("\nVocê recupera vida e atravessa a ponte.");
        } else {
            System.out.println("\nVocê não tem moedas suficientes. O lobo ataca!");
            vida -= 6;
            if (vida <= 0) { fim(false); return; }
            if (!combate("Lobo das Sombras", 18, 5)) return;
        }

        System.out.println("\n🌉 Na ponte, um fragmento lunar brilha entre as pedras.");
        if (escolher("1) Guardar o fragmento (+4 energia)", "2) Procurar moedas (+2 ouro)") == 1) {
            energia = Math.min(12, energia + 4);
        } else {
            ouro += 2;
        }

        System.out.println("\n🏰 No castelo vazio, um dragão de fumaça protege o último fragmento.");
        if (escolher("1) Entrar no combate", "2) Beber uma poção antes") == 2 && pocoes > 0) {
            pocoes--;
            vida = Math.min(30, vida + 12);
            System.out.println("Você recupera um pouco de vida.");
        }
        if (!combate("Dragão de Fumaça", 30, 6)) return;
        fim(true);
    }

    private static boolean combate(String inimigo, int vidaInimigo, int danoInimigo) {
        System.out.println("\n⚔️ Combate: " + inimigo + "!");
        while (vidaInimigo > 0 && vida > 0) {
            System.out.printf("\nSua vida: %d/30 | Energia: %d | Poções: %d%n", vida, energia, pocoes);
            System.out.println(inimigo + ": " + vidaInimigo + " de vida");
            int acao = escolher("1) Atacar com a espada (8 dano)", "2) Raio arcano (13 dano, custa 6 energia)", "3) Usar poção (+12 vida)");
            int dano = 0;
            if (acao == 1) {
                dano = 8 + random.nextInt(4);
                System.out.println("Você acerta o inimigo!");
            } else if (acao == 2) {
                if (energia >= 6) {
                    energia -= 6;
                    dano = 13 + random.nextInt(4);
                    System.out.println("Um raio de luz atinge o inimigo!");
                } else {
                    System.out.println("Energia insuficiente! Você perde a vez.");
                }
            } else if (pocoes > 0) {
                pocoes--;
                vida = Math.min(30, vida + 12);
                System.out.println("A poção restaura sua vida.");
            } else {
                System.out.println("Você não tem poções! O inimigo aproveita.");
            }

            vidaInimigo -= dano;
            if (vidaInimigo > 0) {
                int recebido = danoInimigo + random.nextInt(4);
                vida -= recebido;
                System.out.println(inimigo + " ataca e causa " + recebido + " de dano.");
            }
        }
        if (vida <= 0) {
            fim(false);
            return false;
        }
        System.out.println("\nVocê venceu " + inimigo + "!");
        return true;
    }

    private static int escolher(String... opcoes) {
        for (String opcao : opcoes) System.out.println(opcao);
        while (true) {
            System.out.print("> ");
            String resposta = input.nextLine().trim();
            try {
                int numero = Integer.parseInt(resposta);
                if (numero >= 1 && numero <= opcoes.length) return numero;
            } catch (NumberFormatException ignored) {
                // Pede uma opção válida abaixo.
            }
            System.out.println("Digite o número de uma opção.");
        }
    }

    private static void fim(boolean venceu) {
        if (venceu) {
            System.out.println("\n✨ A lua volta a brilhar! Brumafria está salva.");
            System.out.println("Você venceu a aventura com " + vida + " de vida e " + ouro + " moedas.");
        } else {
            System.out.println("\n🕯️ Sua aventura termina aqui. Tente novamente!");
        }
    }
}
