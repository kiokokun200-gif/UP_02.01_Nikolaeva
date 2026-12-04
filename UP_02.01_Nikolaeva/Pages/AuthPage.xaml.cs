using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UP_02._01_Nikolaeva.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtBoxLogin.Text;
            string password = Password.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageHelper.ShowError("Заполните все поля");
                return;
            }
            if (!Login(login, password))
            {
                MessageHelper.ShowInfo("Учетная запись с такими данными не найдена");
                return;
            }
            MessageHelper.ShowInfo("Успешный вход");
            TxtBoxLogin.Clear();
            Password.Clear();

            NavigationService.Navigate(new ProductsPage());
        }

        /// <summary>
        /// Метод выполняет аутентификацию пользователя и сохраняет текущего пользователя
        /// </summary>
        /// <param name="login">Логин пользователя</param>
        /// <param name="password">Пароль пользователя</param>
        /// <returns>Возвращает true если авторизация успешна и false если нет </returns>
        private bool Login(string login, string password)
        {
            var user = Core.context.User.FirstOrDefault(u => u.Login == login && u.Password == password);
            if (user != null)
            {
                UserData.currentUser = user;
                return true;
            }
            else return false;



        }

        private void BtnShowProduct_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }
    
}
}
