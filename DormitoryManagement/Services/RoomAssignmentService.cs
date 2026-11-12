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
    public class RoomAssignmentService
    {
        
        public async Task<List<RoomAssignmentDto>> GetAllAssignmentsAsync()
        {
            
            using var context = new DormitoryDbContext();

            
            var query =
                
                from assignment in context.RoomAssignments.AsNoTracking()

                    
                join student in context.Students.AsNoTracking()
                    on assignment.StudentId equals student.StudentId

                
                join room in context.Rooms.AsNoTracking()
                    on assignment.RoomId equals room.RoomId

                
                select new RoomAssignmentDto
                {
                   
                    AssignmentId = assignment.AssignmentId,
                    StudentId = assignment.StudentId,
                    RoomId = assignment.RoomId,

                   
                    StudentCode = student.StudentCode,
                    FullName = student.FullName,

                   
                    RoomNumber = room.RoomNumber,

                   
                    AssignedDate = assignment.AssignedDate,
                    EndDate = assignment.EndDate,
                    Notes = assignment.Notes
                };

     
            return await query
                .OrderByDescending(a => a.AssignedDate)
                .ThenByDescending(a => a.AssignmentId)
                .ToListAsync();
        }

        public async Task<string> AssignRoomAsync(
            int studentId,
            int roomId,
            DateOnly assignedDate,
            string? notes)
        {
          
            using var context = new DormitoryDbContext();

            
            bool studentExists = await context.Students
                .AnyAsync(s => s.StudentId == studentId && s.IsActive);

            if (!studentExists)
            {
                return "Student not found or inactive.";
            }

           
            bool alreadyAssigned = await context.RoomAssignments
                .AnyAsync(a => a.StudentId == studentId && a.EndDate == null);

            if (alreadyAssigned)
            {
                return "Student already has an active room assignment.";
            }

           
            var room = await context.Rooms
                .FirstOrDefaultAsync(r => r.RoomId == roomId);

            if (room == null)
            {
                return "Room not found.";
            }

         
            int currentOccupants = await context.RoomAssignments
                .CountAsync(a => a.RoomId == roomId && a.EndDate == null);

            
            if (currentOccupants >= room.Capacity)
            {
                return "Room is full.";
            }

            
            RoomAssignment newAssignment = new RoomAssignment
            {
                StudentId = studentId,
                RoomId = roomId,
                AssignedDate = assignedDate,

                
                EndDate = null,

                Notes = notes
            };

            
            context.RoomAssignments.Add(newAssignment);

            
            await context.SaveChangesAsync();

            
            return "Success";
        }

        public async Task<string> TransferRoomAsync(
            int studentId,
            int newRoomId,
            DateOnly transferDate,
            string? notes)
        {
            using var context = new DormitoryDbContext();

            // Đảm bảo chuyển phòng được xử lý trong một giao dịch.
            await using var transaction =
                await context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            try
            {
                // Kiểm tra sinh viên hợp lệ.
                bool studentExists = await context.Students
                    .AnyAsync(s => s.StudentId == studentId && s.IsActive);

                if (!studentExists)
                    return "Student not found or inactive.";

                // Lấy phân phòng hiện tại.
                var currentAssignment = await context.RoomAssignments
                    .FirstOrDefaultAsync(a =>
                        a.StudentId == studentId &&
                        a.EndDate == null);

                if (currentAssignment == null)
                    return "Student does not have an active room assignment.";

                if (currentAssignment.RoomId == newRoomId)
                    return "Student is already in the selected room.";

                if (transferDate < currentAssignment.AssignedDate)
                    return "Transfer date cannot be before the original assigned date.";

                // Kiểm tra sức chứa phòng mới.
                var newRoom = await context.Rooms
                    .FirstOrDefaultAsync(r => r.RoomId == newRoomId);

                if (newRoom == null)
                    return "Destination room not found.";

                int currentOccupants = await context.RoomAssignments
                    .CountAsync(a =>
                        a.RoomId == newRoomId &&
                        a.EndDate == null);

                if (currentOccupants >= newRoom.Capacity)
                    return "Destination room is full.";

                // Kết thúc phòng cũ và thêm phòng mới.
                currentAssignment.EndDate = transferDate;

                var newAssignment = new RoomAssignment
                {
                    StudentId = studentId,
                    RoomId = newRoomId,
                    AssignedDate = transferDate,
                    EndDate = null,
                    Notes = notes
                };

                context.RoomAssignments.Add(newAssignment);

                // Lưu và xác nhận giao dịch.
                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                return "Success";
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


    }
}
