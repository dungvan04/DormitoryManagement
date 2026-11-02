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

namespace DormitoryManagement
{
    /// <summary>
    /// Interaction logic for RoomManagementWindow.xaml
    /// </summary>
    public partial class RoomManagementWindow : Window
    {
        public RoomManagementWindow()
        {
            InitializeComponent();
            List<Room>rooms = new List<Room>();
            Room room1 = new Room("A101",4,2);
            Room room2 = new Room("A102", 4, 4);
            Room room3 = new Room("B201", 6, 3);
            rooms.Add(room1);
            rooms.Add(room2);
            rooms.Add(room3);
            RoomsDataGrid.ItemsSource = rooms;

        }
        public void AddRoom_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Addroom Succesful");
        }
    }
}
