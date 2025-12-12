// initialise the random word generator library
using CrypticWizard.RandomWordGenerator;
WordGenerator hangmanWordGenerator = new WordGenerator();
// define variable needed to play the game
bool playGame = true;
// define debug mode variables
bool DebugMode = false;
string DebugPassword = "debug123";
string DebugInput;
bool DebugRevealWord = false;
// define the empty password string for replacement with the characters we type later in debug mode
string password = "";

// Array which contains a series of hangman graphics for each stage of incorrect guesses
string[] hangmanGraphics = ["++----------++\n||          ||\n||          ||\n||          ||\n||          ||\n||          ||\n||          ||\n++----------++",
    "++----------++\n||          ||\n||          ||\n||          ||\n||          ||\n||          ||\n|| ======== ||\n++----------++",
    "++----------++\n||          ||\n||      |   ||\n||      |   ||\n||      |   ||\n||      |   ||\n|| ======== ||\n++----------++",
    "++----------++\n||  +---+   ||\n||      |   ||\n||      |   ||\n||      |   ||\n||      |   ||\n|| ======== ||\n++----------++",
    "++----------++\n||  +---+   ||\n||  |   |   ||\n||      |   ||\n||      |   ||\n||      |   ||\n|| ======== ||\n++----------++",
    "++----------++\n||  +---+   ||\n||  |   |   ||\n||  O   |   ||\n||      |   ||\n||      |   ||\n|| ======== ||\n++----------++",
    "++----------++\n||  +---+   ||\n||  |   |   ||\n||  O   |   ||\n||  |   |   ||\n||      |   ||\n|| ======== ||\n++----------++",
    "++----------++\n||  +---+   ||\n||  |   |   ||\n||  O   |   ||\n|| /|   |   ||\n||      |   ||\n|| ======== ||\n++----------++",
    "++----------++\n||  +---+   ||\n||  |   |   ||\n||  O   |   ||\n|| /|\\  |   ||\n||      |   ||\n|| ======== ||\n++----------++",
    "++----------++\n||  +---+   ||\n||  |   |   ||\n||  O   |   ||\n|| /|\\  |   ||\n|| /    |   ||\n|| ======== ||\n++----------++",
    "++----------++\n||  +---+   ||\n||  |   |   ||\n||  O   |   ||\n|| /|\\  |   ||\n|| / \\  |   ||\n|| ======== ||\n++----------++"];


