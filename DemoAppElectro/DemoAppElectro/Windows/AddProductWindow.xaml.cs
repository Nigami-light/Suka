//using DemoAppElectro.DbContexts;
//using DemoAppElectro.Entities;
using Microsoft.Win32;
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
using System.Windows.Shapes;
using System.IO;

namespace DemoAppElectro.Windows
{
    public partial class AddProductWindow : Window
    {
        private string imagePath = null;
        private string imagesDirectory = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
        public AddProductWindow()
        {
            InitializeComponent();
            //LoadComboBoxes();
            LoadDefaultImage();
            CouTB.Text = "шт.";
        }

        //private void LoadComboBoxes()
        //{
        //    using var dbContext = new ElectronicsContext();

        //    ProdNameCB.ItemsSource = dbContext.Prodnames.ToList();

        //    CategoryCB.ItemsSource = dbContext.Categories.ToList();

        //    ManufCB.ItemsSource = dbContext.Manufacturers.ToList();

        //    SupplierCB.ItemsSource = dbContext.Suppliers.ToList();
        //}

        private void LoadDefaultImage()
        {
            string imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "picture.png");

            if (File.Exists(imagePath))
            {
                ProdImg.Source = new BitmapImage(new Uri(imagePath));
            }
            else
            {
                MessageBox.Show("Файл изображения по умолчанию не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChangeImageBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dilalog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg, *.jpeg, *.png) | *.jpg; *.jpeg; *.png"
            };

            if (dilalog.ShowDialog() == true)
            {
                BitmapImage bitmap = new BitmapImage(new Uri(dilalog.FileName));

                if (bitmap.PixelWidth > 300 || bitmap.PixelHeight > 200)
                {
                    MessageBox.Show("Выберите изображение с разрешением не более 300x200 пикселей.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                imagePath = dilalog.FileName;
                ProdImg.Source = bitmap;

            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ProdNameCB.SelectedItem == null || CategoryCB.SelectedItem == null || ManufCB.SelectedItem == null || SupplierCB.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            if (!decimal.TryParse(PriceTB.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            if (!int.TryParse(CountTB.Text, out int count) || count < 0)
            {
                MessageBox.Show("Введите корректное количество");
                return;
            }

            if (!int.TryParse(SaleTB.Text, out int sale) || sale < 0)
            {
                MessageBox.Show("Введите корректную скидку");
                return;
            }

            string imageFile = null;

            if (imagePath != null)
            {
                if (!Directory.Exists(imagesDirectory))
                    Directory.CreateDirectory(imagesDirectory);

                var selectedDir = System.IO.Path.GetDirectoryName(imagePath);
                if (string.Equals(selectedDir?.TrimEnd(System.IO.Path.DirectorySeparatorChar), imagesDirectory.TrimEnd(System.IO.Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
                {
                    imageFile = System.IO.Path.GetFileName(imagePath);
                }
                else
                {
                    var ext = System.IO.Path.GetExtension(imagePath);
                    imageFile = Guid.NewGuid().ToString() + ext;
                    var dest = System.IO.Path.Combine(imagesDirectory, imageFile);
                    File.Copy(imagePath, dest, true);
                }
            }

            //using var dbContext = new ElectronicsContext();
            //try
            //{
            //    Product product = new Product
            //    {
            //        ProductsArticle = Guid.NewGuid().ToString(),
            //        ProductsName = ((Prodname)ProdNameCB.SelectedItem as Prodname).IdProdnames,
            //        ProductsPrice = price,
            //        ProductsSale = sale,
            //        ProductsCount = count,
            //        ProductsDescription = DescTB.Text,
            //        ProductsImage = imageFile,
            //        ProductsManufId = ((Manufacturer)ManufCB.SelectedItem as Manufacturer).IdManufacturers,
            //        ProductsCatId = ((Category)CategoryCB.SelectedItem as Category).IdCategories,
            //        ProductsSuppId = ((Supplier)SupplierCB.SelectedItem as Supplier).IdSuppliers
            //    };

            //    dbContext.Products.Add(product);
            //    dbContext.SaveChanges();
            //    MessageBox.Show("Продукт успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);


            //    DialogResult = true;
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Ошибка при сохранении продукта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            //    DialogResult = false;
            //}
            this.Close();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }
    }
}
