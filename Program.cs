int maxGuesses;

while (true)
{
    Console.WriteLine(@"
    Choose an difficulty:
    1. Easy (8 guesses)
    2. Medium (6 guesses)
    3. Hard (4 guesses)
    4. Cheater Mode");

    string difficulty = Console.ReadLine();
    
    if (difficulty == "1")
    {
        maxGuesses = 8;
        break;
    }
    else if (difficulty == "2")
    {
        maxGuesses = 6;
        break;
    }
    else if (difficulty == "3")
    {
        maxGuesses = 4;
        break;
    }
    else if (difficulty == "4")
    {
        maxGuesses = int.MaxValue;
        break;
    }
}

Random random = new Random();
int secretNumber = random.Next(1, 101);

int guessCount = 0;

while (guessCount < maxGuesses)
{
    Console.WriteLine($"Guesses remaining: ({maxGuesses - guessCount})");
    string userInput = Console.ReadLine();
    int userGuess = int.Parse(userInput);
   
    if (userGuess == secretNumber)
    {
        Console.WriteLine("You guessed correctly!");
        break;
    }
    else if (userGuess < secretNumber)
    {
        Console.WriteLine("You guessed too low!");
    }
    else
    {
        Console.WriteLine("You guessed too high!");
    }
    guessCount++;
}


