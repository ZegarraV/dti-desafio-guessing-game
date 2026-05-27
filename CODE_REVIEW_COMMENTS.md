# Code Review - Guessing Game

Aqui estão os mais de 20 comentários detalhados, focando em padrões de projeto, arquitetura, clean code e code smells. Copie o texto de cada comentário e cole na respectiva linha do arquivo no Pull Request.

---

### Backend (C# .NET)

#### 1. Arquivo: `backend/Dti.GuessTheNumber.Api/Program.cs`
**Linha:** 15 (`builder.Services.AddSingleton<IGameService, GameService>();`)

🔍 **Sugestão de melhoria:** A injeção de dependência do `GameService` está configurada como `Singleton`. Isso significa que o estado do jogo (o número secreto) é compartilhado globalmente na aplicação. Se dois usuários acessarem a API ao mesmo tempo, eles jogarão a mesma partida e haverá conflitos.
**Benefícios da mudança:** Permitir que múltiplos usuários joguem partidas simultâneas de forma independente, garantindo escalabilidade.
📌 **Sugestão de implementação:** Modifique para `AddScoped` ou `AddTransient` e passe a armazenar o estado da partida (o número secreto de cada usuário) em um banco de dados em memória (MemoryCache) ou distribuído (Redis), vinculado a um `SessionId` ou `UserId`.

#### 2. Arquivo: `backend/Dti.GuessTheNumber.Api/Program.cs`
**Linha:** 24 (`policy.WithOrigins("http://localhost:3000")`)

🔍 **Sugestão de melhoria:** A URL do frontend (origin) está fixada no código fonte. Esse é um code smell conhecido como "Hardcoded Configurations".
**Benefícios da mudança:** Facilita a implantação (deploy) da API em diferentes ambientes (Desenvolvimento, Homologação, Produção) sem precisar alterar o código fonte e recompilar a aplicação.
📌 **Sugestão de implementação:** Mova essa URL para o arquivo `appsettings.json` e leia o valor através do `builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()`.

#### 3. Arquivo: `backend/Dti.GuessTheNumber.Api/Controllers/GameController.cs`
**Linha:** 30 (`if (!ModelState.IsValid)`)

🔍 **Sugestão de melhoria:** A validação manual do `ModelState` é redundante em controllers que possuem o atributo `[ApiController]` (linha 3). O próprio framework já realiza essa validação e retorna um 400 Bad Request automaticamente se o DTO for inválido.
**Benefícios da mudança:** Limpeza de código, removendo "boilerplate code" desnecessário e mantendo os métodos do controller mais enxutos.
📌 **Sugestão de implementação:** Remova as linhas 30 a 33 do bloco `if (!ModelState.IsValid) { return BadRequest(ModelState); }`.

#### 4. Arquivo: `backend/Dti.GuessTheNumber.Api/Controllers/GameController.cs`
**Linha:** 21 (`return Ok("Novo jogo iniciado com sucesso.");`)

🔍 **Sugestão de melhoria:** O endpoint `/start` retorna uma string simples (plain text), enquanto o endpoint `/guess` retorna um objeto JSON estruturado (`GuessResponseDto`).
**Benefícios da mudança:** Padronização das respostas da API. APIs RESTful modernas devem manter um contrato consistente, preferencialmente sempre retornando JSON.
📌 **Sugestão de implementação:** Crie um `StartResponseDto` ou retorne um objeto anônimo como `return Ok(new { Message = "Novo jogo iniciado..." });` para que o Content-Type seja `application/json`.

#### 5. Arquivo: `backend/Dti.GuessTheNumber.Api/Services/GameService.cs`
**Linha:** 4 (`private readonly Random _random = new Random();`)

🔍 **Sugestão de melhoria:** A classe `Random` padrão do C# não é Thread-Safe. Como o serviço é Singleton (ponto mencionado anteriormente), múltiplas requisições simultâneas chamando o `_random.Next()` podem gerar exceções ou retornar o número zero.
**Benefícios da mudança:** Prevenir bugs de concorrência silenciosos e melhorar a confiabilidade na geração de números aleatórios.
📌 **Sugestão de implementação:** Substitua por `Random.Shared`, que é otimizado para cenários paralelos no .NET 6+, ou utilize `ThreadLocal<Random>`.

