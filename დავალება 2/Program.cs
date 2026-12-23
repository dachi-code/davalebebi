namespace დავალება_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region task 1
            /*
            Console.WriteLine("Enter a number:");
            bool isValidInput = int.TryParse(Console.ReadLine(), out int number);
            
            if (isValidInput)
            {
                for (int i = 1; i < 11; i++)
                {
                    Console.WriteLine($"{number} x {i} = {number * i}");
                }
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
            */
            #endregion

            #region task 2
            /*
            Console.WriteLine("Enter a number:");
            bool isValidInput = int.TryParse(Console.ReadLine(), out int number);
            int sum = 0;

            if (isValidInput)
            {
                for (int i = 1; i < number; i++)
                {
                    if (i % 2 == 0)
                    {
                        sum += i;
                    }
                }
            }

            Console.WriteLine($"The sum is is: {sum}.");
            */
            #endregion

            #region task 3
            /*
            int randomNumber = Random.Shared.Next(1, 101);
            Console.WriteLine("Enter a number:");

            while(int.TryParse(Console.ReadLine(), out int number) && number != randomNumber)
            {
                if (number < randomNumber)
                {
                    Console.WriteLine("higher");
                }
                else
                {
                    Console.WriteLine("lower");
                }
            }

            Console.WriteLine("You guessed the number.");
            */
            #endregion
        }
    }
}
