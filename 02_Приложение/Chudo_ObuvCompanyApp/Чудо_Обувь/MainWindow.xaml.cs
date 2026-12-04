using System;
using System.Windows;
using ObuvCompanyApp.Data;

namespace ObuvCompanyApp
{
    public partial class MainWindow : Window
    {
        private readonly AuthRepository _authRepository = new();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                bool hasUsers =
                    await _authRepository.HasAnyUsersAsync();

                if (!hasUsers)
                {
                    var setupWindow = new AdminSetupWindow
                    {
                        Owner = this
                    };

                    bool? result = setupWindow.ShowDialog();

                    if (result != true)
                        Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось проверить пользователей:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Close();
            }
        }

        // Вход по логину
        private async void LoginButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show(
                    "Введите логин.",
                    "Вход в систему",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                LoginTextBox.Focus();
                return;
            }

            try
            {
                var user =
                    await _authRepository.AuthenticateAsync(login);

                if (user == null)
                {
                    MessageBox.Show(
                        "Пользователь с таким логином не найден или неактивен.",
                        "Ошибка авторизации",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    LoginTextBox.SelectAll();
                    LoginTextBox.Focus();
                    return;
                }

                OpenCatalog(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка авторизации:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // Вход гостем
        private void GuestButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenCatalog(null);
        }

        // Открытие каталога
        private void OpenCatalog(AuthenticatedUser? user)
        {
            var catalog = new CatalogWindow(user);

            catalog.Owner = this;
            catalog.Closed += (s, e) => Show();

            Hide();
            catalog.Show();
        }
    }
}