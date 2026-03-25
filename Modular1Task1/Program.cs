using System.IO;
namespace Modular1Task1
{
    public delegate string TextOperation(string input);
    internal class Program
    {
        public static void Main()
        {
            string inputPath = @"C:\Users\oksan\source\repos\Modular1\textPD21.txt";
            string outputPath = @"C:\Users\oksan\source\repos\Modular1\resultPD21.txt";

            Process process = new Process();

            if (File.Exists(outputPath)) File.WriteAllText(outputPath, string.Empty);

            process.ProcessFile(inputPath, outputPath, (text) => text.ToUpper());
            process.ProcessFile(inputPath, outputPath, (text) => $"Кількість символів: {text.Length}");
            process.ProcessFile(inputPath, outputPath, (text) => {
                string[] words = text.Split(' ');
                return "Кількість слів: " + words.Length;
            });
        }
    }
}
