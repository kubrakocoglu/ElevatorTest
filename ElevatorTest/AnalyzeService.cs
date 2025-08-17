using ElevatorTest.Enums;
using ElevatorTest.Models;
namespace ElevatorTest;

public class AnalyzeService
{
  public event Action OnAnalyzeStarted;
  public event Action OnAnalyzeCompleted;
  public event Action<string> OnAnalyzeError;
  public event Action<ElevatorModel> OnNewJobAssigned;

    public async Task AnalyzeRequests()
    {
        try
        {
            while (true)
            {
                try
                {
                    if (ElevatorData.JobList == null)
                        ElevatorData.JobList = new List<ElevatorJobModel>();

                    OnAnalyzeStarted?.Invoke();
                    await Task.Delay(100);

                    List<ElevatorRequest> currentRequestList = ElevatorData.RequestList.ToList();
                    

                    foreach (var item in currentRequestList)
                    {
                        if (!item.IsAnalyzed)
                        {
                            await Task.Delay(1000);

                            var elevator = ElevatorData.ElevatorList.FirstOrDefault(e => e.Id == item.ElevatorId);
                            if (elevator == null) continue;

                            int currentFloor = elevator.CurrentFloor;
                            ElevatorDirection direction = elevator.Direction;
                            bool isUpRequest = item.RequestFloor > currentFloor;
                            bool uygunYon = false;

                            // Yön kararı
                            if (direction == ElevatorDirection.Idle)
                            {
                                elevator.Direction = isUpRequest ? ElevatorDirection.Up : ElevatorDirection.Down;
                                uygunYon = true;
                            }
                            else if (direction == ElevatorDirection.Up && item.RequestFloor > currentFloor)
                            {
                                uygunYon = true;
                            }
                            else if (direction == ElevatorDirection.Down && item.RequestFloor < currentFloor)
                            {
                                uygunYon = true;
                            }


                            DatabaseHelper.InsertAnalyzeLogAsync(
                                elevator.Id,
                                elevator.CurrentFloor,
                                item.RequestFloor,
                                isUpRequest,
                                uygunYon ? "Kabul edildi" : "Reddedildi"
                            );


                            if (uygunYon)
                            {
                                bool yeniGorevEklendi = false;
                                bool alreadyAdded = ElevatorData.JobList.Any(t =>
                                    t.ElevatorId == item.ElevatorId &&
                                    t.Floor == item.RequestFloor &&
                                    !t.IsCompleted);
                                

                                if (!alreadyAdded)
                                {
                                    ElevatorData.JobList.Add(new ElevatorJobModel
                                    {
                                        ElevatorId = item.ElevatorId,
                                        Floor = item.RequestFloor,
                                        JobOrder = ElevatorData.JobList.Count + 1,
                                        Time = DateTime.Now,
                                        IsCompleted = false
                                    });
                                    if (!elevator.IsBusy)
                                        OnNewJobAssigned?.Invoke(elevator);
                                    yeniGorevEklendi = true;
                                }

                                
                                if (yeniGorevEklendi && !elevator.IsBusy)
                                {
                                    OnNewJobAssigned?.Invoke(elevator);
                                }
                                item.IsAnalyzed = true;
                            }
                        }

                    }

                foreach (var elevator in ElevatorData.ElevatorList)
                {
                    if (!elevator.IsBusy &&
                        ElevatorData.JobList.Any(j => j.ElevatorId == elevator.Id && !j.IsCompleted))
                    {
                        OnNewJobAssigned?.Invoke(elevator);
                    }
                }
                OnAnalyzeCompleted?.Invoke();
                }
                catch (Exception innerEx)
                {
                    MessageBox.Show("İç döngü hatası:\n" + innerEx.Message);
                }
                await Task.Delay(100);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Hata oluştu:\n" + ex.Message + "\n\nStackTrace:\n" + ex.StackTrace, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
