using Microsoft.EntityFrameworkCore;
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
using wpfka.Components;
using wpfka.Models;

namespace wpfka.Views
{
    /// <summary>
    /// Логика взаимодействия для OrdersView.xaml
    /// </summary>
    public partial class OrdersView : Page
    {
        public string Title = "Заказы";

        public OrdersView()
        {
            InitializeComponent();
            loadOrders();
        }

        public void loadOrders()
        {
            List<Order> orders = UpDemoContext.getContext.Orders
                                                        .Include(o => o.Status)
                                                        .Include(o => o.Pickup)
                                                        .Include(o => o.OrderGoods)
                                                            .ThenInclude(o => o.GoodArticleNavigation)
                                                        .ToList();
            lstView.ItemsSource = orders;
        }

        private void OrderCard_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow main && main.currUser != null)
            {
                if (main.currUser.RoleId != 3)
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            if (lstView.SelectedItem is not null)
            {
                if (lstView.SelectedItem is Order ord)
                {
                    if (Application.Current.MainWindow is MainWindow main)
                    {
                        main.mainFrame.NavigationService.Navigate(new EditOrderView(ord));
                    }
                }
            }
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            if (lstView.SelectedItem is not Order selectedOrder)
            {
                MessageBox.Show("Пожалуйста, выберите заказ для удаления",
                               "Внимание",
                               MessageBoxButton.OK,
                               MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы действительно хотите удалить заказ \"{selectedOrder.OrderCode}\"?\n" +
                                        $"Дата заказа: {selectedOrder.OrderDate:dd.MM.yyyy}\n" +
                                        $"Статус: {selectedOrder.Status?.StatusName}",
                                        "Подтверждение удаления",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Exclamation,
                                        MessageBoxResult.No);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                var context = UpDemoContext.getContext;

                context.Entry(selectedOrder)
                       .Collection(o => o.OrderGoods)
                       .Load();

                if (selectedOrder.OrderGoods != null && selectedOrder.OrderGoods.Any())
                {
                    context.OrderGoods.RemoveRange(selectedOrder.OrderGoods);
                }

                context.Orders.Remove(selectedOrder);
                context.SaveChanges();

                MessageBox.Show($"Заказ \"{selectedOrder.OrderCode}\" успешно удален!",
                               "Успех",
                               MessageBoxButton.OK,
                               MessageBoxImage.Information);

                loadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении заказа:\n{ex.Message}\n\n" +
                               $"Детали: {(ex.InnerException?.Message ?? "Отсутствуют")}",
                               "Критическая ошибка",
                               MessageBoxButton.OK,
                               MessageBoxImage.Error);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow main)
            {
                main.mainFrame.NavigationService.Navigate(new EditOrderView());
            }
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            loadOrders();
        }
    }
}
