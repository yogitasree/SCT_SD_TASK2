using System.ComponentModel.DataAnnotations;

namespace SCT_SD_TASK2.Models
{
    public class GuessGame
    {
        [Required(ErrorMessage = "Please enter a number!")]
        [Range(1, 100, ErrorMessage = "Guess must be between 1 and 100.")]
        public int UserGuess { get; set; }

        public string Difficulty { get; set; } = "Medium";

        public string ResultMessage { get; set; } = "";

        public string FunnyMessage { get; set; } = "";

        public List<string> Clues { get; set; } = new();

        public int Attempts { get; set; }

        public int SecretNumber { get; set; }
        public bool GameStarted { get; set; }
        public bool GameWon { get; set; }
    }
}