# 🎯 Desafio dti digital - Jogo Adivinhe o Número

## 📝 Descrição

Este projeto é a solução para o desafio prático do processo seletivo da **dti digital**. Trata-se de uma aplicação web Full Stack onde o usuário deve adivinhar um número secreto entre 1 e 100, gerado aleatoriamente pelo sistema. A aplicação foi construída com **.NET 8** para o backend e **React** para o frontend.

---

## ✨ Funcionalidades

- **Tela de Início:** Uma apresentação simples e clara do jogo.
- **Geração de Número Aleatório:** O número secreto é gerado e mantido no backend.
- **Sistema de Palpites:** O usuário pode submeter seus palpites.
- **Feedback Instantâneo:** O sistema informa se o palpite foi muito alto, muito baixo ou correto.
- **Animação de Feedback:** Uma animação de "roleta" é exibida enquanto o palpite é processado.
- **Nova Rodada:** Ao acertar o número, o usuário é parabenizado e pode iniciar uma nova partida imediatamente.

---

## 🚀 Tecnologias Utilizadas

### 🔙 Backend

- .NET 8 (API Mínima)
- C#

### 🔜 Frontend

- React 19
- Axios (para comunicação com a API)
- CSS puro

### 🛠️ Ferramentas

- Visual Studio Code
- Git & GitHub

---

## ⚙️ Instruções para Executar o Sistema

### ✅ Pré-requisitos

Certifique-se de que você tenha os seguintes softwares instalados:

- [.NET SDK 8.0](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0) ou superior
- [Node.js v18.x](https://nodejs.org/en/) ou superior (inclui o npm)

### 🧪 Passo a Passo

#### 1. Clone o repositório:

git clone <URL_DO_SEU_REPOSITORIO_PRIVADO>
cd <NOME_DA_PASTA_DO_PROJETO>
2. Execute o Backend (.NET):
Abra um terminal e navegue até a pasta da API:

bash
Copiar código
cd backend/Dti.GuessTheNumber.Api
dotnet run
O servidor backend iniciará e estará escutando em:
👉 http://localhost:5080 (verifique a porta exata no terminal)

3. Execute o Frontend (React):
Abra um novo terminal e navegue até a pasta do frontend:

bash
Copiar código
cd frontend/guessing-game-ui
npm install
npm start
A aplicação será aberta automaticamente no seu navegador em:
👉 http://localhost:3000

🤔 Premissas Assumidas
Jogo Single-Player: A arquitetura foi pensada para um único jogador por vez. O número secreto é armazenado em memória no backend através de um serviço Singleton, o que é suficiente para o escopo do desafio.

Sem Persistência de Dados: O estado do jogo é volátil e reiniciado caso o backend seja reiniciado. Um banco de dados não foi utilizado, conforme sugerido no desafio.

Ambiente Local: As configurações de CORS e URLs estão definidas para rodar localmente (localhost).

📐 Decisões de Projeto
🔧 Arquitetura Backend
API RESTful: Endpoints organizados de forma semântica (/api/game/start, /api/game/guess) utilizando verbos HTTP apropriados (POST) e códigos de status (200, 400, etc.).

Separação de Responsabilidades (SoC):

Controllers: Responsáveis por gerenciar as requisições HTTP.

Services: Contêm a lógica de negócio do jogo.

DTOs (Data Transfer Objects): Garantem contratos claros e seguros entre frontend e backend.

Injeção de Dependência (DI): GameService foi registrado como Singleton no container de DI do .NET, mantendo o mesmo número secreto durante a partida.

🖥️ Arquitetura Frontend
Componentização: Interface dividida em componentes reutilizáveis como StartScreen e GameScreen.

Gerenciamento de Estado: Utilização de useState e useEffect para estados locais, suficiente para a complexidade da aplicação.

Comunicação com API: Utilização do Axios para requisições HTTP, com baseURL centralizada.

🎨 Experiência do Usuário (UX)
Tela de início para contextualizar o jogador.

Animação de "roleta" durante o tempo de resposta da API para tornar a espera mais agradável e dinâmica.

🤖 Uso de Inteligência Artificial
Durante o desenvolvimento deste projeto, utilizei uma ferramenta de IA generativa (Google Gemini) como assistente de programação. A IA foi utilizada nas seguintes áreas:

Brainstorming e Estruturação: Apoio na definição da arquitetura inicial (camadas, componentes).

Geração de Boilerplate: Auxílio na criação de código base (controllers, componentes).

Depuração e Resolução de Problemas: Suporte na correção de erros como CORS, configuração de dependências e caminhos.

Explicação de Conceitos: Esclarecimentos sobre práticas como Singleton no .NET e gerenciamento de estado no React.

Documentação: Geração deste arquivo README.md com base nas funcionalidades implementadas e decisões técnicas tomadas.

📌 Considerações Finais
Este projeto busca demonstrar boas práticas de desenvolvimento Full Stack, com foco em clareza, organização e uma experiência de usuário fluida. Embora simples, ele foi estruturado com conceitos escaláveis e reutilizáveis.
