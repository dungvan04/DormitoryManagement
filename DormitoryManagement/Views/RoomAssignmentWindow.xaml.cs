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
using DormitoryManagement.DTOs;
using DormitoryManagement.Services;
namespace DormitoryManagement.Views

{
    /// <summary>
    /// Interaction logic for RoomAssignmentWindow.xaml
    /// </summary>
    public partial class RoomAssignmentWindow : Window
    {
        private readonly RoomAssignmentService _roomAssignmentService= new RoomAssignmentService();
        private readonly RoomService _roomService = new RoomService();
        private readonly StudentService _studentService
        = new StudentService();
        public RoomAssignmentWindow()
        {
            InitializeComponent();
        }
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {

                var studentsWithRooms =
                await _studentService.GetStudentsWithRoomsAsync();

                // Hiển thị cả sinh viên đã có phòng và chưa có phòng.
                AssignmentsDataGrid.ItemsSource = studentsWithRooms;


                var students = await _studentService.GetAllStudentsAsync();

                
                StudentComboBox.ItemsSource = students;

                
                StudentComboBox.SelectedIndex = -1;

                
                var rooms = await _roomService.GetAllRoomsAsync();

                
                RoomComboBox.ItemsSource = rooms;
                RoomsAvailabilityDataGrid.ItemsSource = rooms;


                RoomComboBox.SelectedIndex = -1;

                
                AssignedDatePicker.SelectedDate = DateTime.Today;
                AssignmentsDataGrid.SelectedItem = null;

                // Không cho thực hiện thao tác khi chưa chọn sinh viên.
                AssignRoomButton.IsEnabled = false;
                TransferRoomButton.IsEnabled = false;
                EndAssignmentButton.IsEnabled = false;

                CurrentRoomTextBox.Text = "Unassigned";
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(
                    $"Error loading assignment data: {ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            
        }

        private async void AssignRoom_Click(object sender, RoutedEventArgs e)
        {
            
            if (StudentComboBox.SelectedValue is not int studentId)
            {
                MessageBox.Show(
                    "Please select a student.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            
            if (RoomComboBox.SelectedValue is not int roomId)
            {
                MessageBox.Show(
                    "Please select a room.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

          
            if (AssignedDatePicker.SelectedDate is not DateTime selectedDate)
            {
                MessageBox.Show(
                    "Please select an assigned date.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

           
            DateOnly assignedDate = DateOnly.FromDateTime(selectedDate);

         
            string? notes = string.IsNullOrWhiteSpace(NotesTextBox.Text)
                ? null
                : NotesTextBox.Text.Trim();

            MessageBoxResult confirmation = MessageBox.Show(
                "Are you sure you want to assign this student to the selected room?",
                "Confirm Room Assignment",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

         
            AssignRoomButton.IsEnabled = false;

            try
            {
                
                string result = await _roomAssignmentService.AssignRoomAsync(
                    studentId,
                    roomId,
                    assignedDate,
                    notes);

                
                if (result != "Success")
                {
                    MessageBox.Show(
                        result,
                        "Assignment Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }


                var studentsWithRooms =
    await _studentService.GetStudentsWithRoomsAsync();

                // Cập nhật DataGrid.
                AssignmentsDataGrid.ItemsSource = studentsWithRooms;


                var rooms = await _roomService.GetAllRoomsAsync();

                RoomComboBox.ItemsSource = rooms;

              
                StudentComboBox.SelectedIndex = -1;
                RoomComboBox.SelectedIndex = -1;
                AssignedDatePicker.SelectedDate = DateTime.Today;
                NotesTextBox.Clear();

                MessageBox.Show(
                    "Room assigned successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(
                    $"Error assigning room: {ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {

                AssignRoomButton.IsEnabled =
         AssignmentsDataGrid.SelectedItem is StudentRoomDto student
         && student.RoomId == null
         && student.IsActive;
            }
        }
        private void AssignmentsDataGrid_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
        {
            if (AssignmentsDataGrid.SelectedItem is not StudentRoomDto student)
            {
                
                StudentComboBox.SelectedIndex = -1;
                CurrentRoomTextBox.Text = "Unassigned";

                AssignRoomButton.IsEnabled = false;
                TransferRoomButton.IsEnabled = false;
                EndAssignmentButton.IsEnabled = false;

                return;
            }

           
            StudentComboBox.SelectedValue = student.StudentId;

            
            CurrentRoomTextBox.Text =
                student.CurrentRoom ?? "Unassigned";

            
            bool hasRoom = student.RoomId != null;

           
            AssignRoomButton.IsEnabled = !hasRoom && student.IsActive;

           
            TransferRoomButton.IsEnabled = hasRoom;
            EndAssignmentButton.IsEnabled = hasRoom;

            
            RoomComboBox.SelectedIndex = -1;

            
            AssignedDatePicker.SelectedDate = DateTime.Today;

            
            NotesTextBox.Clear();
        }

        private async void TransferRoom_Click(object sender, RoutedEventArgs e)
        {
            // Kiểm tra sinh viên đang có phòng.
            if (AssignmentsDataGrid.SelectedItem is not StudentRoomDto student
                || student.RoomId == null)
            {
                MessageBox.Show("Please select a student who has a room.");
                return;
            }

            // Kiểm tra phòng đích.
            if (RoomComboBox.SelectedValue is not int newRoomId)
            {
                MessageBox.Show("Please select a destination room.");
                return;
            }

            if (student.RoomId == newRoomId)
            {
                MessageBox.Show("Student is already in the selected room.");
                return;
            }

            // Kiểm tra ngày chuyển phòng.
            if (AssignedDatePicker.SelectedDate is not DateTime selectedDate)
            {
                MessageBox.Show("Please select a transfer date.");
                return;
            }

            DateOnly transferDate = DateOnly.FromDateTime(selectedDate);

            string? notes = string.IsNullOrWhiteSpace(NotesTextBox.Text)
                ? null
                : NotesTextBox.Text.Trim();

            // Xác nhận chuyển phòng.
            var confirmation = MessageBox.Show(
                $"Transfer {student.FullName} from " +
                $"{student.CurrentRoom} to the selected room?",
                "Confirm Transfer",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
                return;

            TransferRoomButton.IsEnabled = false;

            try
            {
                // Thực hiện chuyển phòng.
                string result = await _roomAssignmentService.TransferRoomAsync(
                    student.StudentId,
                    newRoomId,
                    transferDate,
                    notes);

                if (result != "Success")
                {
                    MessageBox.Show(
                        result,
                        "Transfer Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // Cập nhật danh sách sinh viên.
                var students = await _studentService.GetStudentsWithRoomsAsync();
                AssignmentsDataGrid.ItemsSource = students;

                // Cập nhật sức chứa các phòng.
                var rooms = await _roomService.GetAllRoomsAsync();
                RoomComboBox.ItemsSource = rooms;
                RoomsAvailabilityDataGrid.ItemsSource = rooms;

                // Đặt lại giao diện.
                AssignmentsDataGrid.SelectedItem = null;
                StudentComboBox.SelectedIndex = -1;
                RoomComboBox.SelectedIndex = -1;
                CurrentRoomTextBox.Text = "Unassigned";
                AssignedDatePicker.SelectedDate = DateTime.Today;
                NotesTextBox.Clear();

                MessageBox.Show(
                    "Room transferred successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error transferring room: {ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                // Khôi phục trạng thái nút theo sinh viên đang chọn.
                TransferRoomButton.IsEnabled =
                    AssignmentsDataGrid.SelectedItem is StudentRoomDto selected
                    && selected.RoomId != null;
            }
        }


    }
}
