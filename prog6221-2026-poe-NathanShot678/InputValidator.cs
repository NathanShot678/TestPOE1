using System;

namespace Assignment1
{
    public class InputValidator
    {
        public bool IsEmptyInput(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }
    }
}