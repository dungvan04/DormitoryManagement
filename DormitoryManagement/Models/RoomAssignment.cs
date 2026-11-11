using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DormitoryManagement.Models
{
  public class RoomAssignment
    {
        public int AssignmentId { get; set; }

        public int StudentId { get; set; }

        public int RoomId { get; set; }

        public DateOnly AssignedDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public string? Notes { get; set; }

    }
}
