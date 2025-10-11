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
git clone <URL_DO_SEU_REPOSITORIO_PRIVADO>
cd <NOME_DA_PASTA_DO_PROJETO>
2. Configure e Rode o Backend (.NET)
Abra um terminal e navegue até a pasta da API:

Bash

cd backend/Dti.GuessTheNumber.Api
dotnet run
O servidor será iniciado e estará escutando em http://localhost:5080. Mantenha este terminal em execução.

3. Configure e Rode o Frontend (React)
Abra um novo terminal e navegue até a pasta da interface do usuário:

Bash

cd frontend/guessing-game-ui

# Instale as dependências (apenas na primeira vez)
npm install

# Inicie a aplicação
npm start
A aplicação abrirá automaticamente no seu navegador no endereço http://localhost:3000.

📐 Decisões de Projeto e Arquitetura
🔙 Backend (.NET)
API RESTful: A API foi projetada com endpoints claros (/api/game/start, /api/game/guess) utilizando verbos HTTP apropriados (POST) e status codes semânticos (200 OK, 400 Bad Request).

Separação de Responsabilidades (SoC):

Controllers: Responsáveis unicamente por gerenciar o ciclo da requisição HTTP.

Services: Contêm toda a lógica de negócio principal do jogo.

DTOs: Garantem contratos de dados seguros e bem definidos entre o frontend e o backend.

Injeção de Dependência (DI): O GameService foi registrado como Singleton, garantindo que a mesma instância (e o mesmo número secreto) seja mantida durante toda a partida de um usuário.

🔜 Frontend (React)
Componentização: A interface foi dividida em componentes (StartScreen, GameScreen) para facilitar a manutenção, o reuso e a legibilidade do código.

Gerenciamento de Estado: Foi utilizado o hook useState para estados locais e useEffect para a lógica da animação, sendo uma abordagem eficiente para a complexidade da aplicação.

Comunicação com a API: Axios foi utilizado para as requisições HTTP, com uma instância base configurada (baseURL) para centralizar e simplificar as chamadas ao backend.

🤔 Premissas Assumidas
Jogo Single-Player: A aplicação foi pensada para um único jogador por vez. O estado do jogo é mantido em memória no backend.

Sem Persistência de Dados: O estado do jogo é volátil. Reiniciar o backend reinicia o jogo, o que é adequado para o escopo do desafio.

Ambiente Local: As configurações de CORS e URLs são voltadas para um ambiente de desenvolvimento (localhost).

🤖 Uso de Inteligência Artificial
Durante o desenvolvimento, utilizei o Google Gemini como ferramenta de IA auxiliar para as seguintes tarefas:

Planejamento: Ajuda na definição da arquitetura e na estruturação inicial do projeto.

Geração de Código (Boilerplate): Criação de código inicial e repetitivo para componentes e controllers.

Depuração: Auxílio na resolução de problemas de CORS, dependências (package.json), caminhos de importação e erros de compilação.

Apoio Conceitual: Explicações sobre melhores práticas em .NET e React.

Documentação: Refinamento e estruturação deste arquivo README.md.
