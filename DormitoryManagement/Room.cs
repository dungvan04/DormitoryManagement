using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation;

namespace DormitoryManagement
{
    class Room
    {
        public string RoomNumber { get; set; }
        public int Capacity { get; set; }
        public int CurrentOccupants { get; set; }
        


        public Room(string roomNumber, int capacity, int currentOccupants)
        {
            this.RoomNumber = roomNumber;
            this.Capacity = capacity;
            this.CurrentOccupants = currentOccupants;
        }
        public string Status
        {
            get
            {
                if (CurrentOccupants >= Capacity)
                    return "Full";
                else
                {
                    return "Available";
                }
            }
        }
    }
}
