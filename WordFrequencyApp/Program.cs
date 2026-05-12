using System;
using System.Collections.Generic;

namespace WordFrequencyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter directory path: ");
            string folderPath = Console.ReadLine();

            Console.Write("Enter N: ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Enter M: ");
            int m = int.Parse(Console.ReadLine());

            FileReader fileReader = new FileReader();
            TextProcessor textProcessor = new TextProcessor();
            WordCounter wordCounter = new WordCounter();

            try
            {
                List<string> contents = fileReader.ReadTextFiles(folderPath);

                foreach (string content in contents)
                {
                    List<string> words = textProcessor.ProcessText(content, n, m);

                    foreach (string word in words)
                    {
                        wordCounter.AddWord(word);
                    }
                }

                wordCounter.DisplayResults();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}