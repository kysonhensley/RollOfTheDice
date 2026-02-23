//Kyson Hensley
//RCET2265
//Spring 2026
//RollOfTheDice Program
//https://github.com/kysonhensley/RollOfTheDice.git

using System.Reflection.Metadata.Ecma335;

namespace RollOfTheDice
{

    /*
    TODO: [x] create a display for the dice rolls results
    TODO: [x] Create an accumulating method to add results while dice is being rolled multiple times
    TODO: [x] Create a Method to generate two random numbers between 1 and 6 which will be used to decide the dice roll result
    TODO: [x] Create a array that will hold all of the possible results of the dice rolls 
    TODO: [x] Create a way for the user to re-roll the dice 
    TODO: [x] Create a way for the user to exit the program
    TODO: [] Create a way for the user to see the history of their rolls
    */

    internal class Program
    {
        static void Main(string[] args)
        {
            string userInput = "";
            int userChoice = 0;
            // "Center" the title
            string title = "Roll Of The Dice";
            Console.WriteLine($"                          {title}");


            //while loop to run program until user decides to quit
            while (userChoice != 3)
            {
                Console.WriteLine("Enter 1. To Roll Dice or 2. to quit.");
                userInput = Console.ReadLine();
                userChoice = int.Parse(userInput);

                //if statement that compares userInput 
                if (userChoice == 1)
                {
                    RollDice1000Times();
                    DisplayResults();
                }
                else if (userChoice == 2)
                {
                    //if user inputs 2 this pulls out of while loop and goes directly to next line of code which is the pause
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please enter a 1 or a 2");
                }
                Console.WriteLine();
            }
            //pause
            Console.Read();
        }

        //Array to hold the count of each possible result of rolling two dice, seperate from main method so that way it can be accessed by other methods to be able to keep a history of the results
        static int[] KeepResultCount = new int[13];

        //Method to generate two random numbers between 1 and 6 which will be added together to decide the dice roll result 
        static int RandomNumberGenerator()
        {
            //creates a random number generator object
            Random random = new Random();
            //This returns the sum of two random numbers between 1 and 6 which represents the result of rolling two dice
            return random.Next(1, 7) + random.Next(1, 7);
        }

        //Method to create a display for the results
        static void DisplayResults()
        {
            // Create Header row
            string header = "|";
            for (int i = 2; i <= 12; i++)
            {
                header += $" {i,3} |";
            }

            // add dashed line
            for (int i = 0; i < header.Length; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();

            // add header
            Console.WriteLine(header);

            // add dashed line
            for (int i = 0; i < header.Length; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();

            // display data
            Console.Write("|");
            for (int i = 2; i <= 12; i++)
            {
                Console.Write($" {KeepResultCount[i],3} |");
            }
            Console.WriteLine();
        }

        static void RollDice1000Times()
        {
            //declare int variable to store the result of the dice rolls from the RandomNumberGenerator method
            int rollResult = 0;
            //for loop which will call the RandomNumberGenerator method 1000 times 
            for (int i = 0; i < 1000; i++)
            {
                //rollResult variable value is set to the result of the RandomNumberGenerator method
                rollResult = RandomNumberGenerator();
                //the variable rollResult is used so every value it gets assigned for each loop in the for loop it adds 1 to the KeepResultCount array
                KeepResultCount[rollResult]++;
            }
        }

    }
}
