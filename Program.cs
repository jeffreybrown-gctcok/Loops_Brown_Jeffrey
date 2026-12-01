using System.Windows.Markup;

namespace Loops_Brown_Jeffrey
{
    internal class Program
    {
       

        static void Main(string[] args)
        {
            //ask for a sentence
            Console.WriteLine("Enter a Sentence");
            string sentence = Console.ReadLine();
            //call my method
            CountSpaces(sentence);
            //ask for some digits
            Console.WriteLine("Enter a whole number");
            string numbers = Console.ReadLine();

            CountDigits(numbers);

          

        }
        //put my code block in the method
        static int CountSpaces(string sentence)
        {


            //count spaces
            int spaceCount = 0;
            //Count the characters
            foreach (char character in sentence)
            {
                //count the spaces
                if (character == ' ')
                {
                   spaceCount++;
                   

                }

              
            
               
            }
            
            //print results
            Console.WriteLine($"\"{sentence}\" has {spaceCount} space(s).");
            //return the integer
            return spaceCount;
        }

        static double CountDigits(string numbers)
        {
            //establish a value I can use later
            double value = 0;

            //loop through numbers
            foreach (char num in numbers)
            {
                //get number values AND add them together
                value += char.GetNumericValue(num);
                
            }
            Console.WriteLine($"The sum of the digits {numbers} is {value}");
            //return double
            return value;
            
        }
    }
}


