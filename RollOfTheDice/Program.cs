namespace RollOfTheDice
{
    
    /*
    TODO: [] create a display for the dice rolls results
    TODO: [] Create an accumulating method to add results while dice is being rolled multiple times
    TODO: [x] Create a Method to generate two random numbers between 1 and 6 which will be used to decide the dice roll result
    TODO: [] Create a array that will hold all of the possible results of the dice rolls 
    TODO: [] Create a way for the user to re-roll the dice 
    TODO: [] Create a way for the user to exit the program
    TODO: [] Create a way for the user to see the history of their rolls
    */

    internal class Program
    {
        static void Main(string[] args)
        {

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

        }
    }
}
