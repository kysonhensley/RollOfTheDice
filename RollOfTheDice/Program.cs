namespace RollOfTheDice
{

    /*
    TODO: [] create a display for the dice rolls results
    TODO: [x] Create an accumulating method to add results while dice is being rolled multiple times
    TODO: [x] Create a Method to generate two random numbers between 1 and 6 which will be used to decide the dice roll result
    TODO: [x] Create a array that will hold all of the possible results of the dice rolls 
    TODO: [] Create a way for the user to re-roll the dice 
    TODO: [] Create a way for the user to exit the program
    TODO: [] Create a way for the user to see the history of their rolls
    */

    internal class Program
    {
        static void Main(string[] args)
        {
            DisplayResults();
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
            Console.WriteLine("Roll Of The Dice".PadLeft(40));
            Console.WriteLine("2 3 4 5 6 7 8 9 10 11 12");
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