#### 6. Arquivo: `backend/Dti.GuessTheNumber.Api/Services/GameService.cs`
**Linha:** 8 (`public GameService() { StartNewGame(); }`)

🔍 **Sugestão de melhoria:** Chamar métodos de negócio ou lógicas complexas (que possuem side-effects) dentro de construtores é um code smell de design. O framework de injeção de dependência espera que construtores sejam leves e rápidos.
**Benefícios da mudança:** Facilita a criação de testes unitários com mocks e evita comportamentos inesperados ao instanciar o serviço.
📌 **Sugestão de implementação:** Remova a chamada do construtor. O jogo já é iniciado corretamente pelo endpoint `/start` no Controller.

#### 7. Arquivo: `backend/Dti.GuessTheNumber.Api/Services/GameService.cs`
**Linha:** 17 (`_secretNumber = _random.Next(1, 101);`)

🔍 **Sugestão de melhoria:** O uso de números diretamente no código (`1` e `101`) caracteriza um "Magic Number", tornando o código menos semântico e mais difícil de dar manutenção, caso a regra de negócio mude.
**Benefícios da mudança:** Melhora a clareza sobre o que esses limites representam e facilita a alteração do range em um único lugar no futuro.
📌 **Sugestão de implementação:** Extraia esses valores para constantes, como `private const int MinGuess = 1;` e `private const int MaxGuess = 101;`, ou passe-os via configurações (`IOptions`).

#### 8. Arquivo: `backend/Dti.GuessTheNumber.Api/Services/GameService.cs`
**Linha:** 18 (`Console.WriteLine($"Novo número gerado: {_secretNumber}");`)

🔍 **Sugestão de melhoria:** O uso de `Console.WriteLine` não é adequado para logs em aplicações web (APIs), pois não oferece níveis de log, formatação estruturada nem direcionamento dinâmico de saída (como salvar em arquivos ou em serviços como Application Insights/Datadog).
**Benefícios da mudança:** Monitoramento profissional e rastreabilidade da aplicação em produção.
📌 **Sugestão de implementação:** Injete um `ILogger<GameService>` no construtor do serviço e utilize `_logger.LogInformation(...)` no lugar do Console.

#### 9. Arquivo: `backend/Dti.GuessTheNumber.Api/Services/GameService.cs`
**Linha:** 25 e 29 (Strings "Seu palpite é muito baixo!")

🔍 **Sugestão de melhoria:** Mensagens em hardcode e dependência de strings dentro das regras de negócio. Caso o frontend precise ser traduzido ou a mensagem precise mudar, o backend precisará ser alterado.
**Benefícios da mudança:** Desacoplamento entre a lógica (backend) e a apresentação (frontend), seguindo os princípios de um bom design de API.
📌 **Sugestão de implementação:** Retorne um Enum com o status do resultado (ex: `GuessResult.TooLow`, `GuessResult.TooHigh`, `GuessResult.Correct`) e deixe a UI decidir como exibir o texto ou use arquivos `.resx` para internacionalização (i18n).

#### 10. Arquivo: `backend/Dti.GuessTheNumber.Api/Services/GameService.cs`
**Linha:** 36 (`StartNewGame();` dentro de `CheckGuess`)

🔍 **Sugestão de melhoria:** Violação parcial do princípio SRP (Single Responsibility Principle) do SOLID. O método de "checar" não deveria ter o efeito colateral (side-effect) indesejado de resetar o estado. 
**Benefícios da mudança:** Mais previsibilidade nas chamadas das funções e controle de fluxo devolvido ao Controller/Frontend.
📌 **Sugestão de implementação:** Remova o reset automático daqui. O frontend já sabe quando o jogo acabou (via `IsCorrect = true`) e deve invocar explicitamente a API de `/start` (o que aliás já existe e é feito pelo botão "Jogar Novamente").

#### 11. Arquivo: `backend/Dti.GuessTheNumber.Api/Services/GameService.cs`
**Linha:** 21 (`public GuessResponseDto CheckGuess(int guess)`)

