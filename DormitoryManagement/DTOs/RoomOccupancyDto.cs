using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DormitoryManagement.DTOs
{
    public class RoomOccupancyDto
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int CurrentOccupants { get; set; }
        public string Status { get; set; } = string.Empty;
        public int AvailableBeds => Capacity - CurrentOccupants;
    }
}
