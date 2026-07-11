using Microsoft.AspNetCore.Mvc;
using SCT_SD_TASK2.Helpers;
using SCT_SD_TASK2.Models;

namespace SCT_SD_TASK2.Controllers
{
    public class HomeController : Controller
    {
        private static int secretNumber;
        private static int clueLevel;
        private static int attempts;

        public IActionResult Index()
        {
            GuessGame game = new GuessGame();
            return View(game);
        }

        [HttpPost]
        public IActionResult Index(GuessGame game)
        {
            // START GAME
            if (secretNumber == 0)
            {
                secretNumber = new Random().Next(1, 101);

                attempts = 0;
                clueLevel = 0;

                game.GameStarted = true;

                switch (game.Difficulty)
                {
                    case "Easy":
                        clueLevel = 2;
                        break;

                    case "Medium":
                        clueLevel = 1;
                        break;

                    case "Hard":
                        clueLevel = 0;
                        break;
                }

                for (int i = 1; i <= clueLevel; i++)
                {
                    game.Clues.Add(HintHelper.GetClue(secretNumber, i));
                }

                game.ResultMessage = "🎮 Game Started! Enter your first guess.";

                return View(game);
            }

            // GUESS
            attempts++;
            game.Attempts = attempts;
            game.GameStarted = true;

            if (game.UserGuess == secretNumber)
            {
                game.ResultMessage = "🎉 Congratulations! You guessed it!";
                game.FunnyMessage = "🏆 You outsmarted me!";
                game.SecretNumber = secretNumber;
                game.GameWon = true;

                secretNumber = 0;
                clueLevel = 0;
                attempts = 0;

                return View(game);
            }

            game.FunnyMessage = HintHelper.GetFunnyMessage();

            if (clueLevel < 6)
            {
                clueLevel++;

                for (int i = 1; i <= clueLevel; i++)
                {
                    game.Clues.Add(HintHelper.GetClue(secretNumber, i));
                }
            }

            return View(game);
        }
    }
}
