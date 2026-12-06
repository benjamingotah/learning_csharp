Random random = new Random();
int guessedNUmber = random.Next(100);


while (true)
{
    //Take input from the user
    // Compare user inputs to the guessed numbers
    Console.WriteLine("Guess a number from 0 to 100.");
    string userInput = Console.ReadLine();
    int userguess = int.Parse(userInput);

    if (userguess < guessedNUmber)
    {
        Console.WriteLine("Your number is lesser. Try again!");
    }
    else if (userguess > guessedNUmber)
    {
        Console.WriteLine("Your number is greater. Try again!");
    }
    else
    {
        Console.WriteLine("Yay! You guessed right!");
        break;
    }



}

//static int Calculate(int num1, int num2)  {
//    int results = num1 + num2; 
//    return results;
//}

//int sol = Calculate(89,77);
//Console.WriteLine(sol);