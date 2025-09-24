using System.Text;

namespace CaesarCypherLab
{
    public static class CaesarCypher
    {
        public static Dictionary<char,int> getMostFrequentLetter(string filePath)
        {
            Dictionary<char, int> letterCount = new Dictionary<char, int>();

            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    line = line.ToUpper();
                    for (int i=0; i < line.Length; i++)
                    {
                        char letter = line[i];
                        if (char.IsLetter(letter))
                        {
                            if (!letterCount.ContainsKey(letter))
                            {
                                letterCount[letter] = 0;
                            }
                            letterCount[letter]++;
                        }
                    }
                }
            }

            var twoMostCommon = letterCount.OrderByDescending(x => x.Value).Take(2);
            return twoMostCommon.ToDictionary(x => x.Key, x => x.Value);
        }
        public static int shiftCalculator(string filePath, string encryptedFilePath)
        {
            int trainingMostFrequent = getMostFrequentLetter(filePath).ElementAt(0).Key -'A';
            int encryptedMostFrequent = getMostFrequentLetter(encryptedFilePath).ElementAt(0).Key -'A';

            int shift = (encryptedMostFrequent - trainingMostFrequent + 26) % 26;

            return shift;
        }

        public static string DecryptFile(string filePath, int shift)
        {
            StringBuilder decryptedFile = new StringBuilder();

            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                while((line = sr.ReadLine()) != null)
                {
                    for (int i = 0; i < line.Length; i++)
                    {
                        char letter =line[i];
                        char decryptedLetter;
                        if (!char.IsLetter(letter))
                        {
                            decryptedLetter = letter;
                        }
                        else
                        {
                            char letterCase;
                            if (char.IsUpper(letter))
                            {
                                letterCase = 'A';
                            }
                            else
                            {
                                letterCase = 'a';
                            }

                            int decryptedShift = (letter - letterCase - shift + 26) % 26;
                            decryptedLetter = (char)(decryptedShift + letterCase);
                        }
                        decryptedFile.Append(decryptedLetter);
                    }
                    decryptedFile.AppendLine();
                }
            }
            return decryptedFile.ToString();
        }
    }    
}
