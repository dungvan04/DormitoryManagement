using DormitoryManagement.Model;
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
using DormitoryManagement.Services;

namespace DormitoryManagement
{
    /// <summary>
    /// Interaction logic for RoomManagementWindow.xaml
    /// </summary>
    public partial class RoomManagementWindow : Window
    {
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var service = new RoomService();

            var rooms = await service.GetAllRoomsAsync();

            RoomsDataGrid.ItemsSource = rooms;
            TotalRoomsText.Text = rooms.Count.ToString();
            AvailableRoomsText.Text = rooms.Count(r => r.Status=="Available" ).ToString();
            FullRoomsText.Text = rooms.Count(r =>r.Status=="Full").ToString();
        }
        public RoomManagementWindow()
        {
            InitializeComponent();
            
           
          
          

        }
        public void AddRoom_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Addroom Succesful");
        }
    }
}
