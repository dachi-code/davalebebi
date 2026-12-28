namespace დავალება_ლექცია_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region დავალება 1
            /*
            int[] arr1 = {1, 2, 3};
            int[] arr2 = { 4, 5, 6, 7, 8 };

            int lenght = arr1.Length + arr2.Length;
            int[] combinedArray = new int[lenght];
            
            for(int i = 0; i < arr1.Length; i++)
            {
                combinedArray[i] = arr1[i];
            }

            for(int i = 0; i < arr2.Length; i++)
            {
                combinedArray[i + arr1.Length] = arr2[i];
            }

            for(int i = 0; i < combinedArray.Length; i++)
            {
                Console.WriteLine(combinedArray[i]);
            }
            */

            #endregion

            #region დავალება 2
            /*
            int[] masivi = [3, 5, -4, 8, 11, 1, -1, 6];

            Console.WriteLine("Enter the target sum: ");
            bool isValidInput = int.TryParse(Console.ReadLine(), out int targetSum);

            if (isValidInput)
            {
                List<int[]> pairsList = new();
                int[] pair = new int[2];

                for (int i = 0; i < masivi.Length; i++)
                {
                    for (int j = i; j < masivi.Length; j++)
                    {
                        if (masivi[i] + masivi[j] == targetSum)
                        {
                            pair[0] = masivi[i];
                            pair[1] = masivi[j];

                            Console.WriteLine($"Pair found: {pair[0]}, {pair[1]}");
                            pairsList.Add(pair);
                        }
                    }
                }

                int[][] resultArray = pairsList.ToArray();

                if(resultArray.Length == 0)
                {
                    Console.WriteLine("No pairs found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }

            */

            #endregion

        }
    }
}
