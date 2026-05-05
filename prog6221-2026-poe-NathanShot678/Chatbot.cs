using System;

namespace Assignment1
{
    public class Chatbot
    {
        private string? _userName;
        private AudioService _audioService;
        private UIService _uiService;

        public Chatbot()
        {
            _audioService = new AudioService();
            _uiService = new UIService();
        }

        public void Start()
        {
            // Play voice greeting
            _audioService.PlayGreeting();

            // Display ASCII art
            _uiService.DisplayAsciiArt();

            // Display welcome border
            _uiService.DisplayWelcomeBorder();

            // Ask for name
            Console.Write("May I have your name? ");
            _userName = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(_userName))
            {
                Console.Write("Please enter your name: ");
                _userName = Console.ReadLine();
            }

            // Personalised welcome
            _uiService.DisplayPersonalisedWelcome(_userName);

            // Show help menu
            _uiService.DisplayHelpMenu();

            // Start conversation
            RunConversation();
        }

        private void RunConversation()
        {
            bool running = true;

            while (running)
            {
                Console.Write("\n[" + _userName + "] ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("[Bot] Please type something!");
                    continue;
                }

                string lowerInput = input.ToLower();

                if (lowerInput == "bye" || lowerInput == "goodbye" || lowerInput == "exit")
                {
                    Console.WriteLine("[Bot] Goodbye " + _userName + "! Stay safe online!");
                    running = false;
                    break;
                }

                string response = GetResponse(lowerInput);

                // Add typing effect
                _uiService.DisplayTypingEffect();

                Console.WriteLine("[Bot] " + response);
            }
        }

        private string GetResponse(string input)
        {
            if (input.Contains("hello") || input.Contains("hi") || input.Contains("hey"))
            {
                return "Hello " + _userName + "! How can I help you today?";
            }

            if (input.Contains("how are you"))
            {
                return "I'm doing great! Thanks for asking!";
            }

            if (input.Contains("password"))
            {
                return "Use strong passwords with at least 12 characters, numbers, and symbols!";
            }

            if (input.Contains("phish"))
            {
                return "Never click suspicious links in emails or messages!";
            }

            if (input.Contains("scam"))
            {
                return "If something sounds too good to be true, it probably is a scam!";
            }

            if (input.Contains("privacy"))
            {
                return "Always check your privacy settings on social media!";
            }

            if (input.Contains("help"))
            {
                return "You can ask me about: passwords, phishing, scams, privacy, or 2FA";
            }

            if (input.Contains("2fa") || input.Contains("two factor"))
            {
                return "Enable two-factor authentication on all your important accounts!";
            }

            return "I'm not sure. Try asking about passwords, phishing, or scams!";
        }
    }
}