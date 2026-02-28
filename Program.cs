namespace PasswordGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string password = "";
            string userInput = "";
            bool again = true;

            PasswordGenerator passGenerator = new();

            while (again)
            {
                Console.WriteLine("Welcome to the CLI password Generator!");
                Console.WriteLine("Choose the length of the password between (8 - 32) character.");
                Console.Write("Length: ");

                if (!int.TryParse(Console.ReadLine(), out int userPassLength) || userPassLength < 8 || userPassLength > 32)
                {
                    Console.WriteLine("Invalid input. Please enter a number between 8 and 32.");
                    continue;
                }

                Console.WriteLine("Here's your password: ");

                password = passGenerator.GeneratePassword(userPassLength);
                Console.WriteLine(password);
                Console.WriteLine("Do you want another password?!");
                userInput = Console.ReadLine() ?? "no";
                if (userInput.ToLower() == "yes")
                {
                    Console.Clear();
                }
                else if (userInput.ToLower() == "no")
                {
                    again = false;
                    Console.Clear();
                    Console.WriteLine("Thanks for using our service!");

                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("\tUnknown answer - X");
                }
            }
        }
    }

    internal class PasswordGenerator
    {
        Random random = new();
        private char[] allChars = ['p', 'h', '0', '3', 'y', 'Q', 'B', 'v', 'S', 'e', '8', 'J', 't', 'm', 'k', '$', '7', 'R', 'o', 'C', 'A', 'D', 'L', 'z', 'g', 'I', '6', 'w', 'F', '1', 'n', '&', 'j', '2', 'x', 'P', 'q', 'H', 's', 'N', '*', 'u', '5', 'V', 'l', 'd', 'O', 'T', 'i', '4', 'c', 'Y', 'E', 'a', 'Z', 'b', 'f', 'U', 'K', 'r', 'W', 'G', 'X'];
        private string finalPassword = "";

        public string GeneratePassword(int passLength)
        {
            int tempIndex;
            int take = 0;
            finalPassword = "";

            int[] usedIndexes = new int[passLength];

            for (int ii = 0; ii < passLength; ii++)
            {
                usedIndexes[ii] = -1;
            }

            for (int i = 0; i < passLength; i++)
            {
                tempIndex = random.Next(0, allChars.Length);
                for (int j = 0; j < usedIndexes.Length; j++)
                {
                    if (tempIndex == usedIndexes[j])
                    {
                        take++;
                    }
                }

                if (take > 0)
                {
                    i -= 1;
                    take = 0;
                }
                else
                {
                    finalPassword += allChars[tempIndex].ToString();
                    usedIndexes[i] = tempIndex;
                }
            }

            return finalPassword;
        }
    }
}
