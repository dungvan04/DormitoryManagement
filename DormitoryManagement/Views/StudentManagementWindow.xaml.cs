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
namespace DormitoryManagement.Views
{
    /// <summary>
    /// Interaction logic for StudentManagementWindow.xaml
    /// </summary>
    public partial class StudentManagementWindow : Window
    {
        private readonly StudentService _studentService = new StudentService();
        
        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // TODO 1: Gọi GetStudentsWithRoomsAsync()
            var students = await _studentService.GetStudentsWithRoomsAsync();
            // để lấy danh sách sinh viên từ SQL Server.
            StudentsDataGrid.ItemsSource = students;
            // TODO 2: Gán danh sách đó
            StudentsDataGrid.ItemsSource = students;
            int totalStudents = students.Count;
            int assignedStudents = students.Count(s => s.RoomId != null);
            TotalStudentsText.Text = totalStudents.ToString();
            AssignedStudentsText.Text = assignedStudents.ToString();
        }
        public StudentManagementWindow()
        {
            InitializeComponent();
        }
        private void Search_Click(object sender, RoutedEventArgs e)
        {
            // Chúng ta sẽ viết chức năng tìm kiếm sau.
        }

        // Xử lý khi người dùng nhấn nút Reset.
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            // Chúng ta sẽ viết chức năng đặt lại bộ lọc sau.
        }
    }
}
