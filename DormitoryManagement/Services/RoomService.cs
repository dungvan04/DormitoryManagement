using DormitoryManagement.Data;
using DormitoryManagement.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagement.Models;



namespace DormitoryManagement.Services
{
    public class RoomService
    {
        public async Task<List<RoomOccupancyDto>> GetAllRoomsAsync()
        {
            using var context = new DormitoryDbContext();

            return await context.RoomOccupancies
                .AsNoTracking()
                .OrderBy(room => room.RoomId)
                .ToListAsync();
        }
        //AddRoom
        public async Task AddRoomAsync(string roomNumber, int capacity)
        {
            using var context = new DormitoryDbContext();
            bool exists = await context.Rooms.AnyAsync(
    room => room.RoomNumber == roomNumber);
            if (exists)
            {
                throw new InvalidOperationException("Room number already exists.");
            }
            var newRoom = new Room
            {
                RoomNumber = roomNumber,
                Capacity = capacity
            };
            context.Rooms.Add(newRoom);

            await context.SaveChangesAsync();
        }
        //Update
        public async Task UpdateRoomAsync(int roomId, string roomNumber, int capacity)
        {
            using var context = new DormitoryDbContext();
            bool exists = await context.Rooms.AnyAsync(
    room => room.RoomNumber == roomNumber && room.RoomId != roomId);
            if (exists)
            {
                throw new InvalidOperationException("Room Number already exits");
            }
            var room = await context.Rooms
    .FirstOrDefaultAsync(r => r.RoomId == roomId);
            if (room == null)
            {
                throw new InvalidOperationException("Room not found.");
            }
            
            var occupancy = await context.RoomOccupancies
    .AsNoTracking()
    .FirstOrDefaultAsync(r => r.RoomId == roomId);
            if (occupancy != null && capacity < occupancy.CurrentOccupants)
            {
                throw new InvalidOperationException(
                    "Capacity cannot be less than current occupants."
                );
            }
            if (capacity <= 0)
            {
                throw new InvalidOperationException(
                    "Capacity must be greater than zero."
                );
            }
            room.RoomNumber = roomNumber;
            room.Capacity = capacity;
            await context.SaveChangesAsync();

        }
        //DeleteRoom
        public async Task DeleteRoomAsync(int roomId)
        {
            using var context = new DormitoryDbContext();

            // Bước 1: Tìm phòng bằng RoomId
            var room = await context.Rooms
   .FirstOrDefaultAsync(r => r.RoomId == roomId);


            // Bước 2: Kiểm tra phòng có tồn tại
            if (room==null) {

                throw new InvalidOperationException("Room not found");
            }


            // Kiểm tra RoomAssignments bằng AnyAsync()
            bool hasAssignments = await context.RoomAssignments.AnyAsync(a=>a.RoomId==roomId);
            if (hasAssignments)
            {
                throw new InvalidOperationException("Cannot delete a room with assignment history.");
            }

            //  Nếu có phân phòng, throw InvalidOperationException

            // Bước 5: Nếu không có, Remove(room)
            context.Rooms.Remove(room);

            await context.SaveChangesAsync();
            // Bước 6: SaveChangesAsync()
        }
    }
}

