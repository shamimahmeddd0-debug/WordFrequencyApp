using System;
using System.Collections.Generic;
using System.IO;

namespace WordFrequencyApp
{
    class FileReader
    {
        public List<string> ReadTextFiles(string folderPath)
        {
            List<string> fileContents = new List<string>();

            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException("Directory not found.");
            }

            string[] files = Directory.GetFiles(folderPath, "*.txt");

            foreach (string file in files)
            {
                string content = File.ReadAllText(file);
                fileContents.Add(content);
            }

            return fileContents;
        }
    }
}