using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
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
    /// Логика взаимодействия для EditOrderView.xaml
    /// </summary>
    public partial class EditOrderView : Page
    {
        public Order currentOrder = new Order()
        {
            OrderId = 0
        };
        public EditOrderView()
        {
            InitializeComponent();
            loadProperties();
            orderDatePicker.SelectedDate = DateTime.Now;
            statusCbox.SelectedItem = "Новый";
            statusCbox.IsEnabled = false;
        }

        public EditOrderView(Order order)
        {
            InitializeComponent();
            currentOrder = order;
            loadProperties();
            loadData(order);
        }

        public void loadData(Order order)
        {
            if (DateTime.TryParse(order.OrderDate.ToString(), out DateTime orderDate))
            {
                orderDatePicker.SelectedDate = orderDate;
            }
            if (DateTime.TryParse(order.DeliverDate.ToString(), out DateTime deliverDate))
            {
                deliveryDatePicker.SelectedDate = deliverDate;
            }
            userCbox.SelectedItem = order.UserEmail;
            orderCodeTbox.Text = order.OrderCode;
            lstView.ItemsSource = order.OrderGoods.Select(o => o.GoodArticleNavigation);
            statusCbox.SelectedItem = order.Status.StatusName;
            pickupsCbox.SelectedItem = order.Pickup.displayAddress;

        }

        public void loadProperties()
        {
            pickupsCbox.ItemsSource = UpDemoContext.getContext.PickupPoints.Select(p => p.displayAddress).ToList();
            statusCbox.ItemsSource = UpDemoContext.getContext.OrderStatuses.Select(s => s.StatusName).ToList();
            userCbox.ItemsSource = UpDemoContext.getContext.Users.Select(s => s.UserMail).ToList();
            deliveryDatePicker.DisplayDateEnd = DateTime.Now.AddDays(365);

            deliveryDatePicker.DisplayDateStart = DateTime.Now;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                bool isNewOrder = currentOrder.OrderId == 0;

                if (!deliveryDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Пожалуйста, укажите дату доставки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }


                if (string.IsNullOrWhiteSpace(orderCodeTbox.Text))
                {
                    MessageBox.Show("Пожалуйста, укажите код заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (statusCbox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите статус заказа", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (pickupsCbox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите пункт выдачи", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var currUser = UpDemoContext.getContext.Users.FirstOrDefault(u => u.UserMail == userCbox.SelectedItem.ToString());
                if (currUser is null)
                {
                    MessageBox.Show("Такого пользователя не существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (isNewOrder)
                {
                    currentOrder.OrderDate = DateOnly.FromDateTime(DateTime.Now);
                }

                currentOrder.DeliverDate = DateOnly.FromDateTime(deliveryDatePicker.SelectedDate.Value);
                currentOrder.UserEmail = userCbox.SelectedItem.ToString();
                currentOrder.OrderCode = orderCodeTbox.Text;

                string statusName = statusCbox.SelectedItem.ToString();
                var status = UpDemoContext.getContext.OrderStatuses
                    .FirstOrDefault(s => s.StatusName == statusName);

                if (status == null)
                {
                    MessageBox.Show("Выбранный статус не найден в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                currentOrder.StatusId = status.StatusId;

                int pickupid = Convert.ToInt32(pickupsCbox.SelectedItem.ToString().Split(' ')[0]);
                var pickup = UpDemoContext.getContext.PickupPoints
                    .FirstOrDefault(p => p.PickupId == pickupid);

                if (pickup == null)
                {
                    MessageBox.Show("Выбранный пункт выдачи не найден в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                currentOrder.PickupId = pickup.PickupId;

                var context = UpDemoContext.getContext;

                if (isNewOrder)
                {
                    context.Orders.Add(currentOrder);
                    MessageBox.Show("Новый заказ успешно создан!", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    var existingOrder = context.Orders
                        .Include(o => o.OrderGoods)
                        .FirstOrDefault(o => o.OrderId == currentOrder.OrderId);

                    if (existingOrder == null)
                    {
                        MessageBox.Show("Заказ для редактирования не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    currentOrder.OrderDate = existingOrder.OrderDate;

                    existingOrder.DeliverDate = currentOrder.DeliverDate;
                    existingOrder.UserEmail = currentOrder.UserEmail;
                    existingOrder.OrderCode = currentOrder.OrderCode;
                    existingOrder.StatusId = currentOrder.StatusId;
                    existingOrder.PickupId = currentOrder.PickupId;


                    MessageBox.Show("Изменения успешно сохранены!", "Сохранение", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                context.SaveChanges();

                if (Application.Current.MainWindow is MainWindow main)
                {
                    main.mainFrame.NavigationService.GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при сохранении: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow main)
            {
                main.mainFrame.NavigationService.GoBack();
            }
        }
    }
}
