using DormitoryManagement.Data;
using DormitoryManagement.DTOs;
using DormitoryManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DormitoryManagement.Services
{
    public class StudentService
    {
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            using var context = new DormitoryDbContext();
            return await context.Students.AsNoTracking().OrderBy(student => student.StudentId).ToListAsync();
        }
        public async Task<List<StudentRoomDto>> GetStudentsWithRoomsAsync()
        {
          
            using var context = new DormitoryDbContext();

            // Xây dựng truy vấn LINQ kết hợp 3 bảng.
            var query =

                // Bảng chính là Students.
                // AsNoTracking(): chỉ đọc dữ liệu, không theo dõi thay đổi.
                from student in context.Students.AsNoTracking()

                    
                join assignment in context.RoomAssignments
                    .Where(a => a.EndDate == null)
                    on student.StudentId equals assignment.StudentId
                    into assignmentGroup

              
                from assignment in assignmentGroup.DefaultIfEmpty()

                   
                join room in context.Rooms
                    on (assignment != null ? (int?)assignment.RoomId : null)
                    equals (int?)room.RoomId
                    into roomGroup

                from room in roomGroup.DefaultIfEmpty()

                select new StudentRoomDto
                {
                    // Thông tin cá nhân.
                    StudentId = student.StudentId,
                    StudentCode = student.StudentCode,
                    FullName = student.FullName,
                    Gender = student.Gender,
                    DateOfBirth = student.DateOfBirth,
                    Phone = student.Phone,
                    Email = student.Email,
                    ClassName = student.ClassName,
                    Major = student.Major,
                    IsActive = student.IsActive,

                  
                    RoomId = assignment != null
                        ? (int?)assignment.RoomId
                        : null,

                   
                    CurrentRoom = room != null
                        ? room.RoomNumber
                        : null,

                    
                    AssignedDate = assignment != null
                        ? (DateOnly?)assignment.AssignedDate
                        : null,

                   
                    ResidenceStatus = assignment != null
                        ? "Staying"
                        : "Unassigned"
                };
            return await query
    .OrderBy(s => s.StudentId)
    .ToListAsync();

        }
    }
}

