using System.Text.RegularExpressions;

namespace NewMag.WinApp.Utils
{
    public static class ValidationHelper
    {
        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidMobileNo(string mobile)
        {
            return Regex.IsMatch(mobile, @"^[0-9]{10}$");
        }

        public static bool IsValidUsername(string username)
        {
            return username.Length >= 5 && Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$");
        }

        public static bool IsValidPassword(string password)
        {
            return password.Length >= 6;
        }

        public static bool IsEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }
    }
}