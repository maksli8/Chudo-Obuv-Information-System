using System;
using System.Windows;
using ObuvCompanyApp.Data;

namespace ObuvCompanyApp
{
    public partial class AdminSetupWindow : Window
    {
        private readonly AuthRepository _authRepository = new();

        public AdminSetupWindow()
        {
            InitializeComponent();
        }

        private async void CreateAdminButton_Click(object sender, RoutedEventArgs e)
        {
            string login = SetupLoginTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                SetupLoginTextBox.Focus();
                return;
            }

            try
            {
                CreateAdminButton.IsEnabled = false;
                bool created = await _authRepository.CreateInitialAdminAsync(login);
                if (!created)
                {
                    MessageBox.Show("Первоначальная регистрация недоступна: в базе уже есть пользователь.",
                        "Регистрация", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MessageBox.Show("Администратор успешно создан. Вход выполняется по логину.",
                    "Регистрация завершена", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось создать администратора:\n" + ex.Message,
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (IsVisible) CreateAdminButton.IsEnabled = true;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
