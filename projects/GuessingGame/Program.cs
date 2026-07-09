Random random = new();
int secretNumber = random.Next(1, 101);
int attempts = 0;

Console.WriteLine("Number Guessing Game");
Console.WriteLine("I picked a number between 1 and 100.");

while (true)
{
    int guess = ReadGuess();
    attempts++;

    if (guess == secretNumber)
    {
        Console.WriteLine($"Correct! You found the number in {attempts} attempts.");
        break;
    }

    if (guess < secretNumber)
    {
        Console.WriteLine("Too low. Try again.");
    }
    else
    {
        Console.WriteLine("Too high. Try again.");
    }
}

static int ReadGuess()
{
    while (true)
    {
        Console.Write("Your guess: ");
        string? input = Console.ReadLine();

        bool isNumber = int.TryParse(input, out int guess);

        if (isNumber && guess >= 1 && guess <= 100)
        {
            return guess;
        }

        Console.WriteLine("Please enter a whole number from 1 to 100.");
    }
}

