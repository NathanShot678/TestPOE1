using System;

namespace Assighnment1
{
    public class ResponseGenerator
    {
        private Random _random = new Random();

        public bool IsGreeting(string input)
        {
            return input.Contains("hello") || input.Contains("hi") || input.Contains("hey");
        }

        public bool IsPurposeQuestion(string input)
        {
            return input.Contains("purpose") || input.Contains("what do you do");
        }

        public bool IsHowAreYou(string input)
        {
            return input.Contains("how are you");
        }

        public string GetGreetingResponse(string userName)
        {
            string[] greetings = { "Hello " + userName + "!", "Hi " + userName + "!", "Hey " + userName + "!" };
            return greetings[_random.Next(greetings.Length)];
        }

        public string GetPurposeResponse()
        {
            return "I teach you about cybersecurity!";
        }

        public string GetHelpResponse()
        {
            return "Ask about passwords, phishing, scams, privacy, or 2FA";
        }

        public string GetPasswordTip()
        {
            return "Use strong, unique passwords for each account!";
        }

        public string GetPhishingTip()
        {
            return "Never click suspicious links in emails!";
        }

        public string GetSafeBrowsingTip()
        {
            return "Look for https:// in your browser!";
        }

        public string GetScamTip()
        {
            return "If it sounds too good to be true, it probably is!";
        }

        public string GetPrivacyTip()
        {
            return "Review your privacy settings on social media!";
        }

        public string GetTwoFactorTip()
        {
            return "Enable 2FA on all your important accounts!";
        }

        public string GetHowAreYouResponse()
        {
            return "I'm doing great! How can I help you today?";
        }

        public string GetDefaultResponse()
        {
            return "I'm not sure I understand. Ask about passwords, phishing, or scams!";
        }
    }
}