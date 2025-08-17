using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorTest.Models
{
    public class ElevatorLog
    {
        public int Id { get; set; }
        public int ElevatorId { get; set; }
        public int FromFloor { get; set; }
        public int ToFloor { get; set; }
        public DateTime MoveTime { get; set; }
    }
}
