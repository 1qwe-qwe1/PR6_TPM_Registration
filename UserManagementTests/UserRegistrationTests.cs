using Microsoft.VisualStudio.TestTools.UnitTesting;
using PR6_TPM_Registration;
using System;


namespace UserManagementTests
{
    [TestClass]
    public class UserRegistrationTests
    {
        private UserValidator _validator;

        [TestInitialize]
        public void Setup()
        {
            _validator = new UserValidator();
        }

        // Тест 1: Все данные верны
        [TestMethod]
        public void Register_ValidAllData_ReturnsSuccess()
        {
            string username = "User1";
            string password = "Ktr#rrEls1!";
            string email = "user1@mail.com";

            _validator.Register(username, password, email);
            Assert.IsTrue(true);
        }

        // Тест 2: Имя пользователя слишком длинное
        [TestMethod]
        public void Register_UsernameLength31_ReturnsError()
        {
            string username = new string('a', 31);
            string password = "Ktr#rrEls1!";
            string email = "test@mail.com";

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _validator.Register(username, password, email));

            StringAssert.Contains(ex.Message, "30");
        }

        // Тест 3: Имя пользователя ровно 30 символов
        [TestMethod]
        public void Register_UsernameLength30_ReturnsSuccess()
        {
            string username = new string('a', 30);
            string password = "Ktr#rrEls1!";
            string email = "test@mail.com";

            _validator.Register(username, password, email);
            Assert.IsTrue(true);
        }

        // Тест 4: Пароль без заглавной буквы
        [TestMethod]
        public void Register_PasswordWithoutUppercase_ReturnsError()
        {
            string username = "User1";
            string password = "rtrrrels1!";
            string email = "user1@mail.com";

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _validator.Register(username, password, email));

            StringAssert.Contains(ex.Message, "заглавную");
        }

        // Тест 5: Пароль без цифры
        [TestMethod]
        public void Register_PasswordWithoutDigit_ReturnsError()
        {
            string username = "User1";
            string password = "Ktr#rrEls!";
            string email = "user1@mail.com";

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _validator.Register(username, password, email));

            StringAssert.Contains(ex.Message, "цифру");
        }

        // Тест 6: Пароль без спецсимвола
        [TestMethod]
        public void Register_PasswordWithoutSpecialChar_ReturnsError()
        {
            string username = "User1";
            string password = "KtrrrEls1";
            string email = "user1@mail.com";

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _validator.Register(username, password, email));

            StringAssert.Contains(ex.Message, "специальный");
        }

        // Тест 7: Невалидный Email
        [TestMethod]
        public void Register_InvalidEmailFormat_ReturnsError()
        {
            string username = "User1";
            string password = "Ktr#rrEls1!";
            string email = "usermail.com";

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _validator.Register(username, password, email));

            StringAssert.Contains(ex.Message, "Email");
        }

        // Тест 8: Пароль ровно 8 символов
        [TestMethod]
        public void Register_PasswordLength8ValidComplexity_ReturnsSuccess()
        {
            string username = "User1";
            string password = "KrrEls1!";
            string email = "user1@mail.com";

            _validator.Register(username, password, email);
            Assert.IsTrue(true);
        }

        // Тест 9: Пустое имя пользователя
        [TestMethod]
        public void Register_EmptyUsername_ReturnsError()
        {
            string username = "";
            string password = "Ktr#rrEls1!";
            string email = "test@mail.com";

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _validator.Register(username, password, email));

            StringAssert.Contains(ex.Message, "Имя");
        }

        // Тест 10: Слишком короткий пароль
        [TestMethod]
        public void Register_PasswordLength7_ReturnsError()
        {
            string username = "User1";
            string password = "KrEls1!";
            string email = "user1@mail.com";

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _validator.Register(username, password, email));

            StringAssert.Contains(ex.Message, "8");
        }


        // Тест 11: Пустой email
        [TestMethod]
        public void Register_EmptyEmail_ReturnsError()
        {
            string username = "User1";
            string password = "Ktr#rrEls1!";
            string email = "";

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _validator.Register(username, password, email));

            StringAssert.Contains(ex.Message, "Email");
        }

    }
}
