namespace Jokenpo;

internal enum Jogada
{
    Pedra = 1,
    Papel = 2,
    Tesoura = 3,
    Lagarto = 4,
    Spock = 5
}

internal enum ResultadoDoJogo
{
    Vitoria,
    Derrota,
    Empate
}

internal record ResultadoDeJogo(string Mensagem, ResultadoDoJogo Tipo);
