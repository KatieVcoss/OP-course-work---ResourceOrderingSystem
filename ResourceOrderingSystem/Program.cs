using System;
using System.Windows.Forms;

namespace ResourceOrderingSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критическая ошибка при запуске:\n{ex.Message}\n\n" +
                               "Проверьте:\n" +
                               "1. Файл App.config\n" +
                               "2. Подключение к базе данных\n" +
                               "3. Запущена ли SQL Server",
                               "Фатальная ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}