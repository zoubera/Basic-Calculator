namespace _1._3_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            char choice;

            do
            {
                // Input first number
                Console.Write("Enter first number:");
                double num1 = Convert.ToDouble(Console.ReadLine());

                // Input second number
                Console.Write("Enter second number:");
                double num2 = Convert.ToDouble(Console.ReadLine());

                // Input operation
                Console.Write("Enter symbol(/,+,-,*):");
                char symbol = Convert.ToChar(Console.ReadLine());

                double sum = 0;
                string arithmoperationName = "";

                // Perform calculation
                switch (symbol)
                {
                    case '+':
                        sum = num1 + num2;
                        arithmoperationName = "Addition";
                        break;
                    case '-':
                        sum = num1 - num2;
                        arithmoperationName = "Subtraction";
                        break;
                    case '*':
                        sum = num1 * num2;
                        arithmoperationName = "Multiplication";
                        break;
                    case '/':
                        if (num2 != 0)
                        {
                            sum = num1 / num2;
                            arithmoperationName = "Division";
                        }
                        else
                        {
                            Console.WriteLine("Division by zero is not allowed.");
                            arithmoperationName = "Error";
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid symbol entered.");
                        arithmoperationName = "Invalid";
                        break;
                }

                // Display result
                if (arithmoperationName != "Error" && arithmoperationName != "Invalid")
                {
                    Console.WriteLine($"{arithmoperationName}:{sum}");
                }

                // Ask to continue
                Console.WriteLine();
                Console.Write("Do you want to continue(y/n):");
                choice = Convert.ToChar(Console.ReadLine());
                Console.WriteLine();

            } while (choice == 'y' || choice == 'Y');
        }

    }
    
}
