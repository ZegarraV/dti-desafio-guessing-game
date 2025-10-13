// ------------------ INÍCIO DO ARQUIVO Program.cs ------------------

// 1. Configuração inicial do builder
var builder = WebApplication.CreateBuilder(args);

// 2. Adicionar serviços ao container de Injeção de Dependência (DI)

// Habilita o uso de Controllers na aplicação
builder.Services.AddControllers();

// Adiciona o GameService como Singleton.
// Isso garante que teremos UMA ÚNICA instância do jogo rodando,
// mantendo o número secreto entre as chamadas da API.
// Se fosse Scoped ou Transient, um novo número seria gerado a cada tentativa!
builder.Services.AddSingleton<IGameService, GameService>();

// Configuração do CORS (Cross-Origin Resource Sharing)
// Permite que o seu frontend em http://localhost:3000 acesse esta API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000") // URL do seu app React
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Serviços do Swagger para documentação da API (opcional, mas boa prática)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// 3. Construção da aplicação
var app = builder.Build();

// 4. Configuração do pipeline de requisições HTTP

// Habilita o Swagger em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Redireciona requisições HTTP para HTTPS
app.UseHttpsRedirection();

// Aplica a política de CORS que definimos acima
app.UseCors("AllowReactApp");

// Habilita autorização (boa prática manter, mesmo sem login neste projeto)
app.UseAuthorization();

// Mapeia as rotas definidas nos seus Controllers
app.MapControllers();

// 5. Execução da aplicação
app.Run();

// ------------------ FIM DO ARQUIVO Program.cs ------------------