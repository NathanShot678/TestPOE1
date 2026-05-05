using System;

namespace Assignment1
{
    public class UIService
    {
        public void DisplayAsciiArt()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("     CYBER SECURITY AWARENESS BOT");
            Console.WriteLine("=========================================");
        }

        public void DisplayWelcomeBorder()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("WELCOME TO THE CYBERSECURITY CHATBOT");
            Console.WriteLine("=========================================");
        }

        public void DisplayPersonalisedWelcome(string userName)
        {
            Console.WriteLine("Hello " + userName + "!");
            Console.WriteLine("I'm here to help you stay safe online!");
        }

        public void DisplayHelpMenu()
        {
            Console.WriteLine("Ask me about: passwords, phishing, scams, privacy, or 2FA");
            Console.WriteLine("Type 'bye' to exit");
        }

        public void DisplayTypingEffect()
        {
            System.Threading.Thread.Sleep(500);
        }
    }
}