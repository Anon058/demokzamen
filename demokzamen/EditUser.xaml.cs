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
    /// Логика взаимодействия для EditUser.xaml
    /// </summary>
    public partial class EditUser : Window
    {
        DBEntities db = new DBEntities();
        public Users user;
        public EditUser(Users user)
        {
            this.user = user;
            InitializeComponent();
            CmbxRole.ItemsSource = db.Roless.ToList();
            CmbxRole.DisplayMemberPath = "RoleName";
            CmbxRole.SelectedValuePath = "RoleID";

            TbFullName.Text = user.FullName.Trim();
            TbLogin.Text = user.Login.Trim();
            TbPassword.Text = user.Password.Trim();
            CmbxRole.Text = db.Roless.Find(user.RoleID).RoleName;
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(string.IsNullOrEmpty(TbFullName.Text) || string.IsNullOrEmpty(TbPassword.Text) || string.IsNullOrEmpty(CmbxRole.Text))
                {
                    MessageBox.Show("Одно из полей не заполнено");
                }
                else
                {
                    Users editUser = db.Users.Find(this.user.UserID);
                    editUser.FullName = TbFullName.Text;
                    editUser.Login = TbLogin.Text;
                    editUser.Password = TbPassword.Text;
                    editUser.RoleID = Convert.ToInt32(CmbxRole.SelectedValue);
                    db.SaveChanges();
                }

                StaticObjects.dataGrid.ItemsSource = db.Users.ToList();
                this.Close();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
