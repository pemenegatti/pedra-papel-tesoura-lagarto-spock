namespace Jokenpo;

internal static class Jogo
{
    private static readonly IReadOnlyDictionary<Jogada, IReadOnlyDictionary<Jogada, string>> Regras =
        new Dictionary<Jogada, IReadOnlyDictionary<Jogada, string>>
    {
        [Jogada.Pedra] = new Dictionary<Jogada, string>
        {
            [Jogada.Tesoura] = "quebra Tesoura",
            [Jogada.Lagarto] = "esmaga Lagarto"
        },
        [Jogada.Papel] = new Dictionary<Jogada, string>
        {
            [Jogada.Pedra] = "cobre Pedra",
            [Jogada.Spock] = "refuta Spock"
        },
        [Jogada.Tesoura] = new Dictionary<Jogada, string>
        {
            [Jogada.Papel] = "corta Papel",
            [Jogada.Lagarto] = "decapita Lagarto"
        },
        [Jogada.Lagarto] = new Dictionary<Jogada, string>
        {
            [Jogada.Papel] = "come Papel",
            [Jogada.Spock] = "envenena Spock"
        },
        [Jogada.Spock] = new Dictionary<Jogada, string>
        {
            [Jogada.Tesoura] = "quebra Tesoura",
            [Jogada.Pedra] = "vaporiza Pedra"
        }
    };

    public static void Executar()
    {
        int vitorias = 0;
        int derrotas = 0;
        int empates = 0;

        while (true)
        {
            Console.Clear();
            MostrarMenu();

            if (!LerEscolha(out Jogada jogador))
            {
                ImprimirOpcaoInvalida();
                continue;
            }

            Jogada computador = GerarJogadaComputador();
            ApresentarEscolhas(jogador, computador);

            ResultadoDeJogo resultado = CalcularResultado(jogador, computador);
            Console.WriteLine(resultado.Mensagem);

            AtualizarPlacar(resultado.Tipo, ref vitorias, ref derrotas, ref empates);
            MostrarPlacar(vitorias, derrotas, empates);
            Console.WriteLine();

            if (!PerguntarRepetir())
            {
                MostrarResultadoFinal(vitorias, derrotas, empates);
                break;
            }
        }
    }

    private static void ImprimirOpcaoInvalida()
    {
        Console.WriteLine("\nOpção inválida. Digite um número de 1 a 5.\n");
        Console.Write("Pressione qualquer tecla para continuar...");
        Console.ReadKey(true);
    }

    private static void MostrarMenu()
    {
        Console.WriteLine("======================================");
        Console.WriteLine(" PEDRA • PAPEL • TESOURA • LAGARTO • SPOCK");
        Console.WriteLine("======================================\n");

        foreach (Jogada jogada in Enum.GetValues<Jogada>())
        {
            Console.WriteLine($"  {(int)jogada} - {jogada}");
        }

        Console.Write("\nEscolha sua jogada: ");
    }

    private static bool LerEscolha(out Jogada jogada)
    {
        jogada = default;
        string? entrada = Console.ReadLine();

        if (!int.TryParse(entrada, out int opcao) || !Enum.IsDefined(typeof(Jogada), opcao))
            return false;

        jogada = (Jogada)opcao;
        return true;
    }

    private static Jogada GerarJogadaComputador()
        => (Jogada)Random.Shared.Next(1, Enum.GetValues<Jogada>().Length + 1);

    private static void ApresentarEscolhas(Jogada jogador, Jogada computador)
    {
        Console.WriteLine($"\nVocê escolheu: {jogador}");
        Console.WriteLine($"Computador escolheu: {computador}\n");
    }

    private static ResultadoDeJogo CalcularResultado(Jogada jogador, Jogada computador)
    {
        if (jogador == computador)
            return new("🤝 Empate!", ResultadoDoJogo.Empate);

        if (Regras[jogador].TryGetValue(computador, out string? acao))
            return new($"🎉 Você venceu! {jogador} {acao}.", ResultadoDoJogo.Vitoria);

        if (Regras[computador].TryGetValue(jogador, out acao))
            return new($"💻 Computador venceu! {computador} {acao}.", ResultadoDoJogo.Derrota);

        throw new InvalidOperationException(
            $"Combinação não mapeada nas regras: {jogador} vs {computador}. Verifique o dicionário de regras.");
    }

    private static void AtualizarPlacar(ResultadoDoJogo resultado, ref int vitorias, ref int derrotas, ref int empates)
    {
        switch (resultado)
        {
            case ResultadoDoJogo.Vitoria:
                vitorias++;
                break;
            case ResultadoDoJogo.Derrota:
                derrotas++;
                break;
            case ResultadoDoJogo.Empate:
                empates++;
                break;
        }
    }

    private static void MostrarPlacar(int vitorias, int derrotas, int empates)
    {
        Console.WriteLine($"Placar: Você {vitorias} x {derrotas} Computador | Empates: {empates}");
    }

    private static bool PerguntarRepetir()
    {
        Console.Write("Jogar novamente? (s/n): ");
        string resposta = Console.ReadLine()?.Trim().ToLowerInvariant() ?? string.Empty;
        return resposta is "s" or "sim";
    }

    private static void MostrarResultadoFinal(int vitorias, int derrotas, int empates)
    {
        Console.WriteLine("\n=== Fim do jogo ===");
        Console.WriteLine($"Placar final: Você {vitorias} x {derrotas} Computador | Empates: {empates}");

        if (vitorias > derrotas)
            Console.WriteLine("🏆 Parabéns, você ganhou o jogo!");
        else if (derrotas > vitorias)
            Console.WriteLine("🤖 O computador venceu o jogo. Boa tentativa!");
        else
            Console.WriteLine("🤝 O jogo terminou empatado.");
    }
}
