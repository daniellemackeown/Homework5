namespace Homework5;

class Program
{
    static void Main(string[] args)
    {
        //Call Q1 method
        static int FindLargest(int a, int b)
        {
            if (a > b)
                return a;
            else
                return b;
        }

        //Call Q2 method
        static int MaxOfTwo(int x, int y)
        {
            if (x > y)
                return x;
            else
                return y;
        }
        static int MaxOfFour(int a, int b, int c, int d)
        {
            int max1 = MaxOfTwo(a, b);
            int max2 = MaxOfTwo(c, d);
            int max = MaxOfTwo(max1, max2);
            return max;

        }

        // Call Q3 method
        static bool checkAge(int birthYear)
        {
            int currentYear = DateTime.Now.Year;
            int age = currentYear - birthYear;
            return age >= 18;
        }
        static void createAccount()
        {
            Console.WriteLine("Enter your username: ");
            string username = Console.ReadLine();

            Console.WriteLine("Enter your password: ");
            string password1 = Console.ReadLine();

            Console.WriteLine("Enter your password again: ");
            string password2 = Console.ReadLine();

            Console.WriteLine("Enter your birth year: ");
            int birthYear;
            bool validYear = int.TryParse(Console.ReadLine(), out birthYear);

            if (!validYear)
            {
                Console.WriteLine("Invalid birth year input.");
                return;
            }

            if (checkAge(birthYear))
            {
                if (password1 == password2)
                {
                    Console.WriteLine("Account is created successfully");
                }
                else
                {
                    Console.WriteLine("Wrong password");
                }
            }
            else
            {
                Console.WriteLine("Could not create an account");
            }
        }

        //Q1 method
        {
            int a = 3, b = 5;
            int largest = FindLargest(a, b);

            Console.WriteLine("a = {0}; b = {1}", a, b);
            Console.WriteLine("The largest number is: " + largest);
        }

        //Q2 method
        {
            int a = 3, b = 5, c = 7, d = 9;

            int largest = MaxOfFour(a, b, c, d);
            Console.WriteLine("a = " + a + "; b = " + b + "; c = " + c + "; d =" + d + ";");
            Console.WriteLine("The largest number is: " + largest);
        }

        //Q3 method
        {
            createAccount();
        }
    }
}
