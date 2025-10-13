# 🎯 Desafio dti digital - Jogo "Adivinhe o Número"

![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet)
![React](https://img.shields.io/badge/React-19-61DAFB?logo=react)
![Status](https://img.shields.io/badge/Status-Concluído-4CAF50)

## 📝 Descrição

Este projeto é a solução para o desafio prático do processo seletivo da **dti digital**. Trata-se de uma aplicação web Full Stack onde o usuário deve adivinhar um número secreto entre 1 e 100, gerado aleatoriamente pelo sistema, com feedback instantâneo a cada tentativa.

---

## ✨ Funcionalidades Principais

-   **Tela de Início:** Apresentação clara e objetiva do jogo antes de começar.
-   **Geração de Número Aleatório:** Realizada e mantida de forma segura no backend.
-   **Sistema de Palpites:** O usuário pode submeter palpites de forma intuitiva.
-   **Feedback Instantâneo:** O sistema informa se o palpite foi muito alto, muito baixo ou correto.
-   **Animação de Feedback:** Uma animação de "roleta" é exibida enquanto o sistema processa o palpite, melhorando a experiência do usuário.
-   **Nova Rodada:** Ao acertar o número, o usuário é parabenizado e pode iniciar uma nova partida com um clique.

---

## 🚀 Rodando o Projeto Localmente

Siga os passos abaixo para executar a aplicação em seu ambiente de desenvolvimento.

### ✅ Pré-requisitos

Certifique-se de ter instalado:
-   [.NET SDK 8.0+](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0)
-   [Node.js 18+](https://nodejs.org/en/) (que inclui o npm)

### 1. Clone o Repositório

```bash
git clone <URL_DO_REPOSITORIO_PRIVADO>

cd <NOME_DA_PASTA_DO_PROJETO>
```
### 2. Configure e Rode o Backend (.NET)
Abra um terminal e navegue até a pasta da API:

```bash
cd backend/Dti.GuessTheNumber.Api
dotnet run
```
O servidor será iniciado e estará escutando em http://localhost:5080. Mantenha este terminal em execução.

### 3. Configure e Rode o Frontend (React)
Abra um novo terminal e navegue até a pasta da interface do usuário:

```bash
cd frontend/guessing-game-ui

# Instale as dependências (apenas na primeira vez)
npm install

# Inicie a aplicação
npm start
```
A aplicação abrirá automaticamente no seu navegador no endereço http://localhost:3000.

### 📐 Decisões de Projeto e Arquitetura

## 🔙 Backend (.NET)
API RESTful: A API foi projetada com endpoints claros (/api/game/start, /api/game/guess) utilizando verbos HTTP apropriados (POST) e status codes semânticos (200 OK, 400 Bad Request), atendendo aos critérios bônus.

Separação de Responsabilidades (SoC):

Controllers: Responsáveis unicamente por gerenciar o ciclo da requisição HTTP.

Services: Contêm toda a lógica de negócio principal do jogo, mantendo os controllers limpos.

DTOs: Garantem contratos de dados seguros e bem definidos entre o frontend e o backend.

Injeção de Dependência (DI): O GameService foi registrado como Singleton, garantindo que a mesma instância (e o mesmo número secreto) seja mantida durante toda a partida de um usuário.

## 🔜 Frontend (React)
Componentização: A interface foi dividida em componentes (StartScreen, GameScreen) para facilitar a manutenção, o reuso e a legibilidade do código.

Gerenciamento de Estado: Foi utilizado o hook useState para estados locais e useEffect para a lógica da animação, sendo uma abordagem eficiente para a complexidade da aplicação.

HTML Semântico: A estrutura JSX foi construída utilizando tags semânticas (main, section, form, label) para garantir acessibilidade e boas práticas.

📂 Estrutura do Projeto
A estrutura de pastas foi organizada para separar claramente as responsabilidades do backend e do frontend.
```bash
dti-desafio-guessing-game/
├── backend/
│   └── Dti.GuessTheNumber.Api/
│       ├── Controllers/          # Controladores da API (entrada de requisições)
│       │   └── GameController.cs
│       ├── Services/               # Lógica de negócio do jogo
│       │   ├── IGameService.cs
│       │   └── GameService.cs
│       ├── Dtos/                   # Contratos de dados (Data Transfer Objects)
│       │   ├── GuessRequestDto.cs
│       │   └── GuessResponseDto.cs
│       ├── Properties/
│       ├── Dti.GuessTheNumber.Api.csproj # Arquivo do projeto .NET
│       └── Program.cs              # Configuração e inicialização da API
├── frontend/
│   └── guessing-game-ui/
│       ├── public/                 # Arquivos estáticos (HTML, ícones)
│       └── src/                    # Código-fonte do React
│           ├── components/         # Componentes reutilizáveis
│           │   ├── GameScreen/
│           │   └── StartScreen/
│           ├── App.js              # Componente raiz que gerencia as telas
│           └── index.js            # Ponto de entrada da aplicação React
│       ├── package.json            # Dependências e scripts do frontend
│       └── .gitignore
└── README.md                       # Esta documentação
```
### 🤔 Premissas Assumidas
Jogo Single-Player: A aplicação foi pensada para um único jogador por vez. O estado do jogo é mantido em memória no backend.

Sem Persistência de Dados: O estado do jogo é volátil. Reiniciar o backend reinicia o jogo, o que é adequado para o escopo do desafio.

Ambiente Local: As configurações de CORS e URLs são voltadas para um ambiente de desenvolvimento (localhost).

### 🤖 Uso de Inteligência Artificial
Para a construção deste projeto, utilizei uma ferramenta de IA generativa (Google Gemini) como assistente de programação. O uso se concentrou nas seguintes áreas:

Brainstorming e Estruturação: Ajuda na definição da arquitetura inicial do projeto, como a separação em camadas no backend e a componentização no frontend.

Depuração e Resolução de Problemas: Assistência na identificação e correção de erros comuns, como problemas de CORS, configuração de dependências (package.json) e caminhos de importação.

Explicação de Conceitos: Esclarecimento de dúvidas sobre as melhores práticas, como o uso de serviços Singleton em .NET e o gerenciamento de estado em React.

Documentação: Geração deste arquivo README.md com base nas funcionalidades implementadas e decisões tomadas.
