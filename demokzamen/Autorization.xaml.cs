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

namespace demokzamen
{
    /// <summary>
    /// Логика взаимодействия для Autorization.xaml
    /// </summary>
    public partial class Autorization : Window
    {
        DBEntities db = new DBEntities();
        public Autorization()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbLogin.Text))
            {
                MessageBox.Show("Введите логин");
                TbLogin.Focus();
            }
            else if (string.IsNullOrEmpty(TbPassword.Text))
            {
                MessageBox.Show("Введите пароль");
                TbLogin.Focus();
            }
            else
            {
                Users user = db.Users.Where(u => u.Login == TbLogin.Text).FirstOrDefault();
                if(user == null)
                {
                    MessageBox.Show("Такого пользователя нет");
                    return;
                }
                if(user.Password.Trim() == TbPassword.Text.Trim())
                {
                    StaticObjects.users = user;
                    MessageBox.Show("Вы успешно авторизовались");


                   if(StaticObjects.users.RoleID == 1)
                    {
                        StaticObjects.desktopFrame.Navigate(new AdminPage());
                        this.Close();
                    }
                   else if(StaticObjects.users.RoleID == 2)
                    {
                        StaticObjects.desktopFrame.Navigate(new ManagerPage());
                        this.Close();
                    }
                   else if(StaticObjects.users.RoleID == 3)
                    {
                        StaticObjects.desktopFrame.Navigate(new ShoesPage());
                        this.Close();
                    }
                }
            }
        }
    }
}
