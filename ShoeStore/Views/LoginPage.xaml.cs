using Microsoft.EntityFrameworkCore;
using ShoeStore.Data;
using ShoeStore.Services;
using ShoeStore.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ShoeStore.Views
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            if (login.Length == 0)
            {
                Messages.Warning("Поле логина пустое. Введите логин и нажмите «Войти».");
                return;
            }
            try
            {
                using var context = new ShoeStoreDbContext();
                Session.CurrentUser = context.Users.Include(user => user.Role).FirstOrDefault(user => user.Login == login);
            }
            catch (Exception exception)
            {
                Messages.DatabaseError(exception);
                return;
            }
            if (Session.CurrentUser == null)
            {
                Messages.Error($"Пользователь с логином «{login}» не найден. Проверьте раскладку клавиатуры и написание или войдите без авторизации.");
                return;
            }
            LoginTextBox.Clear();
            NavigationService.Navigate(new CatalogPage());
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            NavigationService.Navigate(new CatalogPage());
        }
    }
}
