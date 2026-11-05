using DormitoryManagement.Data;
using DormitoryManagement.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