🔍 **Sugestão de melhoria:** Vazamento de camada. Um Domain Service (`GameService`) está retornando um DTO de API (`GuessResponseDto`). Os DTOs devem pertencer exclusivamente à camada de apresentação (Controllers).
**Benefícios da mudança:** Aplicação da Arquitetura Limpa (Clean Architecture), protegendo a lógica de negócios das alterações nos contratos de API.
📌 **Sugestão de implementação:** O serviço deve retornar uma Entidade de Domínio ou Model, e o `GameController` fica encarregado de mapear esse modelo de domínio para o DTO de resposta final.

#### 12. Arquivo: `backend/Dti.GuessTheNumber.Api/Dtos/GuessRequestDto.cs`
**Linha:** 5 (`[Range(1, 100, ...)]`)

🔍 **Sugestão de melhoria:** Os valores `1` e `100` aqui duplicam a regra que está no `GameService`. O princípio DRY (Don't Repeat Yourself) foi violado, podendo gerar inconsistências (ex: se o jogo mudar de 1 a 1000, o validador limitará em 100).
**Benefícios da mudança:** Regras de negócio em uma única fonte da verdade (Single Source of Truth).
📌 **Sugestão de implementação:** Remova esse atributo daqui e aplique a validação com a regra de domínio (via FluentValidation) na Service, ou alimente essa anotação com constantes que vêm do mesmo local compartilhado com a Service.

---

### Frontend (React)

#### 13. Arquivo: `frontend/guessing-game-ui/src/App.js`
**Linha:** 8 (`const handleStartGame = () => { setIsGameStarted(true); };`)

🔍 **Sugestão de melhoria:** A função `handleStartGame` altera o estado na tela inicial apenas mudando a visão, mas **não notifica a API** que um jogo começou. Se a API fosse resetada ou o usuário fosse novo (sem o Singleton problemático da API), o Backend não iniciaria o número secreto para ele até que ele clicasse em "Jogar Novamente".
**Benefícios da mudança:** Garantia de que o fluxo do jogo está sincronizado entre estado cliente e servidor desde a primeira interação.
📌 **Sugestão de implementação:** Adicione a chamada `await api.post('/game/start')` dentro do `handleStartGame` na primeira vez que a aplicação for iniciada.

#### 14. Arquivo: `frontend/guessing-game-ui/src/components/GameScreen/GameScreen.js`
**Linha:** 7 (`baseURL: 'http://localhost:5080/api'`)

🔍 **Sugestão de melhoria:** Hardcoded "baseURL" na configuração da biblioteca de rede. Isso impede que o app seja buildado e publicado em nuvem para acessar um backend remoto real.
**Benefícios da mudança:** Dinamicidade e preparação para CI/CD e múltiplos ambientes (Dev/Prod).
📌 **Sugestão de implementação:** Utilize variáveis de ambiente para a base URL. Exemplo: `baseURL: process.env.REACT_APP_API_URL || 'http://localhost:5080/api'`.

#### 15. Arquivo: `frontend/guessing-game-ui/src/components/GameScreen/GameScreen.js`
**Linhas:** 11 a 17 (Vários `useState` seguidos)

🔍 **Sugestão de melhoria:** Agrupamento excessivo de múltiplos estados atômicos (`guess`, `message`, `isGameOver`, `isLoading`, `animatedNumber`) no componente, o que pode causar re-renders múltiplos e desnecessários na tela.
**Benefícios da mudança:** Redução da complexidade visual do código, organização de estados interdependentes e melhor performance de renderização.
📌 **Sugestão de implementação:** Utilize o Hook `useReducer` para gerenciar todo o estado do GameScreen ou consolide em um objeto de estado único: `const [gameState, setGameState] = useState({ guess: '', message: '', isGameOver: false, ... })`.

#### 16. Arquivo: `frontend/guessing-game-ui/src/components/GameScreen/GameScreen.js`
**Linha:** 39 (`setTimeout(async () => { ... }, 2000)`)

🔍 **Sugestão de melhoria:** Atraso artificial induzido na UX da aplicação. Retardar ativamente a requisição com um `setTimeout` em cascata significa que o usuário tem que esperar 2 segundos *antes mesmo* do servidor começar a pensar na resposta. Em redes lentas, isso será um pesadelo (2s + latência).
**Benefícios da mudança:** Sensação de performance e resposta imediata sem perder o brilho de uma animação UI.
📌 **Sugestão de implementação:** Dispare a requisição da API e o `setTimeout` ao mesmo tempo utilizando `Promise.all`. Assim, a animação acontece *enquanto* a requisição é trafegada na rede.

#### 17. Arquivo: `frontend/guessing-game-ui/src/components/GameScreen/GameScreen.js`
**Linha:** 44 (`catch (error) { ... console.error(error); }`)

🔍 **Sugestão de melhoria:** Falta de tratamento centralizado de erros da API e mensagens genéricas para o usuário que ocultam o problema real (ex: API offline, timeout, validação do DTO em falha).
**Benefícios da mudança:** Facilidade na depuração via console e melhor visibilidade para o usuário em cenários de falha.
📌 **Sugestão de implementação:** Se o backend retorna um 400 Bad Request, processe o corpo do erro (ex: `error.response?.data`) para exibir a mensagem específica de validação que veio de lá (ex: "O número deve estar entre 1 e 100").

#### 18. Arquivo: `frontend/guessing-game-ui/src/components/GameScreen/GameScreen.js`
**Linha:** 10 (Mistura de regras de API dentro do componente visual)

🔍 **Sugestão de melhoria:** O componente visual `GameScreen` está muito acoplado com lógicas de API, requisições Axios e regras de fluxo do "jogar" e "novo jogo". Isso vai contra o padrão de apresentação de componentes React modernos (Container vs Presentational ou uso de Hooks).
**Benefícios da mudança:** O componente React torna-se quase "burro" (focado em UI), facilitando os testes via Jest/React Testing Library sem precisar mockar requests complexos nativamente no arquivo.
📌 **Sugestão de implementação:** Extraia todas as lógicas, requisições e `useEffect` para um custom hook, como `const { guess, message, playGuess, startNewGame } = useGameController();`.

#### 19. Arquivo: `frontend/guessing-game-ui/src/components/GameScreen/GameScreen.js`
**Linha:** 41 (`parseInt(guess)`)

🔍 **Sugestão de melhoria:** O uso do `parseInt` diretamente na string do input do HTML sem especificar o `radix` (a base matemática) e sem validar se a string não resultou em `NaN` em edge cases (como o usuário digitar símbolos espúrios em inputs numéricos em alguns navegadores).
**Benefícios da mudança:** Prevenir o envio de requests quebrados (Body: `{ number: null }`) que estourarão no back-end e evitar comportamentos silenciosos no React.
📌 **Sugestão de implementação:** Valide ou utilize a sintaxe segura `parseInt(guess, 10)` e certifique-se de realizar uma validação preventiva verificando `if (isNaN(parsedGuess)) return;` antes do `api.post`.

#### 20. Arquivo: `frontend/guessing-game-ui/src/components/StartScreen/StartScreen.js`
**Linha:** 9 (`...número secreto entre 1 e 100.`)

🔍 **Sugestão de melhoria:** Assim como as regras estão fixas no Backend e no DTO, a mensagem na tela de boas vindas possui "1 e 100" escritos de forma fixa. Se o Backend passar a aceitar até 500, a UI continuará mentindo.
**Benefícios da mudança:** Evitar desinformação para o usuário caso o core da aplicação sofra atualizações dinâmicas.
📌 **Sugestão de implementação:** A API deveria ter um endpoint `GET /game/settings` que retorna o mínimo e máximo permitidos, e esse componente deveria carregar isso da API e injetar de forma dinâmica via Props.

#### 21. Arquivo: `frontend/guessing-game-ui/src/App.js`
**Linha:** 13 (Dentro do `return <div className="App">`)

🔍 **Sugestão de melhoria:** Ausência de um `ErrorBoundary`. Em React, caso um componente filho, como `GameScreen` lance uma exceção não-tratada, a árvore de componentes inteira é desmontada, quebrando a tela inteira em branco.
**Benefícios da mudança:** Maior estabilidade e resiliência na UI de front-end.
📌 **Sugestão de implementação:** Envolva o App ou os componentes dentro da tag principal com um componente customizado de classe (ErrorBoundary) que exiba uma interface elegante de "Oops, ocorreu um erro", em vez de uma tela em branco.
