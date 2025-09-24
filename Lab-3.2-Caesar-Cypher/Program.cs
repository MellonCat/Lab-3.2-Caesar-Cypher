
using System.IO;
using System.Numerics;
using System.Text;

namespace CaesarCypherLab
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string trainingFilePath = @"C:\Users\kyleg\Downloads\lab3.2-cypher\TheRaven.txt";
                string encryptedFilePath = @"C:\Users\kyleg\Downloads\lab3.2-cypher\Encrypted.txt";
                string outputFilePath = @"C:\temp\DecryptedText.txt";

                Console.WriteLine($"Reading input file “{Path.GetFileName(trainingFilePath)}”.");

                int lineCount = 0;
                int charCount = 0;

                using (StreamReader sr = new StreamReader(trainingFilePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        lineCount++;
                        charCount += line.Length;
                    }
                }
                Console.WriteLine($"Length of input file is {lineCount} lines, and {charCount} characters.");

                var MostCommonTraining = CaesarCypher.getMostFrequentLetter(trainingFilePath);
                Console.WriteLine($"The two most occurring characters are {MostCommonTraining.ElementAt(0).Key} and {MostCommonTraining.ElementAt(1).Key}, occurring {MostCommonTraining.ElementAt(1).Value} times and {MostCommonTraining.ElementAt(1).Value} times.");

                Console.WriteLine($"Reading the encrypted file “{Path.GetFileName(encryptedFilePath)}”.");

                var MostCommonEncrypted = CaesarCypher.getMostFrequentLetter(encryptedFilePath);
                Console.WriteLine($"The most occurring character is {MostCommonEncrypted.ElementAt(0).Key}, occurring {MostCommonEncrypted.ElementAt(0).Value} times.");

                int shift = CaesarCypher.shiftCalculator(trainingFilePath, encryptedFilePath);
                Console.WriteLine($"A shift factor of {shift} has been determined.");

               
                string decryptedText = CaesarCypher.DecryptFile(encryptedFilePath, shift);
                File.WriteAllText(outputFilePath, decryptedText);


                Console.WriteLine($"Writing output file now to “{Path.GetFileName(outputFilePath)}”");

                Console.WriteLine("Display the file? (y/n)");
                string display = Console.ReadLine().Trim().ToLower();
                if( display == "y")
                {
                    Console.WriteLine(decryptedText);
                }
               

                
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }


            


            
        }
    }
}