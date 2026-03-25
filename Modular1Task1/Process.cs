using System;
using System.Text;

namespace Modular1Task1
{
    public class Process
    {
        public void ProcessFile(string inputPath, string outputPath, TextOperation operation)
        {
            if (File.Exists(inputPath))
            {
                string text = File.ReadAllText(inputPath);

                string result = operation(text);

                File.AppendAllText(outputPath, result + Environment.NewLine);
            }
        }
    }
}
