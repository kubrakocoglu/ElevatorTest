using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorTest.Models
{
    public class AnalyzeLog
    {
        public int Id { get; set; }
        public int ElevatorId { get; set; }
        public int FromFloor { get; set; }
        public int TargetFloor { get; set; }
        public bool IsUp { get; set; }
        public string Decision { get; set; }
        public DateTime AnalyzeTime { get; set; }
    }
}
