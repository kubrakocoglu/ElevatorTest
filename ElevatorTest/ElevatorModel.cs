using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElevatorTest.Enums;

namespace ElevatorTest
{
    public class ElevatorModel
    {
        public int Id { get; set; }
        public int CurrentFloor { get; set; }
        public ElevatorDirection Direction { get; set; }
        public bool IsBusy { get; set; } = false;
    }
}