Console.ForegroundColor = ConsoleColor.DarkRed;
Console.Clear();
Console.WriteLine("Would you like to enable debug mode? This allows you to reveal the word to be guessed.. (y/n): ");
string DebugChoice = Console.ReadLine().ToLower();
Thread.Sleep(500);
if (DebugChoice == "y" && DebugChoice != "n")
{
    Console.Clear();
    do
    {
        Console.WriteLine("Enter the password to enable debug mode below. To quit, type QUIT: (case sensitive) ");
        
        ConsoleKeyInfo keyInfo;
        // keyboard input loop to hide password input
        do
        {
            keyInfo = Console.ReadKey(true);
            // skip if Backspace or Enter is pressed
            if (keyInfo.Key != ConsoleKey.Backspace && keyInfo.Key != ConsoleKey.Enter)
            {
                password += keyInfo.KeyChar;
                Console.Write("*");
            }
            else
            {   // check if Backspace is pressed
                if (keyInfo.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    // remove last character if Backspace is pressed
                    password = password.Substring(0, (password.Length - 1));
                    Console.Write("\b \b");
                }
            }
        } while (keyInfo.Key != ConsoleKey.Enter);
        //check if entered password matches correct password
        if (password == DebugPassword)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Password Correct");
            Thread.Sleep(1000);
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            DebugMode = true;
            Console.Write("Debug mode enabled.");
            //add dots to show when the program is moving to the next screen
            for (int n = 1; n <= 2; n++)
            {
                Console.Write(".");
                Thread.Sleep(1000);
            }

            Console.Clear();
        }
        //if the password is incorrect then restart program
        else if (password != DebugPassword && password != "QUIT")
        {
            Console.Clear();
            Console.Write("Incorrect password. Try again.");
            Thread.Sleep(700);
            Console.Clear();
            
        }

        
    } while (password != DebugPassword && password != "QUIT"); //loop if entered password is wrong and not quit

    // if debugmode activated then ask to select debug feature
    if (DebugMode)
    {
        debugmenu:
            bool selectAnotherDebug = false;
            Console.Clear();
            Console.WriteLine("Select which debug feature you would like to enable:");
            Console.WriteLine("1. Reveal the word to be guessed before each game.");
            //take user int input for their chosen feature
            int DebugFeatureSelection = Int32.Parse(Console.ReadLine());
            switch (DebugFeatureSelection)
            {
                case 1:
                {
                    // if one reveal the word
                    Console.Clear();
                    DebugRevealWord = true;
                    Console.Write("Okay, the word will be revealed before each game.");
                    // show dots to signify loading
                    for (int n = 1; n <= 2; n++)
                    {
                        Console.Write(".");
                        Thread.Sleep(1000);
                    }
                    break;
                }
                // if anything else invalid selection
                default:
                {
                    Console.WriteLine("Invalid selection.");
                    break;
                }
            }
        Console.Clear();
        //ask if they want to repeat
        Console.WriteLine("Would you like to choose another debug feature? (y/n): ");
        string anotherDebugChoice = Console.ReadLine().ToLower();
        // if user wants to repeat go back to the debug choice section
        if (anotherDebugChoice == "y" && anotherDebugChoice != "n")
        {
            goto debugmenu;
        }
            
    }
}
else
{
    //if they don't choose to activate debug continue with the game
    DebugMode = false;
    Console.Write("Debug mode disabled. Enjoy the game.");
    for (int n = 1; n <= 3; n++)
    {
        Console.Write(".");
        Thread.Sleep(1000);
    }
}
Console.Clear();
// while playgame is True
while (playGame)
{
    //initialise necessary variables
    int wrongGuesses = 0;
    bool isWordGuessed = false;
    //generate word
    string word = hangmanWordGenerator.GetWord();
    //create arrays
    char[] WordLetters = word.ToCharArray();
    char[] GuessedLetters = new char[WordLetters.Length];
    string[] UserwrongGuesses = new string[11];
    //pad guessed letters with underscores at the length of the word
    for (int i = 0; i < GuessedLetters.Length; i++)
    {
        GuessedLetters[i] = '＿';
    }
    // if debug revealing word print the generated word
    if (DebugRevealWord)
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine($"The word is: {word}");
    }
    // start graphics
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine("++--------------------------------------------------------------------------------------------------------------++");
    Console.WriteLine("||  Welcome to Hangman! Try to guess the word one letter at a time. You have 10 wrong guesses before you lose.  ||");
    Console.WriteLine("++--------------------------------------------------------------------------------------------------------------++");
    // add empty line for better visibility
    Console.WriteLine();
    //while they have guessed less than the max guesses and the word is not guessed
    while (wrongGuesses < 10 && !isWordGuessed)
    {
        Console.ForegroundColor = ConsoleColor.White;
        bool isGuessCorrect = false;
        Console.WriteLine();
        // print the hangman at the current wrong guess stage
        Console.WriteLine("The hangman looks like this:");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(hangmanGraphics[wrongGuesses]);
        // print game info
        Console.WriteLine();
        Console.WriteLine($"++------------------------------------------------------------++");
        Console.WriteLine($"||  This word has {WordLetters.Length} letters. You have {10 - wrongGuesses} wrong guesses left.  ||");
        Console.WriteLine($"++------------------------------------------------------------++");
        Console.WriteLine();
        // print wrong guesses so far
        Console.WriteLine("These are the letters you have guessed wrongly so far:");
        Console.WriteLine();
        for (int i = 0; i < UserwrongGuesses.Length; i++)
        {
            Console.Write(UserwrongGuesses[i]);
        }
        Console.WriteLine();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.White;
        // print the current word with guessed letters filled in + underscores for unguessed letters
        Console.WriteLine("Right now, your word looks like this: ");
        Console.WriteLine();
        for (int i = 0; i < GuessedLetters.Length; i++)
        {
            Console.Write(GuessedLetters[i]);
        }
        // extra lines for padding
        Console.WriteLine();
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write("Enter a letter to guess: ");
        // convert guess to char and lowercase
        char playerGuess = Char.ToLower(Console.ReadLine()[0]);
        // for each letter in the word check if it matches the player guess
        for (int i = 0; i < WordLetters.Length; i++)
        {
            // if it matches update guessed letters array and set isGuessCorrect to true
            if (playerGuess == WordLetters[i])
            {
                GuessedLetters[i] = playerGuess;
                isGuessCorrect = true;
            }
        }
        // if the guess was incorrect
        if (!isGuessCorrect)
        {
            // increment wrong guesses and add to wrong guesses array, let them know what was wrong
            wrongGuesses++;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            UserwrongGuesses[wrongGuesses] = (playerGuess + ",");
            Console.WriteLine("Your last guess of '" + playerGuess + "' was incorrect!");
            
            
        }
        // if the guess was correct
        else
        {
            // let them know what was right
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Your last guess of '" + playerGuess + "' was correct!");
            
        }
        // check if the word has been completely guessed
        if (new string(GuessedLetters) == word)
        {
            // set isWordGuessed to true to exit the main loop
            isWordGuessed = true;
        }   
    }
    // after exiting the main loop check if they won or lost and print appropriate message
    
    if (isWordGuessed)
    {
        Console.WriteLine();
        Console.WriteLine($"Well done you won! The word was: " + word);
    }
    // if main loop exited and word not guessed then they lost  
    else if (!isWordGuessed)
    {
        Console.WriteLine();
        Console.WriteLine(hangmanGraphics[wrongGuesses]);
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("That's 10 guesses, and he's dead! You lost! The word was: " + word);
    }
    // ask if they want to play again
    Console.Write("Do you want to play again? (y/n): ");
    // take input and switch based on it
    switch (Console.ReadLine().ToLower())
    {
        // if yes restart game loop
        case "y":
        {
            Console.WriteLine();
            Console.WriteLine("Okay, the game is restarting now...");
            Thread.Sleep(5000);
            playGame = true;
            Console.Clear();
            break;
        }
        // if no quit game loop
        case "n":
        {
            Console.WriteLine();
            Console.WriteLine("Thanks for playing! Quitting...");
            Thread.Sleep(5000);
            playGame = false;
            break;
        }
        // if anything else invalid input and quit
        default:
        {
            Console.WriteLine();
            Console.WriteLine("Invalid input. Quitting...");
            Thread.Sleep(5000);
            playGame = false;
            break;
        }
    }
}
 
