/* Sum digits in string
Given a string, write a method which returns sum of all digits in that string.
Assume that 
string contains only single digits.
Expected input and output
SumDigitsInString("1q2w3e") → 6 SumDigitsInString("L0r3m.1p5um") → 9
SumDigitsInString("") → 0
*/


class Program
{
    public static int SumDigitsInString(string userInput)
    {
        int sum = 0;

        foreach (char c in userInput)
        {
            if (c >= '0' && c <= '9')
            {
                sum += c - '0';
            }
        }
        return sum;
    }

    public static int SumDigitsInStringAgain(string userInput)
    {
        int sum = 0;
        string digits = "0123456789";

        foreach (char c in userInput)
        {
            int index = digits.IndexOf(c);
            if (index != -1)
            {
                sum += index;
            }
        }
        return sum;
    }

    public static int SumMoreDigitsInAString(string userInput)
    {
        int sum = 0;
        foreach (char c in userInput)
        {
            if (c >= '0' && c <= '9')
            {
                int digit = 0;
                if (c == '0') digit = 0;
                else if (c == '1') digit = 1;
                else if (c == '2') digit = 2;
                else if (c == '3') digit = 3;
                else if (c == '4') digit = 4;
                else if (c == '5') digit = 5;
                else if (c == '6') digit = 6;
                else if (c == '7') digit = 7;
                else if (c == '8') digit = 8;
                else if (c == '9') digit = 9;

                sum += digit;
            }
        }
        return sum;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Enter a string of letters and numbers: ");
        string userInput = Console.ReadLine();

        Console.WriteLine(SumDigitsInString(userInput));

        Console.WriteLine(SumDigitsInStringAgain(userInput));

        Console.WriteLine(SumMoreDigitsInAString(userInput));
    }
}