using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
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
using wpfka.Models;

namespace wpfka.Views
{
    /// <summary>
    /// Логика взаимодействия для AuthView.xaml
    /// </summary>
    public partial class AuthView : Page
    {
        public string Title = "Авторизация";
        public AuthView()
        {
            InitializeComponent();
            if (Application.Current.MainWindow is MainWindow main)
            {
                main.exitBtn.Visibility = Visibility.Collapsed;
                main.AddShoeBtn.Visibility = Visibility.Collapsed;
                main.mainFrame.NavigationService.Navigate(new MainView());
            }
        }

        private void logIn_Click(object sender, RoutedEventArgs e)
        {
            User existUser = UpDemoContext.getContext.Users.FirstOrDefault(u => u.UserMail == mail.Text);

            if (existUser is null)
            {
                MessageBox.Show("Неверные данные!");
                return;
            }

            if (existUser.Password == password.Password)
            {
                MessageBox.Show("Успешный вход!");
                if (Application.Current.MainWindow is MainWindow main)
                {
                    main.currUser = existUser;
                    main.exitBtn.Visibility = Visibility.Visible;
                    main.mainFrame.NavigationService.Navigate(new MainView());
                }
            }
        }

        private void guest_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow main)
            {
                main.mainFrame.NavigationService.Navigate(new MainView());
            }
        }
    }
}
