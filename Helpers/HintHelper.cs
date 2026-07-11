namespace SCT_SD_TASK2.Helpers
{
    public static class HintHelper
    {
        // Returns a clue based on clue number
        public static string GetClue(int number, int clueLevel)
        {
            switch (clueLevel)
            {
                case 1:
                    return number < 10
                        ? "🔢 I am a 1-digit number."
                        : "🔢 I am a 2-digit number.";

                case 2:
                    return number % 2 == 0
                        ? "⚖️ I am an EVEN number."
                        : "😎 I am an ODD number.";

                case 3:
                    int lower = (number / 10) * 10;
                    int upper = lower + 9;
                    return $"📍 I am between {lower} and {upper}.";

                case 4:
                    return $"➕ The sum of my digits is {DigitSum(number)}.";

                case 5:
                    return IsPrime(number)
                        ? "👑 I am a PRIME number."
                        : "🤝 I am a COMPOSITE number.";

                case 6:
                    return GetDivisibilityHint(number);

                default:
                    return "🤔 That's all the clues I have!";
            }
        }

        // Funny messages after wrong guesses
        public static string GetFunnyMessage()
        {
            string[] messages =
            {
                "😂 Nice try! My number is still hiding.",
                "🤭 Oops! That's not me.",
                "🙈 My number says 'Try again!'",
                "😎 Keep going, you're getting warmer!",
                "🎲 Luck isn't on your side... yet.",
                "🤖 Beep... Wrong answer detected!",
                "😂 My calculator is laughing."
            };

            Random random = new Random();
            return messages[random.Next(messages.Length)];
        }

        private static int DigitSum(int number)
        {
            int sum = 0;

            while (number > 0)
            {
                sum += number % 10;
                number /= 10;
            }

            return sum;
        }

        private static bool IsPrime(int number)
        {
            if (number <= 1)
                return false;

            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        private static string GetDivisibilityHint(int number)
        {
            if (number % 7 == 0)
                return "✖️ I am divisible by 7.";

            if (number % 5 == 0)
                return "✖️ I am divisible by 5.";

            if (number % 3 == 0)
                return "✖️ I am divisible by 3.";

            if (number % 2 == 0)
                return "✖️ I am divisible by 2.";

            return "🤫 I am not divisible by 2, 3, 5 or 7.";
        }
    }
}