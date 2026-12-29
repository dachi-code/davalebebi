namespace დავალება_ლექცია_6
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region davaleba1
            /*
            Console.WriteLine("შეიყვანეთ პირველი ქულა: ");
            bool isValidFirstScore = int.TryParse(Console.ReadLine(), out int firstScore);

            Console.WriteLine("შეიყვანეთ მეორე ქულა: ");
            bool isValidSecondScore = int.TryParse(Console.ReadLine(), out int secondScore);

            Console.WriteLine("შეიყვანეთ მესამე ქულა: ");
            bool isValidThirdScore = int.TryParse(Console.ReadLine(), out int thirdScore);

            bool allScoresValid = isValidFirstScore && isValidSecondScore && isValidThirdScore;

            bool IsvalidScore(int score)
            {
                return score >= 0 && score <= 100;
            }
            if (!allScoresValid)
            {
                Console.WriteLine("შეიყვანეთ მხოლოდ რიცხვები.");
            }
            else if(!IsvalidScore(firstScore) || !IsvalidScore(secondScore) || !IsvalidScore(thirdScore))
            {
                Console.WriteLine("შეიყვანეთ ქულები 0-დან 100-მდე.");
                Console.WriteLine("asdfasssssssss");
            }
            else
            {
                int studentsAverage = CalculateAverage(firstScore, secondScore, thirdScore);
                Console.WriteLine($"საშუალო ქულა: {studentsAverage}");

                char studentsGrade = GetGrade(studentsAverage);
                Console.WriteLine($"სტუდენტის შეფასება: {studentsGrade}");

                if (IsPassed(firstScore, secondScore, thirdScore))
                {
                    Console.WriteLine("თქვენ წარმატებით ჩააბარეთ");
                }
                else
                {
                    Console.WriteLine("სამწუხაროდ თქვენ ვერ ჩააბარეთ");
                }
            }

            */
            #endregion

            #region davaleba2
            /*
            Console.WriteLine("sheiyvane erti mteli ricxvi: ");
            bool isValidNumber = int.TryParse(Console.ReadLine(), out int num);

            bool IsPositive(int number)
            {
                if (number >= 0)
                {
                    return true;
                }
                return false;
            }

            Console.WriteLine(IsEven(num));
            Console.WriteLine(IsPrime(num));
            Console.WriteLine(CountDigits(num));
            Console.WriteLine(ReverseNumber(num));
            Console.WriteLine(IsPositive(num));
            */
            #endregion

        }

        #region davaleba1
        static int CalculateAverage(int score1, int score2, int score3)
        {
            return (score1 + score2 + score3) / 3;
        }

        static char GetGrade(int number)
        {
            if (number >= 90)
            {
                return 'A';
            }
            else if (number >= 80)
            {
                return 'B';
            }
            else if (number >= 70)
            {
                return 'C';
            }
            else if (number >= 60)
            {
                return 'D';
            }
            else
            {
                return 'F';
            }
        }

        static bool IsPassed(int grade1, int grade2, int grade3)
        {
            if(GetGrade(grade1) != 'F' && GetGrade(grade2) != 'F' && GetGrade(grade3) != 'F')
                return true;
            else
                return false;
        }



        #endregion

        #region davaleba2

        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }
        
        static bool IsPrime(int number)
        {
            if (number < 2)
            {
                return false;
            }
            else if( number == 2)
            {
                return true;
            }
            for (int i = 2; i < number; i++) 
            {
                if (number % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static int CountDigits(int number)
        {
            string numStr = number.ToString();
            return numStr.Length;
        }

        static int ReverseNumber(int number)
        {
            string numStr = number.ToString();
            string reversed = "";

            for (int i = numStr.Length - 1; i >= 0; i--)
            {
                reversed += numStr[i];
            }
            number = int.Parse(reversed);
            return number;
        }

        #endregion
    }
}
