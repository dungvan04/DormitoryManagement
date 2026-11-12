using System.Text;
using System.Windows;
using DormitoryManagement.Views;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DormitoryManagement
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }
        private void ManageRooms_Click(object sender, RoutedEventArgs e)
        {
            RoomManagementWindow roomWindow = new RoomManagementWindow();

            roomWindow.Show();
        }
        private void StudentManagement_Click(object sender, RoutedEventArgs e)
        {
            StudentManagementWindow studentwindow = new StudentManagementWindow();
            studentwindow.Show();

        }
        private void RoomAssignment_Click(object sender, RoutedEventArgs e)
        {
            RoomAssignmentWindow roomassignmentwindow = new RoomAssignmentWindow();
            roomassignmentwindow.Show();

        }
    }
}