using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DormitoryManagement.DTOs
{
    
    public class RoomAssignmentDto
    {
      
        public int AssignmentId { get; set; }

        
        public int StudentId { get; set; }

       
        public string StudentCode { get; set; } = string.Empty;

       
        public string FullName { get; set; } = string.Empty;

      
        public int RoomId { get; set; }

      
        public string RoomNumber { get; set; } = string.Empty;

       
        public DateOnly AssignedDate { get; set; }

       
        public DateOnly? EndDate { get; set; }

        
        public string? Notes { get; set; }
    }
}

