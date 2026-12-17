using System.Windows;

namespace ShoeStore.Services
{
    public static class Messages
    {
        public static void Info(string text)
        {
            MessageBox.Show(text, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static void Warning(string text)
        {
            MessageBox.Show(text, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void Error(string text)
        {
            MessageBox.Show(text, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static void DatabaseError(Exception exception)
        {
            Error($"Не удалось обратиться к базе данных.\nПроверьте, что SQL Server запущен и строка подключения в appsettings.json верна, затем повторите действие.\n\nПодробности: {exception.Message}");
        }

        public static bool Confirm(string text)
        {
            MessageBoxResult result = MessageBox.Show(text, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            return result == MessageBoxResult.Yes;
        }
    }
}
