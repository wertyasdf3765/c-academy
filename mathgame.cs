List<string> gameHistory = new List<string>();
Console.WriteLine("What math operation do you want to practice? Input the corresponding number.");
bool key = true;
do
{
    Console.WriteLine("1. Addition\n2. Subtraction\n3. Multiplication\n4. Division\n5. View previous games\n6. Exit menu");
    string? gameType = Console.ReadLine();

    switch (int.Parse(gameType!))
    {
        case 1:
            Console.WriteLine("Let's do addition!");
            playAddition();
            Console.WriteLine("Thanks for playing!");
            break;
        case 2:
            Console.WriteLine("Let's do subtraction!");
            playSubtraction();
            Console.WriteLine("Thanks for playing");
            break;
        case 3:
            Console.WriteLine("Let's do multiplication!");
            playMultiplication();
            Console.WriteLine("Thanks for playing!");
            break;
        case 4:
            Console.WriteLine("Let's do division!");
            playDivision();
            Console.WriteLine("Thanks for playing!");
            break;
        case 5:
            for (int i = 0; i < gameHistory.Count; i++)
            {
                Console.WriteLine($"Game number {i + 1}: {gameHistory[i]}");
            }
            break;
        case 6:
            key = false;
            break;
        default:
            Console.WriteLine("Please enter a valid input.");
            break;
    }
} while (key == true);

void playAddition()
{
    Random random = new Random();
    Console.WriteLine("You have 5 questions to answer?");
    int correctAnswers = 0;
    int questionNumber = 0;

    for (int i = 0; i < 5; i++)
    {

        int firstNumber = random.Next(1000);
        int secondNumber = random.Next(1000);
        int sum = firstNumber + secondNumber;
        int userAnswer = 0;
        questionNumber = i + 1;

        Console.WriteLine($"Question #{questionNumber}\n");
        Console.WriteLine($"What is the sum of {firstNumber} and {secondNumber}?");

        key = false;
        do
        {
            try
            {
                userAnswer = int.Parse(Console.ReadLine()!);
                key = true;
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Please enter a valid input.");
            }
            catch (System.FormatException)
            {
                Console.WriteLine("Please enter a number.");
            }
        } while (key == false);

        if (userAnswer == sum)
        {
            Console.WriteLine("Yes! That's correct");
            correctAnswers++;
        }

        else
        {
            Console.WriteLine($"That was incorrect. The correct answer was {sum}");
        }

        if (i == 4)
            Console.WriteLine($"\nFinal score: {correctAnswers}/{questionNumber}");


    }

    string gameRecord = $"Addition game: {correctAnswers}/{questionNumber}";
    gameHistory.Add(gameRecord);
}

void playSubtraction()
{
    Random random = new Random();
    Console.WriteLine("You have 5 questions to answer?");
    int correctAnswers = 0;
    int questionNumber = 0;

    for (int i = 0; i < 5; i++)
    {

        int firstNumber = random.Next(1000);
        int secondNumber = random.Next(1000);
        int difference = firstNumber - secondNumber;
        int userAnswer = 0;
        questionNumber = i + 1;

        Console.WriteLine($"Question #{questionNumber}\n");
        Console.WriteLine($"What is the difference of {firstNumber} minus {secondNumber}?");

        key = false;
        do
        {
            try
            {
                userAnswer = int.Parse(Console.ReadLine()!);
                key = true;
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Please enter a valid input.");
            }
            catch (System.FormatException)
            {
                Console.WriteLine("Please enter a number.");
            }
        } while (key == false);

        if (userAnswer == difference)
        {
            Console.WriteLine("Yes! That's correct");
            correctAnswers = correctAnswers + 1;
        }

        else
        {
            Console.WriteLine($"That was incorrect. The correct answer was {difference}");
        }

    }

    Console.WriteLine($"\nFinal score: {correctAnswers}/{questionNumber}");
    string gameRecord = $"Subtraction game: {correctAnswers}/{questionNumber}";
    gameHistory.Add(gameRecord);
}

void playDivision()
{
    Random random = new Random();
    Console.WriteLine("You have 5 questions to answer?");
    int correctAnswers = 0;
    int questionNumber = 0;
    int quotient = 0;

    for (int i = 0; i < 5; i++)
    {

        int firstNumber;
        int secondNumber;
        int userAnswer = 0;
        questionNumber = i + 1;

        do
        {
            firstNumber = random.Next(1, 100);
            secondNumber = random.Next(1, 100);
            quotient = firstNumber / secondNumber;
        } while (firstNumber % secondNumber != 0);

        Console.WriteLine($"Question #{questionNumber}\n");
        Console.WriteLine($"What is {firstNumber} / {secondNumber}?");

        key = false;
        do
        {
            try
            {
                userAnswer = int.Parse(Console.ReadLine()!);
                key = true;
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Please enter a valid input.");
            }
            catch (System.FormatException)
            {
                Console.WriteLine("Please enter a number.");
            }
        } while (key == false);

        if (userAnswer == quotient)
        {
            Console.WriteLine("Yes! That's correct");
            correctAnswers++;
        }

        else
        {
            Console.WriteLine($"That was incorrect. The correct answer was {quotient}");
        }

    }

    Console.WriteLine($"\nFinal score: {correctAnswers}/{questionNumber}");
    string gameRecord = $"Division game: {correctAnswers}/{questionNumber}";
    gameHistory.Add(gameRecord);
}

void playMultiplication()
{
    Random random = new Random();
    Console.WriteLine("You have 5 questions to answer?");
    int correctAnswers = 0;
    int questionNumber = 0;

    for (int i = 0; i < 5; i++)
    {

        int firstNumber = random.Next(25);
        int secondNumber = random.Next(25);
        int product = firstNumber * secondNumber;
        int userAnswer = 0;
        questionNumber = i + 1;

        Console.WriteLine($"Question #{questionNumber}\n");
        Console.WriteLine($"What is the product of {firstNumber} x {secondNumber}?");

        key = false;
        do
        {
            try
            {
                userAnswer = int.Parse(Console.ReadLine()!);
                key = true;
            }
            catch (ArgumentNullException)
            {
                Console.WriteLine("Please enter a valid input.");
            }
            catch (System.FormatException)
            {
                Console.WriteLine("Please enter a number.");
            }
        } while (key == false);

        if (userAnswer == product)
        {
            Console.WriteLine("Yes! That's correct");
            correctAnswers = correctAnswers + 1;
        }

        else
        {
            Console.WriteLine($"That was incorrect. The correct answer was {product}");
        }

    }

    Console.WriteLine($"\nFinal score: {correctAnswers}/{questionNumber}");
    string gameRecord = $"Multiplication game: {correctAnswers}/{questionNumber}";
    gameHistory.Add(gameRecord);
}
