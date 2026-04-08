using System.Linq;
using System.Text.RegularExpressions;

namespace AccessSystem.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsPasswordComplex(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                return false;
            bool hasLetter = password.Any(char.IsLetter);
            bool hasDigit = password.Any(char.IsDigit);
            return hasLetter && hasDigit;
        }
    }
}