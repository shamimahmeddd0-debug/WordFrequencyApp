using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace WordFrequencyApp
{
    class TextProcessor
    {
        public List<string> ProcessText(string text, int n, int m)
        {
            List<string> wordsList = new List<string>();

            string cleanedText = Regex.Replace(text.ToLower(), @"[^\w\s]", " ");

            string[] words = cleanedText.Split(
                new char[] { ' ', '\t', '\n', '\r' },
                StringSplitOptions.RemoveEmptyEntries
            );

            foreach (string word in words)
            {
                string processedWord = word;

                if (processedWord.Length > n)
                {
                    if (processedWord.Length > m)
                    {
                        processedWord =
                            processedWord.Substring(0, processedWord.Length - m);
                    }
                }

                wordsList.Add(processedWord);
            }

            return wordsList;
        }
    }
}
