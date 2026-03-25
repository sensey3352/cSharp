using System;
using System.Collections.Generic;
using System.Text;

namespace Modular1Task2
{
    public class FileLogger
    {
        private string _fileName;

        public FileLogger(string fileName)
        {
            _fileName = fileName;
        }
        public void OnMessageReceived(string message)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");

            string logEntry = "[" + time + "] " + message;

            File.AppendAllText(_fileName, logEntry + "\n");
        }

    }
}
