# Jokenpo

Um jogo de console em C# que implementa a versão estendida do Pedra, Papel, Tesoura com Lagarto e Spock.

## Estrutura do projeto

- `Program.cs` - ponto de entrada do aplicativo.
- `Jogo.cs` - lógica principal do jogo, incluindo menu, rodadas, cálculo de resultado, placar e repetição.
- `Model.cs` - tipos compartilhados do jogo (`Jogada`, `ResultadoDoJogo`, `ResultadoDeJogo`).
- `Jokenpo.csproj` - arquivo de projeto .NET.

## Como funciona

1. O usuário escolhe uma jogada digitando um número entre 1 e 5.
2. O computador sorteia uma jogada aleatória.
3. O resultado é calculado com base nas regras do jogo.
4. O placar é atualizado e exibido.
5. O usuário pode jogar novamente ou encerrar o jogo.

## Regras do jogo

- Pedra vence Tesoura e Lagarto.
- Papel vence Pedra e Spock.
- Tesoura vence Papel e Lagarto.
- Lagarto vence Papel e Spock.
- Spock vence Tesoura e Pedra.

## Como executar

### Pré-requisitos

- .NET 8 SDK instalado

### Passo a passo

1. Abra o terminal.
2. Navegue até a pasta do projeto (use o caminho onde você salvou o repositório):
   ```bash
   cd /caminho/para/Jokenpo
   ```
3. Compile o projeto:
   ```bash
   dotnet build
   ```
4. Execute o jogo:
   ```bash
   dotnet run
   ```

### Observações

- Digite apenas números entre 1 e 5 quando solicitado.
- Para jogar novamente, responda `s` ou `sim`.
- Qualquer outra resposta encerra o jogo e exibe o placar final.
