using DormitoryManagement.Model;
using DormitoryManagement.DTOs;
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

            _allRooms = await service.GetAllRoomsAsync();

            RoomsDataGrid.ItemsSource = _allRooms;
            TotalRoomsText.Text = _allRooms.Count.ToString();
            AvailableRoomsText.Text = _allRooms.Count(r => r.Status == "Available").ToString();
            FullRoomsText.Text = _allRooms.Count(r => r.Status == "Full").ToString();
        }
        public RoomManagementWindow()
        {
            InitializeComponent();





        }

        private List<RoomOccupancyDto> _allRooms = new();
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string keyword = SearchKeyWordTextBox.Text.Trim();
            int selectedIndex = SearchFieldComboBox.SelectedIndex;

            if (selectedIndex == 0)
            {
                var filteredRooms = _allRooms
                .Where(room => room.RoomNumber.Contains(
                    keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
                RoomsDataGrid.ItemsSource = filteredRooms;
            }
            else if (selectedIndex == 1)
            {
                if (!int.TryParse(keyword, out int occupants) || occupants < 0)
                {
                    MessageBox.Show("Please enter a valid non-negative integer.");
                    return;
                }
                else
                {
                    var filteredRooms = _allRooms
            .Where(room => room.CurrentOccupants == occupants)
            .ToList();

                    RoomsDataGrid.ItemsSource = filteredRooms;
                }

            }
            else
            {
                var filteredRooms = _allRooms
                    .Where(room => string.Equals(room.Status, keyword, StringComparison.OrdinalIgnoreCase)).ToList();
                RoomsDataGrid.ItemsSource = filteredRooms;
            }
        }
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            SearchKeyWordTextBox.Clear();

            SearchFieldComboBox.SelectedIndex = 0;

            RoomsDataGrid.ItemsSource = _allRooms;
        }
    }
}
