using System.Text;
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
using wpfka.Views;

namespace wpfka
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public User? currUser = null;
        public MainWindow()
        {
            InitializeComponent();
            mainFrame.NavigationService.Navigate(new AuthView());
        }

        private void exitBtn_Click(object sender, RoutedEventArgs e)
        {
            currUser = null;
            mainFrame.NavigationService.Navigate(new AuthView());
            AddShoeBtn.Visibility = Visibility.Collapsed;
            OrdersBtn.Visibility = Visibility.Collapsed;
        }

        private void AddShoeBtn_Click(object sender, RoutedEventArgs e)
        {
            mainFrame.NavigationService.Navigate(new AddShoeView());
        }

        private void Label_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (currUser == null)
            {
                mainFrame.NavigationService.Navigate(new AuthView());
            }
            else
            {
                mainFrame.NavigationService.Navigate(new MainView());
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void mainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            string ttl = "";
            switch (mainFrame.Content)
            {
                case AuthView auth:
                    ttl = auth.Title;
                    break;
                case AddShoeView add:
                    ttl = add.Title;
                    break;
                case MainView main:
                    ttl = main.Title;
                    break;
                case OrdersView orders:
                    ttl = orders.Title;
                    break;
            }
            Title = Title.Split(' ')[0] + " " + Title.Split(' ')[1]  + " - " + ttl;
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            mainFrame.NavigationService.Navigate(new OrdersView());
        }
    }
}