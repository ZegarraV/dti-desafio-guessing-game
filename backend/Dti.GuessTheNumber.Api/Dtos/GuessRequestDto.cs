using System.ComponentModel.DataAnnotations;

public class GuessRequestDto
{
    [Range(1, 100, ErrorMessage = "O número deve estar entre 1 e 100.")]
    public int Number { get; set; }
}