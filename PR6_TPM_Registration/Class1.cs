using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PR6_TPM_Registration
{
    public class UserValidator
    {
        public void Register(string username, string password, string email)
        {
            if (string.IsNullOrEmpty(username))
                throw new ArgumentException("Имя пользователя не может быть пустым.");

            if (username.Length > 30)
                throw new ArgumentException("Имя пользователя должно быть не более 30 символов.");

            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Пароль не может быть пустым.");

            if (password.Length < 8)
                throw new ArgumentException("Пароль должен содержать не менее 8 символов.");

            if (!Regex.IsMatch(password, "[A-Z]"))
                throw new ArgumentException("Пароль должен содержать хотя бы одну заглавную букву.");

            if (!Regex.IsMatch(password, "[a-z]"))
                throw new ArgumentException("Пароль должен содержать хотя бы одну строчную букву.");

            if (!Regex.IsMatch(password, "[0-9]"))
                throw new ArgumentException("Пароль должен содержать хотя бы одну цифру.");

            if (!Regex.IsMatch(password, "[^a-zA-Z0-9]"))
                throw new ArgumentException("Пароль должен содержать хотя бы один специальный символ.");

            if (string.IsNullOrEmpty(email))
                throw new ArgumentException("Email не может быть пустым.");

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                if (addr.Address != email)
                    throw new ArgumentException("Некорректный формат Email.");
            }
            catch (FormatException)
            {
                throw new ArgumentException("Некорректный формат Email.");
            }
        }
    }
}