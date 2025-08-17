using ElevatorTest.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorTest.Models
{
    public class ElevatorRequest
    {

        [Key] public int Id { get; set; }
        public int ElevatorId { get; set; }
        public int RequestFloor { get; set; }
        public DateTime RequestTime { get; set; }
        public bool IsAnalyzed { get; set; }
        public ElevatorDirection Direction { get; set; }   
        public RequestType RequestType { get; set; }
    }
}
