namespace Modular1Task2
{
    internal class Program
    {
        static void Main()
        {
            string logFile = @"C:\Users\oksan\source\repos\Modular1Task2\logPD21.txt";

            
            MessagePublisher publisher = new MessagePublisher();
            FileLogger logger = new FileLogger(logFile);

            
            publisher.OnMessageSent += logger.OnMessageReceived;

            for (int i = 1; i <= 4; i++)
            {
                Console.WriteLine("Введіть текст:");
                Console.Write(i + ". ");
                string userInput = Console.ReadLine();

                publisher.Send(userInput);
            }

        }
    }
}
