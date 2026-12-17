using System.Text.RegularExpressions;

namespace ShopEase.Utils
{
    public static class Validator
    {
        public static bool IsEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        public static bool IsValidFullName(string name)
        {
            return Regex.IsMatch(name.Trim(), @"^[A-Za-z. ]{3,50}$");
        }

        public static bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username.Trim(), @"^[A-Za-z0-9_]{4,20}$");
        }

        public static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$");
        }

        public static bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone.Trim(), @"^01[3-9]\d{8}$");
        }
    }
}
