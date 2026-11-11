using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DormitoryManagement.DTOs
{
  public  class StudentRoomDto
    {
        public int StudentId { get; set; }

        public string StudentCode { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public DateOnly? DateOfBirth { get; set; }
        public string? Phone { get; set; }

        public string? Email { get; set; }

        public string? ClassName { get; set; }

        public string? Major { get; set; }

        public bool IsActive { get; set; }

        // Thông tin ký túc xá
        public int? RoomId { get; set; }

        public string? CurrentRoom { get; set; }

        public DateOnly? AssignedDate { get; set; }

        public string ResidenceStatus { get; set; } = string.Empty;
    }
}
