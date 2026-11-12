using DormitoryManagement.Data;
using DormitoryManagement.DTOs;
using DormitoryManagement.Models;
using DormitoryManagement.Services;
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

namespace DormitoryManagement
{
    /// <summary>
    /// Interaction logic for RoomManagementWindow.xaml
    /// </summary>
    public partial class RoomManagementWindow : Window
    {
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadRoomAsync();
        }
        private async Task LoadRoomAsync()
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
        private void RoomsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RoomsDataGrid.SelectedItem is RoomOccupancyDto room)
            {
                // Điền các Property của room
                // vào những TextBox tương ứng.
                RoomIDTextBox.Text= room.RoomId.ToString();
                RoomNumberTextBox.Text = room.RoomNumber;
                CapacityTextBox.Text=room.Capacity.ToString();
                CurrentOccupantsTextBox.Text = room.CurrentOccupants.ToString();
                StatusTextBox.Text = room.Status.ToString();
            }
        }
        private void ClearRoomForm()
        {
            RoomsDataGrid.UnselectAll();
            RoomIDTextBox.Clear();
            RoomNumberTextBox.Clear();
            CapacityTextBox.Clear();
            CurrentOccupantsTextBox.Text = "0";
            StatusTextBox.Text = "Available";
        }
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ClearRoomForm();
        }
        private async void Insert_Click(object sender, RoutedEventArgs e)
        {
            string roomNumber = RoomNumberTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                MessageBox.Show("Room number cannot be empty.");
                return;
            }
            if (!int.TryParse(CapacityTextBox.Text, out int capacity)
    || capacity <= 0)
            {
                MessageBox.Show("Capacity must be a positive integer.");
                return;
            }
            var service = new RoomService();
            try
            {
                await service.AddRoomAsync(roomNumber, capacity);
                await LoadRoomAsync();

                MessageBox.Show("Room added successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding room: {ex.Message}");
            }

        }
        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            string roomNumber = RoomNumberTextBox.Text.Trim();
            if (!int.TryParse(RoomIDTextBox.Text, out int roomId))
            {
                MessageBox.Show("Please select a room to update.");
                return;
            }
            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                MessageBox.Show("Room number cannot be empty.");
                return;
            }
            if (!int.TryParse(CapacityTextBox.Text, out int capacity)
    || capacity <= 0)
            {
                MessageBox.Show("Capacity must be a positive integer.");
                return;
            }
            var service = new RoomService();
            try
            {
                await service.UpdateRoomAsync(roomId,roomNumber,capacity);
                await LoadRoomAsync();

                MessageBox.Show("Room update successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error update room: {ex.Message}");
            }
        }
        public async void Delete_Click(object sender, RoutedEventArgs e)
        {
            //  Kiểm tra đã chọn phòng chưa

            if (RoomsDataGrid.SelectedItem is not RoomOccupancyDto selectedRoom)
            {
                MessageBox.Show("Please select a room to delete.");
                return;
            }
            // Hiển thị hộp thoại xác nhận Yes/No   
            MessageBoxResult result = MessageBox.Show(
            $"Are you sure you want to delete room {selectedRoom.RoomNumber}?",
            "Confirm Delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning
);
            //  No
            if (result != MessageBoxResult.Yes)
            {
                return;
            }
            //  Gọi RoomService.DeleteRoomAsync()
            var service = new RoomService();

            try
            {
                await service.DeleteRoomAsync(selectedRoom.RoomId);

                MessageBox.Show("Room deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting room: {ex.Message}");
                return;
            }
            //  Refresh DataGrid và Clear Form
            await LoadRoomAsync();

            ClearRoomForm();
        }

    }
}
