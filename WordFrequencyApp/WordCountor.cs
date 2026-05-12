using System;
using System.Collections.Generic;

namespace WordFrequencyApp
{
    class WordCounter
    {
        private Dictionary<string, int> wordCounts =
            new Dictionary<string, int>();

        public void AddWord(string word)
        {
            if (wordCounts.ContainsKey(word))
            {
                wordCounts[word]++;
            }
            else
            {
                wordCounts[word] = 1;
            }
        }

        public void DisplayResults()
        {
            Console.WriteLine("\nWord Frequencies:\n");

            foreach (KeyValuePair<string, int> entry in wordCounts)
            {
                Console.WriteLine(entry.Key + " : " + entry.Value);
            }
        }
    }
}