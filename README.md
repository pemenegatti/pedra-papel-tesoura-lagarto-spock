# ✊ Jokenpo CLI

Um jogo de console em C# que implementa a versão expandida do Pedra, Papel, Tesoura — incluindo Lagarto e Spock, popularizada pela série *The Big Bang Theory*.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp&logoColor=white)
![License](https://img.shields.io/badge/license-MIT-blue)

## 🎮 Demonstração

```
======================================
 PEDRA • PAPEL • TESOURA • LAGARTO • SPOCK
======================================

  1 - Pedra
  2 - Papel
  3 - Tesoura
  4 - Lagarto
  5 - Spock

Escolha sua jogada: 3

Você escolheu: Tesoura
Computador escolheu: Papel

🎉 Você venceu! Tesoura corta Papel.
Placar: Você 1 x 0 Computador | Empates: 0
```

## 📜 Regras

Cada jogada vence outras duas:

| Jogada   | Vence contra         |
|----------|----------------------|
| Pedra    | Tesoura, Lagarto     |
| Papel    | Pedra, Spock         |
| Tesoura  | Papel, Lagarto       |
| Lagarto  | Papel, Spock         |
| Spock    | Tesoura, Pedra       |

## 🚀 Como executar

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Executando

```bash
git clone https://github.com/pemenegatti/jokenpo-cli.git
cd jokenpo-cli
dotnet run
```

## 📁 Estrutura do projeto

```
Jokenpo/
├── Program.cs        # Ponto de entrada
├── Jogo.cs           # Lógica do jogo (menu, rodadas, placar)
├── Model.cs          # Tipos do domínio (Jogada, ResultadoDoJogo)
├── Jokenpo.csproj    # Configuração do projeto .NET
└── README.md
```

## 🛠️ Tecnologias

- **C# 12** com features modernas (records, file-scoped namespaces, pattern matching)
- **.NET 8** — última versão LTS
- Sem dependências externas

## 💡 Funcionalidades

- Versão expandida com 5 jogadas (Pedra, Papel, Tesoura, Lagarto, Spock)
- Placar acumulado entre rodadas
- Resultado final com resumo ao encerrar
- Validação de entrada do usuário
- Interface limpa com `Console.Clear()` entre rodadas

## 📝 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.
