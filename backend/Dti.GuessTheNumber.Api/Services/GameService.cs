public class GameService : IGameService
{
    private int _secretNumber;
    private readonly Random _random = new Random();

    // O construtor é chamado uma única vez, pois registramos o serviço como Singleton.
    // Isso garante que o jogo comece assim que a aplicação é iniciada.
    public GameService()
    {
        StartNewGame();
    }

    public void StartNewGame()
    {
        // Gera um número aleatório entre 1 e 100.
        // O valor máximo (101) é exclusivo.
        _secretNumber = _random.Next(1, 101);
        Console.WriteLine($"Novo número gerado: {_secretNumber}"); // Log para depuração
    }

    public GuessResponseDto CheckGuess(int guess)
    {
        if (guess < _secretNumber)
        {
            return new GuessResponseDto { Message = "Seu palpite é muito baixo!", IsCorrect = false };
        }
        else if (guess > _secretNumber)
        {
            return new GuessResponseDto { Message = "Seu palpite é muito alto!", IsCorrect = false };
        }
        else
        {
            // O usuário acertou! Prepara uma mensagem de sucesso
            // e já inicia um novo jogo para a próxima rodada.
            var response = new GuessResponseDto { Message = $"Parabéns! Você acertou o número {_secretNumber}!", IsCorrect = true };
            StartNewGame();
            return response;
        }
    }
}