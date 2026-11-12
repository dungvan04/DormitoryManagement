using DormitoryManagement.DTOs;
using DormitoryManagement.Models;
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
        private void StudentsDataGrid_SelectionChanged(
    object sender,
    SelectionChangedEventArgs e)
        {

            if (StudentsDataGrid.SelectedItem is not StudentRoomDto student)
            {
                return;
            }

            // Hiển thị thông tin cá nhân.
            StudentIdTextBox.Text = student.StudentId.ToString();
            StudentCodeTextBox.Text = student.StudentCode;
            FullNameTextBox.Text = student.FullName;


            PhoneTextBox.Text = student.Phone ?? "";
            EmailTextBox.Text = student.Email ?? "";
            ClassNameTextBox.Text = student.ClassName ?? "";
            MajorTextBox.Text = student.Major ?? "";
            GenderComboBox.SelectedIndex = student.Gender switch
            {
                "Nam" => 0,
                "Nữ" => 1,
                _ => -1
            };
            DateOfBirthPicker.SelectedDate = student.DateOfBirth.HasValue
    ? student.DateOfBirth.Value.ToDateTime(TimeOnly.MinValue)
    : null;
            AssignedDateTextBox.Text =
    student.AssignedDate?.ToString("dd/MM/yyyy") ?? "";

            IsActiveCheckBox.IsChecked = student.IsActive;


            CurrentRoomTextBox.Text = student.CurrentRoom ?? "";
            ResidenceStatusTextBox.Text = student.ResidenceStatus;

        }
        private void ClearStudentForm()
        {
            StudentsDataGrid.SelectedItem = null;


            StudentIdTextBox.Clear();
            StudentCodeTextBox.Clear();
            FullNameTextBox.Clear();


            PhoneTextBox.Clear();
            EmailTextBox.Clear();
            ClassNameTextBox.Clear();
            MajorTextBox.Clear();


            GenderComboBox.SelectedIndex = -1;


            DateOfBirthPicker.SelectedDate = null;


            IsActiveCheckBox.IsChecked = true;


            CurrentRoomTextBox.Clear();
            AssignedDateTextBox.Clear();
            ResidenceStatusTextBox.Clear();


            StudentCodeTextBox.Focus();
        }
        private void ClearStudent_Click(object sender, RoutedEventArgs e)
        {
            ClearStudentForm();
        }
        private async void InsertStudent_Click(object sender, RoutedEventArgs e)
        {
            string studentCode = StudentCodeTextBox.Text.Trim();
            string fullName = FullNameTextBox.Text.Trim();

            // Lấy giới tính từ ComboBox.
            string? gender = (GenderComboBox.SelectedItem as ComboBoxItem)
                ?.Content?.ToString();

            // Bước 2: Kiểm tra dữ liệu bắt buộc.
            if (string.IsNullOrWhiteSpace(studentCode) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show(
                    "Please enter Student Code, Full Name and Gender.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            // Bước 3: Kiểm tra đang thêm mới, không phải sửa sinh viên.
            if (StudentsDataGrid.SelectedItem != null)
            {
                MessageBox.Show(
                    "Please click Clear before inserting a new student.",
                    "Notification",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            // Bước 4: Tạo đối tượng Student từ dữ liệu người dùng nhập.
            Student student = new Student
            {
                StudentCode = studentCode,
                FullName = fullName,
                Gender = gender,

                DateOfBirth = DateOfBirthPicker.SelectedDate.HasValue
                    ? DateOnly.FromDateTime(DateOfBirthPicker.SelectedDate.Value)
                    : null,

                Phone = string.IsNullOrWhiteSpace(PhoneTextBox.Text)
                    ? null
                    : PhoneTextBox.Text.Trim(),

                Email = string.IsNullOrWhiteSpace(EmailTextBox.Text)
                    ? null
                    : EmailTextBox.Text.Trim(),

                ClassName = string.IsNullOrWhiteSpace(ClassNameTextBox.Text)
                    ? null
                    : ClassNameTextBox.Text.Trim(),

                Major = string.IsNullOrWhiteSpace(MajorTextBox.Text)
                    ? null
                    : MajorTextBox.Text.Trim(),

                IsActive = IsActiveCheckBox.IsChecked == true
            };

            try
            {
                bool success = await _studentService.AddStudentAsync(student);

                
                if (!success)
                {
                    MessageBox.Show(
                        "Student Code already exists.",
                        "Insert Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

               
                MessageBox.Show(
                    "Student inserted successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );

                
                _allStudents = await _studentService.GetStudentsWithRoomsAsync();

               
                StudentsDataGrid.ItemsSource = _allStudents;

                
                TotalStudentsText.Text = _allStudents.Count.ToString();

                AssignedStudentsText.Text = _allStudents
                    .Count(s => s.RoomId != null)
                    .ToString();

               
                ClearStudent_Click(sender, e);
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(
                    $"Error inserting student: {ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
        private async void UpdateStudent_Click(object sender, RoutedEventArgs e)
        {
          
            if (StudentsDataGrid.SelectedItem is not StudentRoomDto selectedStudent)
            {
                MessageBox.Show(
                    "Please select a student to update.",
                    "Warning",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

           
            string studentCode = StudentCodeTextBox.Text.Trim();
            string fullName = FullNameTextBox.Text.Trim();

            
            string? gender = (GenderComboBox.SelectedItem as ComboBoxItem)
                ?.Content?.ToString();

            
            if (string.IsNullOrWhiteSpace(studentCode) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(gender))
            {
                MessageBox.Show(
                    "Student Code, Full Name and Gender are required.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

           
            Student updatedStudent = new Student
            {
                StudentId = selectedStudent.StudentId,
                StudentCode = studentCode,
                FullName = fullName,
                Gender = gender,

                
                DateOfBirth = DateOfBirthPicker.SelectedDate.HasValue
                    ? DateOnly.FromDateTime(DateOfBirthPicker.SelectedDate.Value)
                    : null,

                Phone = string.IsNullOrWhiteSpace(PhoneTextBox.Text)
                    ? null
                    : PhoneTextBox.Text.Trim(),

                Email = string.IsNullOrWhiteSpace(EmailTextBox.Text)
                    ? null
                    : EmailTextBox.Text.Trim(),

                ClassName = string.IsNullOrWhiteSpace(ClassNameTextBox.Text)
                    ? null
                    : ClassNameTextBox.Text.Trim(),

                Major = string.IsNullOrWhiteSpace(MajorTextBox.Text)
                    ? null
                    : MajorTextBox.Text.Trim(),

                IsActive = IsActiveCheckBox.IsChecked == true
            };

            
            var confirmation = MessageBox.Show(
                $"Update student {selectedStudent.StudentCode}?",
                "Confirm Update",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                
                bool success = await _studentService.UpdateStudentAsync(updatedStudent);

               
                if (!success)
                {
                    MessageBox.Show(
                        "Update failed. Student not found or Student Code already exists.",
                        "Update Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                
                _allStudents = await _studentService.GetStudentsWithRoomsAsync();

                StudentsDataGrid.ItemsSource = _allStudents;

             
                TotalStudentsText.Text = _allStudents.Count.ToString();

                AssignedStudentsText.Text = _allStudents
                    .Count(s => s.RoomId != null)
                    .ToString();

                
                ClearStudent_Click(sender, e);

                
                MessageBox.Show(
                    "Student updated successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(
                    $"Error updating student: {ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private async void DeleteStudent_Click(object sender, RoutedEventArgs e)
        {
            
            if (StudentsDataGrid.SelectedItem is not StudentRoomDto selectedStudent)
            {
                MessageBox.Show(
                    "Please select a student to delete.",
                    "Warning",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

          
            MessageBoxResult confirmation = MessageBox.Show(
                $"Are you sure you want to delete student " +
                $"{selectedStudent.StudentCode} - {selectedStudent.FullName}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

          
            if (confirmation != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
               
                bool success = await _studentService
                    .DeleteStudentAsync(selectedStudent.StudentId);

                // Xử lý trường hợp không xóa được.
                // false nghĩa là không tìm thấy sinh viên
                // hoặc sinh viên đã có lịch sử phân phòng.
                if (!success)
                {
                    MessageBox.Show(
                        "Cannot delete this student. " +
                        "The student may not exist or has room assignment history.",
                        "Delete Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                //  Tải lại toàn bộ danh sách từ SQL Server.
                _allStudents = await _studentService.GetStudentsWithRoomsAsync();

                // Cập nhật danh sách trên DataGrid.
                StudentsDataGrid.ItemsSource = _allStudents;

                // Bước 6: Cập nhật hai thẻ thống kê.
                TotalStudentsText.Text = _allStudents.Count.ToString();

                AssignedStudentsText.Text = _allStudents
                    .Count(s => s.RoomId != null)
                    .ToString();

                //  Xóa thông tin trên Student Details
                // và bỏ lựa chọn hiện tại trong DataGrid.
                ClearStudent_Click(sender, e);

                //  Thông báo xóa thành công.
                MessageBox.Show(
                    "Student deleted successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(
                    $"Error deleting student: {ex.Message}",
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

    }
}
