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
using wpfka.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace wpfka.Views
{
    public partial class MainView : Page
    {
        public string Title = "Главная";
        public MainView()
        {
            InitializeComponent();
            if (Application.Current.MainWindow is MainWindow main)
            {
                if (main.currUser is not null)
                {    
                    main.exitBtn.Visibility = Visibility.Visible;
                    if (main.currUser.RoleId == 2 || main.currUser.RoleId == 3)
                    {
                        load_suppliers();
                        main.AddShoeBtn.Visibility = Visibility.Visible;
                        main.OrdersBtn.Visibility = Visibility.Visible;
                        actionPanel.Visibility = Visibility.Visible;
                    }
                }
            } 
        }

        public void load_suppliers()
        {
            var items = new List<string>()
            {
                "Все"
            };
            var itemsDb = UpDemoContext.getContext.Suppliers.Select(s => s.SupplierName).ToList();
            items.AddRange(itemsDb);
            filterCbox.ItemsSource = items;
            filterCbox.SelectedIndex = 0;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            action();
        }

        private void SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            action();
        }

        private void searchTbox_TextChanged(object sender, TextChangedEventArgs e)
        {
            action();
        }

        public void action()
        {
            // Базовый список
            List<Good> resultGoods = UpDemoContext.getContext.Goods.Include(u => u.Category)
                                                                        .Include(u => u.Manufacturer)
                                                                        .Include(u => u.Unit)
                                                                        .Include(u => u.Supplier)
                                                                        .Where(g => g.GoodStatus == 1)
                                                                        .ToList();
            // Поиск
            var query = searchTbox.Text?.Trim().ToLower();
            if (!string.IsNullOrWhiteSpace(query))
            {
                resultGoods = resultGoods.Where(g =>
                    g.GoodName.ToLower().Contains(query) ||
                    g.Supplier.SupplierName.ToLower().Contains(query)).ToList();
            }

            // Фильтрация
            if (filterCbox.SelectedIndex > 0)
            {
                resultGoods = resultGoods.Where(g => g.Supplier.SupplierName == filterCbox.SelectedItem.ToString()).ToList();
            }

            // Сортировка
            switch (sortCbox.SelectedIndex)
            {
                case 1: 
                    resultGoods = (List<Good>)resultGoods.OrderBy(g => g.GoodsActualCount).ToList();
                    break;
                case 2: 
                    resultGoods = resultGoods.OrderByDescending(g => g.GoodsActualCount).ToList();
                    break;
                default: 
                    break;
            }
            if (resultGoods.Count == 0)
            {
                notfound.Visibility = Visibility.Visible;
            }
            else if (notfound is not null)
            {
                notfound.Visibility = Visibility.Collapsed;
            }
            // Ну и датаконтекст ставим
            DataContext = resultGoods;
        }

        private void delButton_Click(object sender, RoutedEventArgs e)
        {
            // Получаем элемент меню, по которому кликнули
            if (sender is MenuItem menuItem)
            {
                // DataContext MenuItem'а — это объект Good из шаблона
                if (menuItem.DataContext is Good goodToDelete)
                {
                    // Показываем окно подтверждения
                    var result = MessageBox.Show(
                        $"Вы уверены, что хотите удалить товар «{goodToDelete.GoodName}»?\n\n" +
                        $"Артикул: {goodToDelete.GoodArticle}\n" +
                        $"Количество на складе: {goodToDelete.GoodsActualCount}",
                        "Подтверждение удаления",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning,
                        MessageBoxResult.No
                    );

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            var context = UpDemoContext.getContext;
                            goodToDelete.GoodStatus = 0;
                            context.Goods.Update(goodToDelete);
                            //context.Goods.Remove(goodToDelete);
                            context.SaveChanges();

                            action();

                            MessageBox.Show(
                                $"Товар «{goodToDelete.GoodName}» успешно удалён!",
                                "Успех",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information
                            );
                        }
                        catch (Exception ex)
                        {
                            // Любая другая ошибка
                            MessageBox.Show(
                                $"Ошибка при удалении товара: {ex.Message}",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error
                            );
                        }
                    }
                }
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow main)
            {
                if (lstView.SelectedItem != null)
                {
                    if (lstView.SelectedItem is Good good)
                    {
                        main.mainFrame.Navigate(new AddShoeView(good));
                    }
                }
            }
        }

        private void ShoeCard_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow main && main.currUser != null)
            {
                if (main.currUser.RoleId != 2 && main.currUser.RoleId != 3)
                {
                    e.Handled = true; 
                }
            }
            else
            {
                e.Handled = true;
            }
        }
    }
}
