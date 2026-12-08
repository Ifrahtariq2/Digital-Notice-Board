
using System.Text.RegularExpressions;

namespace DigitalNoticeBoard.Database
{
    public class InputValidator
    {
        public static bool IsValidUsername(string username)
        {
            return !string.IsNullOrWhiteSpace(username) &&
                   Regex.IsMatch(username, @"^[a-zA-Z0-9_.]{3,50}$");
        }

        public static bool IsValidFullName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   Regex.IsMatch(name, @"^[a-zA-Z ]{2,100}$");
        }

        public static bool IsValidTitle(string title)
        {
            return !string.IsNullOrWhiteSpace(title) &&
                   title.Length <= 100;
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrEmpty(password) &&
                   password.Length >= 8;
        }
    }
}

