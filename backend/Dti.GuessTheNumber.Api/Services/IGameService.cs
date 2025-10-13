// Define o contrato para nosso serviço de jogo.
// Qualquer classe que implementar esta interface DEVE fornecer estes métodos.
public interface IGameService
{
    // Inicia um novo jogo, gerando um novo número secreto.
    void StartNewGame();

    // Recebe um palpite e retorna o resultado.
    GuessResponseDto CheckGuess(int guess);
}