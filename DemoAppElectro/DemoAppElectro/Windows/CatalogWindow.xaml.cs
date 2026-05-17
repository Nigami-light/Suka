//using DemoAppElectro.DbContexts;
//using DemoAppElectro.Entities;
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
using System.Windows.Shapes;

namespace DemoAppElectro.Windows
{
    public partial class CatalogWindow : Window
    {
        public CatalogWindow()
        {
            InitializeComponent();

            UserNameTB.Text = CurrentUser.FullName;
            ConfigInfo();
            //LoadSuppliers();
            //LoadProductsData();

        }

        private void ConfigInfo()
        {
            AdminPanel.Visibility = CurrentUser.Role == "Администратор" ? Visibility.Visible : Visibility.Collapsed;
            SortGrid.Visibility = CurrentUser.Role == "Менеджер" || CurrentUser.Role == "Администратор" ? Visibility.Visible : Visibility.Collapsed;
        }

        //private void LoadSuppliers()
        //{
        //    try
        //    {
        //        using var dbContext = new ElectronicsContext();

        //        var suppliers = dbContext.Suppliers.ToList();

        //        suppliers.Insert(0, new Supplier
        //        {
        //            IdSuppliers = 0,
        //            SuppliersNamel = "Все поставщики"
        //        });

        //        SupplierCB.ItemsSource = suppliers;
        //        SupplierCB.DisplayMemberPath = "SuppliersNamel";
        //        SupplierCB.SelectedValuePath = "IdSuppliers";
        //        SupplierCB.SelectedIndex = 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}

        //private void LoadProductsData()
        //{
        //    if (prodList == null || SupplierCB == null || SortCB == null || SearchTB == null)
        //        return;

        //    try
        //    {
        //        using var dbContext = new ElectronicsContext();

        //        var query = dbContext.Products
        //            .Include(p => p.ProductsCat)
        //            .Include(p => p.ProductsManuf)
        //            .Include(p => p.ProductsSupp)
        //            .Include(p => p.ProductsNameNavigation)
        //            .AsQueryable();

        //        if (!string.IsNullOrWhiteSpace(SearchTB.Text))
        //        {
        //            string text = SearchTB.Text.ToLower();

        //            query = query.Where(p =>
        //                p.ProductsDescription.ToLower().Contains(text) ||
        //                p.ProductsCat.CategoriesName.ToLower().Contains(text) ||
        //                p.ProductsManuf.ManufacturersName.ToLower().Contains(text) ||
        //                p.ProductsSupp.SuppliersNamel.ToLower().Contains(text) ||
        //                p.ProductsNameNavigation.ProdnamesName.ToLower().Contains(text));
        //        }

        //        if (SupplierCB.SelectedValue is int supplierId && supplierId > 0)
        //        {
        //            query = query.Where(p => p.ProductsSuppId == supplierId);
        //        }

        //        if (SortCB.SelectedIndex == 1)
        //        {
        //            query = query.OrderBy(p => p.ProductsCount);

        //        }
        //        else if (SortCB.SelectedIndex == 2)
        //        {
        //            query = query.OrderByDescending(p => p.ProductsCount);
        //        }
        //        prodList.ItemsSource = query.ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Ошибка загрузки продуктов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        //    }
        //}
        private void exitBtn_Click(object sender, RoutedEventArgs e)
        {
            AuthWindow authWindow = new AuthWindow();
            authWindow.Show();
            this.Close();
        }
        //private void SupplierCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    LoadProductsData();
        //}

        //private void SortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    LoadProductsData();
        //}
        //private void SearchTB_TextChanged(object sender, TextChangedEventArgs e)
        //{
        //    LoadProductsData();
        //}

        //private void AddProdBtn_Click(object sender, RoutedEventArgs e)
        //{
        //    AddProductWindow addProductWindow = new AddProductWindow();

        //    addProductWindow.ShowDialog();

        //    if (addProductWindow.DialogResult == true)
        //    {
        //        LoadProductsData();
        //    }
        //}

        //private void EditProdBtn_Click(object sender, RoutedEventArgs e)
        //{
        //    if (prodList.SelectedItem is not Product product)
        //    {
        //        MessageBox.Show("Выберите продукт для редактирования.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        //        return;
        //    }

        //    EditProductWindow wind = new EditProductWindow(product);
        //    wind.ShowDialog();
        //    if (wind.DialogResult == true)
        //    {
        //        LoadProductsData();
        //    }
        //}

        //private void DelProdBtn_Click(object sender, RoutedEventArgs e)
        //{
        //    if (prodList.SelectedItem is not Product product)
        //    {
        //        MessageBox.Show(
        //            "Выберите товар для удаления",
        //            "Ошибка",
        //            MessageBoxButton.OK,
        //            MessageBoxImage.Warning);
        //        return;
        //    }

        //    try
        //    {
        //        using var dbContext = new ElectronicsContext();

        //        bool isInOrders = dbContext.Prodorders.Any(p => p.ProdOrdersProdId == product.IdProducts);

        //        if (isInOrders)
        //        {
        //            MessageBox.Show(
        //                "Этот товар присутствует в заказах и не может быть удалён.",
        //                "Ошибка удаления",
        //                MessageBoxButton.OK,
        //                MessageBoxImage.Warning);
        //            return;
        //        }

        //        var result = MessageBox.Show(   // НАЧАЛО
        //            "Удалить выбранный товар?",
        //            "Подтверждение",
        //            MessageBoxButton.YesNo,        // ЭТОТ БЛОК ЯВЛЯЕТСЯ НЕОБЯЗАТЕЛЬНЫМ
        //            MessageBoxImage.Question);

        //        if (result != MessageBoxResult.Yes)
        //            return;                         // КОНЕЦ

        //        var prod = dbContext.Products.Find(product.IdProducts);
        //        dbContext.Products.Remove(prod);
        //        dbContext.SaveChanges();

        //        LoadProductsData();

        //        MessageBox.Show(
        //            "Товар удалён",
        //            "Успех",
        //            MessageBoxButton.OK,
        //            MessageBoxImage.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(
        //            "Ошибка удаления:\n" + ex.Message,
        //            "Ошибка",
        //            MessageBoxButton.OK,
        //            MessageBoxImage.Error);
        //    }

        //}




    }
}
