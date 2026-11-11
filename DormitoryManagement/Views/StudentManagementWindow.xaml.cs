using DormitoryManagement.DTOs;
using DormitoryManagement.Services;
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
namespace DormitoryManagement.Views
{
    /// <summary>
    /// Interaction logic for StudentManagementWindow.xaml
    /// </summary>
    public partial class StudentManagementWindow : Window
    {
        private readonly StudentService _studentService = new StudentService();
        private List<StudentRoomDto> _allStudents = new();
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {

            // TODO 1: Gọi GetStudentsWithRoomsAsync()
            _allStudents = await _studentService.GetStudentsWithRoomsAsync();
            // để lấy danh sách sinh viên từ SQL Server.

            // TODO 2: Gán danh sách đó
            StudentsDataGrid.ItemsSource = _allStudents;
            int totalStudents = _allStudents.Count;
            int assignedStudents = _allStudents.Count(s => s.RoomId != null);
            TotalStudentsText.Text = totalStudents.ToString();
            AssignedStudentsText.Text = assignedStudents.ToString();
        }
        public StudentManagementWindow()
        {
            InitializeComponent();
        }
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string keyword = SearchKeywordTextBox.Text.Trim();
            int selectedIndex = SearchFieldComboBox.SelectedIndex;
            List<StudentRoomDto> result = new();

            if (selectedIndex == 0)
            {
                 result = _allStudents
    .Where(s => s.StudentCode.Contains(
        keyword,
        StringComparison.OrdinalIgnoreCase))
    .ToList();
                
            }
            else if (selectedIndex == 1)
            {
                 result = _allStudents
                        .Where(s => s.FullName.Contains(
                            keyword,
                            StringComparison.OrdinalIgnoreCase))
                        .ToList();
            }

            // Trường hợp 2: Tìm kiếm theo lớp học.
            else if (selectedIndex == 2)
            {
                 result = _allStudents
                        .Where(s => s.ClassName != null &&
                            s.ClassName.Contains(
                                keyword,
                                StringComparison.OrdinalIgnoreCase))
                        .ToList();
            }

            // Trường hợp 3: Tìm kiếm theo phòng hiện tại.
            else if (selectedIndex == 3)
            {
                 result = _allStudents
                       .Where(s => s.CurrentRoom != null &&
                           s.CurrentRoom.Contains(
                               keyword,
                               StringComparison.OrdinalIgnoreCase))
                       .ToList();
            }

            // Hiển thị danh sách đã lọc lên DataGrid.
            StudentsDataGrid.ItemsSource = result;
        }
    

        //  Reset.
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            
            SearchKeywordTextBox.Clear();

            SearchFieldComboBox.SelectedIndex = 0;

            StudentsDataGrid.ItemsSource = _allStudents;
        }
    }
}
