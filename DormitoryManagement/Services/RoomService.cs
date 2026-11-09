using DormitoryManagement.Data;
using DormitoryManagement.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DormitoryManagement.Model;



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
    }
}
