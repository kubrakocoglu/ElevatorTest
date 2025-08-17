namespace ElevatorTest;

public class ElevatorJobModel
{
  public int JobOrder { get; set; }
  public int ElevatorId { get; set; }
  public int Floor { get; set; }
  public DateTime Time { get; set; }
  public bool IsCompleted { get; set; }

}
