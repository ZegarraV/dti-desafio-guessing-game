using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/game")] // Define a rota base para este controller: localhost:xxxx/api/game
public class GameController : ControllerBase
{
    private readonly IGameService _gameService;

    // A Injeção de Dependência fornece a instância Singleton do GameService aqui.
    public GameController(IGameService gameService)
    {
        _gameService = gameService;
    }

    // Endpoint para iniciar um novo jogo
    // Rota: POST /api/game/start
    [HttpPost("start")]
    public IActionResult StartNewGame()
    {
        _gameService.StartNewGame();
        return Ok("Novo jogo iniciado com sucesso."); // Retorna um status 200 OK
    }

    // Endpoint para enviar um palpite
    // Rota: POST /api/game/guess
    [HttpPost("guess")]
    public IActionResult Guess([FromBody] GuessRequestDto request)
    {
        // O ModelState.IsValid verifica as validações do DTO (ex: [Range(1,100)])
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState); // Retorna um status 400 Bad Request se a validação falhar
        }

        var response = _gameService.CheckGuess(request.Number);
        return Ok(response); // Retorna o DTO de resposta com o resultado do palpite
    }
}