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

namespace demokzamen
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        DBEntities db = new DBEntities();
        public AdminPage()
        {
            InitializeComponent();
            StaticObjects.dataGrid = DtGrid;
            DtGrid.ItemsSource = db.Users.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            new AddUser().ShowDialog();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            Users user = DtGrid.SelectedItem as Users;
            if(user != null)
            {
            EditUser editUser = new EditUser(user);

                editUser.ShowDialog();
            }
            else
            {
                MessageBox.Show("Не выбран пользователь");
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if(MessageBox.Show("Удалить запись?", "Удаление записи", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Users user = DtGrid.SelectedItem as Users;
                db.Users.Remove(user);
                db.SaveChanges();
                DtGrid.ItemsSource = db.Users.ToList();
            }
        }
    }
}
