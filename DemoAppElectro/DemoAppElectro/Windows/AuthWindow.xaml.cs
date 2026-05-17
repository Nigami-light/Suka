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
using Microsoft.EntityFrameworkCore;

namespace DemoAppElectro.Windows
{
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void GuestTb_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            CurrentUser.Id = 0;
            CurrentUser.FullName = "Гость";
            CurrentUser.Role = "Гость";
            OpenCatalog();
            MessageBox.Show("Вы вошли как гость");
        }

        private void OpenCatalog()
        {
            CatalogWindow catalogWindow = new CatalogWindow();
            catalogWindow.Show();
            this.Close();
        }


        //private void LoginBtn_Click(object sender, RoutedEventArgs e)
        //{

        //    string email = LoginTB.Text.Trim();
        //    string password = PasswTB.Password.Trim();

        //    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        //    {
        //        MessageBox.Show("Пожалуйста, заполните все поля.");
        //        return;
        //    }

        //    using (var db = new ElectronicsContext())
        //    {
        //        var user = db.Users
        //            .Include(u => u.UsersRole)
        //            .FirstOrDefault(u => u.UsersEmail == email && u.UsersPassword == password);
        //        if (user != null)
        //        {
        //            CurrentUser.Id = user.IdUsers;
        //            CurrentUser.FullName = $"{user.UsersLastName} {user.UsersFirstName} {user.UsersMiddleName}";
        //            CurrentUser.Role = user.UsersRole.UserrolesName;
        //            OpenCatalog();
        //            MessageBox.Show($"Вы вошли как {CurrentUser.FullName} ({CurrentUser.Role})");
        //        }
        //        else
        //        {
        //            MessageBox.Show("Неверный email или пароль.");
        //        }
        //    }
        //}
    }
}
