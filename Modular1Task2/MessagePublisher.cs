using System;
using System.Collections.Generic;
using System.Text;

namespace Modular1Task2
{
    public delegate void MessageHandler(string message);
    public class MessagePublisher
    {
        public event MessageHandler OnMessageSent;

        public void Send(string message)
        {
            if (OnMessageSent != null)
            {
                OnMessageSent(message);
            }
        }
    }
}
