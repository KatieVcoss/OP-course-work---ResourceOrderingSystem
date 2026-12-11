using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace ResourceOrdering.Core.Security
{
    // Статический класс для хэширования и проверки паролей
    public static class PasswordHasher
    {
        #region Методы хэширования

        // Создание хэша пароля с использованием SHA256
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Преобразование пароля в байтовый массив
                byte[] bytes = Encoding.UTF8.GetBytes(password);

                // Вычисление хэша
                byte[] hash = sha256.ComputeHash(bytes);

                // Преобразование хэша в строку Base64
                return Convert.ToBase64String(hash);
            }
        }

        #endregion

        #region Методы проверки

        // Проверка соответствия пароля сохраненному хэшу
        public static bool VerifyPassword(string password, string storedHash)
        {
            // Вычисление хэша введенного пароля
            string computedHash = HashPassword(password);

            // Сравнение вычисленного хэша с сохраненным
            return computedHash == storedHash;
        }

        #endregion
    }
}