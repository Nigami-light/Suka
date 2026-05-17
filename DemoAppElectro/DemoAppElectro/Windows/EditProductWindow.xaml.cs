//using DemoAppElectro.Entities;
//using DemoAppElectro.DbContexts;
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
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;

namespace DemoAppElectro.Windows
{
    public partial class EditProductWindow : Window
    {
        //private Product product;

        private string? newImagePath;

        private string imagesDirectory = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
        //public EditProductWindow(Product producttt)
        //{
        //    InitializeComponent();
        //    product = producttt;

        //    LoadComboBoxes();
        //    LoadProductData();


        //}

        //private void LoadComboBoxes()
        //{
        //    using var dbContext = new ElectronicsContext();

        //    CategoryCB.ItemsSource = dbContext.Categories.ToList();
        //    ManufCB.ItemsSource = dbContext.Manufacturers.ToList();
        //    SupplierCB.ItemsSource = dbContext.Suppliers.ToList();
        //    ProdNameCB.ItemsSource = dbContext.Prodnames.ToList();
        //}

        //private void LoadProductData()
        //{
        //    IdTB.Text = product.IdProducts.ToString();
        //    DescTB.Text = product.ProductsDescription;
        //    PriceTB.Text = product.ProductsPrice.ToString();
        //    CountTB.Text = product.ProductsCount.ToString();
        //    SaleTB.Text = product.ProductsSale.ToString();
        //    CouTB.Text = "шт";

        //    CategoryCB.SelectedValuePath = "IdCategories";
        //    ManufCB.SelectedValuePath = "IdManufacturers";
        //    SupplierCB.SelectedValuePath = "IdSuppliers";
        //    ProdNameCB.SelectedValuePath = "IdProdnames";

        //    CategoryCB.SelectedValue = product.ProductsCatId;
        //    ManufCB.SelectedValue = product.ProductsManufId;
        //    SupplierCB.SelectedValue = product.ProductsSuppId;
        //    ProdNameCB.SelectedValue = product.ProductsName;

        //    Loadimage(product.ProductsImage);

        //}

        private void Loadimage(string? filename)
        {
            string imagePath = System.IO.Path.Combine(imagesDirectory, filename ?? "picture.png");

            if (!File.Exists(imagePath))
            {
                imagePath = System.IO.Path.Combine(imagesDirectory, "picture.png");
            }

            ProdImg.Source = new BitmapImage(new Uri(imagePath));
        }

        private void ChangeImageBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dial = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "Выберите изображение продукта"
            };

            if (dial.ShowDialog() != true)
                return;

            BitmapImage bitmap = new BitmapImage(new Uri(dial.FileName));

            if (bitmap.PixelWidth > 300 || bitmap.PixelHeight > 200)
            {
                MessageBox.Show("Изображение слишком большое. Максимальный размер: 300x200 пикселей.");
                return;
            }

            newImagePath = dial.FileName;
            ProdImg.Source = bitmap;
        }

        //private void SaveBtn_Click(object sender, RoutedEventArgs e)
        //{
        //    if (!decimal.TryParse(PriceTB.Text, out decimal price) || price < 0 ||
        //        !int.TryParse(CountTB.Text, out int count) || count < 0 ||
        //        !int.TryParse(SaleTB.Text, out int sale) || sale < 0)
        //    {
        //        MessageBox.Show("Некорректные числовые значения");
        //        return;
        //    }

        //    using var dbContext = new ElectronicsContext();

        //    product.ProductsPrice = price;
        //    product.ProductsCount = count;
        //    product.ProductsSale = sale;
        //    product.ProductsDescription = DescTB.Text;
        //    product.ProductsManufId = ((Manufacturer)ManufCB.SelectedItem).IdManufacturers;
        //    product.ProductsCatId = ((Category)CategoryCB.SelectedItem).IdCategories;
        //    product.ProductsSuppId = ((Supplier)SupplierCB.SelectedItem).IdSuppliers;
        //    product.ProductsName = ((Prodname)ProdNameCB.SelectedItem).IdProdnames;


        //    try
        //    {
        //        if (newImagePath != null)
        //        {
        //            if (!Directory.Exists(imagesDirectory))
        //                Directory.CreateDirectory(imagesDirectory);

        //            var selectedDir = System.IO.Path.GetDirectoryName(newImagePath);
        //            string newFileName;
        //            if (string.Equals(selectedDir?.TrimEnd(System.IO.Path.DirectorySeparatorChar), imagesDirectory.TrimEnd(System.IO.Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
        //            {
        //                newFileName = System.IO.Path.GetFileName(newImagePath);
        //            }
        //            else
        //            {
        //                var ext = System.IO.Path.GetExtension(newImagePath);
        //                newFileName = Guid.NewGuid().ToString() + ext;
        //                var dest = System.IO.Path.Combine(imagesDirectory, newFileName);
        //                File.Copy(newImagePath, dest, true);
        //            }

        //            product.ProductsImage = newFileName;
        //        }

        //        var productToUpdate = dbContext.Products.FirstOrDefault(p => p.IdProducts == product.IdProducts);
        //        if (productToUpdate != null)
        //        {
        //            productToUpdate.ProductsPrice = product.ProductsPrice;
        //            productToUpdate.ProductsCount = product.ProductsCount;
        //            productToUpdate.ProductsSale = product.ProductsSale;
        //            productToUpdate.ProductsDescription = product.ProductsDescription;
        //            productToUpdate.ProductsManufId = product.ProductsManufId;
        //            productToUpdate.ProductsCatId = product.ProductsCatId;
        //            productToUpdate.ProductsSuppId = product.ProductsSuppId;
        //            productToUpdate.ProductsName = product.ProductsName;
        //            productToUpdate.ProductsImage = product.ProductsImage;

        //            dbContext.SaveChanges();
        //            MessageBox.Show("Продукт успешно обновлен");
        //            DialogResult = true;
        //            Close();
        //        }
        //        else
        //        {
        //            MessageBox.Show("Не удалось найти продукт для обновления.");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка при сохранении продукта: {ex.Message}");
        //    }


        //}

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
