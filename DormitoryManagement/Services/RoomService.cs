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
            var newRoom = new Room
            {
                RoomNumber = roomNumber,
                Capacity = capacity
            };
            context.Rooms.Add(newRoom);

            await context.SaveChangesAsync();
        }
    }
}
