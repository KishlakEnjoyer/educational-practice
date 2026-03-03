using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using wpfka.Models;

namespace wpfka.Views
{
    public partial class AddShoeView : Page
    {
        private string _selectedImagePath;
        public Good CurrentGood { get; set; }

        public string Title = "Добавление/редактирование товара";

        public AddShoeView()
        {
            InitializeComponent();
            headerText.Text = "Добавление нового товара";
        }

        public AddShoeView(Good good)
        {
            InitializeComponent();
            CurrentGood = good;
            headerText.Text = "Редактирование товара";
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadReferenceData();
            if (CurrentGood != null)
            {
                FillFormWithData(CurrentGood);
            }
        }

        private void LoadReferenceData()
        {
            categoryCbox.ItemsSource = UpDemoContext.getContext.Categories.ToList();
            manufacturerCbox.ItemsSource = UpDemoContext.getContext.Manufacturers.ToList();
            supplierCbox.ItemsSource = UpDemoContext.getContext.Suppliers.ToList();
            unitCbox.ItemsSource = UpDemoContext.getContext.Units.ToList();
        }

        private void FillFormWithData(Good good)
        {
            articleTbox.Text = good.GoodArticle;
            nameTbox.Text = good.GoodName;
            discountTbox.Text = good.GoodDiscount.ToString();
            countTbox.Text = good.GoodsActualCount.ToString();
            descriptionTbox.Text = good.GoodDescription;
            _selectedImagePath = good.GoodImage;

            if (!string.IsNullOrEmpty(good.GoodImage) && File.Exists(good.GoodImage))
            {
                previewImage.Source = new BitmapImage(new Uri(good.GoodImage));
            }

            categoryCbox.SelectedValue = good.CategoryId;
            manufacturerCbox.SelectedValue = good.ManufacturerId;
            supplierCbox.SelectedValue = good.SupplierId;
            unitCbox.SelectedValue = good.UnitId;
            priceTbox.Text = good.GoodPrice.ToString();

        }

        private void SelectImageBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg;*.gif;*.bmp)|*.png;*.jpeg;*.jpg;*.gif;*.bmp|All files (*.*)|*.*",
                Title = "Выберите изображение товара"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedImagePath = dialog.FileName;
                previewImage.Source = new BitmapImage(new Uri(_selectedImagePath));
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(articleTbox.Text) || articleTbox.Text.Length > 6)
            {
                MessageBox.Show("Артикул обязателен и не должен превышать 6 символов", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(nameTbox.Text))
            {
                MessageBox.Show("Название товара обязательно", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(priceTbox.Text, out var price) || price <= 0)
            {
                MessageBox.Show("Укажите корректную цену", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(discountTbox.Text, out var disc) || disc < 0 || disc > 99)
            {
                MessageBox.Show("Укажите корректную скидку от 1 до 99", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(countTbox.Text, out var cont) || cont <= 0)
            {
                MessageBox.Show("Укажите корректное колво товара", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var good = CurrentGood ?? new Good();

                good.GoodArticle = articleTbox.Text;
                good.GoodName = nameTbox.Text;
                good.GoodPrice = float.Parse(priceTbox.Text);
                good.GoodDiscount = int.Parse(discountTbox.Text);
                good.GoodsActualCount = int.Parse(countTbox.Text);
                good.GoodDescription = descriptionTbox.Text;
                good.GoodImage = _selectedImagePath;

                good.CategoryId = (int)categoryCbox.SelectedValue;
                good.ManufacturerId = (int)manufacturerCbox.SelectedValue;
                good.SupplierId = (int)supplierCbox.SelectedValue;
                good.UnitId = (int)unitCbox.SelectedValue;

                if (CurrentGood == null)
                {
                    UpDemoContext.getContext.Goods.Add(good);
                }

                UpDemoContext.getContext.SaveChanges();
                MessageBox.Show($"Товар {(CurrentGood == null ? "добавлен" : "обновлён")} успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            GoBack();
        }

        private void GoBack()
        {
            if (NavigationService?.CanGoBack == true)
                NavigationService.GoBack();
            else if (Application.Current.MainWindow is MainWindow mainWindow)
                mainWindow.mainFrame.Navigate(new MainView());
        }
    }
}