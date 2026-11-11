using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace DormitoryManagement.Models
{
    public class Room
    {
        public int RoomId {  get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
   



        public Room() { }
      
    }
}
