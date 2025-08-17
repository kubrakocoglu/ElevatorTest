using ElevatorTest.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ElevatorTest
{
    public class TaskService
    {
        public async Task StartElevatorMovement(ElevatorModel elevator, Action<int, bool> onFloorChange, Form1 formRef)
        {
            if (elevator.IsBusy)
                return;
            elevator.IsBusy = true;

            var jobs = ElevatorData.JobList
           .Where(j => j.ElevatorId == elevator.Id && !j.IsCompleted)
           .ToList();

            jobs = jobs
            .OrderBy(job =>
                (elevator.Direction == ElevatorDirection.Up && job.Floor >= elevator.CurrentFloor) ||
                (elevator.Direction == ElevatorDirection.Down && job.Floor <= elevator.CurrentFloor)
                    ? 0 : 1)
            .ThenBy(job => Math.Abs(job.Floor - elevator.CurrentFloor))
            .ThenBy(job => job.Time)
            .ToList();

            foreach (var job in jobs)
            {
                int targetFloor = job.Floor;
                int fromFloor = elevator.CurrentFloor;
                
                // Hedef kata kadar hareket ediyo
                while (elevator.CurrentFloor != targetFloor)
                {
                    if (elevator.CurrentFloor < targetFloor)
                        elevator.CurrentFloor++;
                    else
                        elevator.CurrentFloor--;

                    onFloorChange?.Invoke(elevator.CurrentFloor, false); 
                    await Task.Delay(2000);
                }


                onFloorChange?.Invoke(elevator.CurrentFloor, true);
                await Task.Delay(2000);


                var currentJob = ElevatorData.JobList.FirstOrDefault(j =>
                    j.ElevatorId == job.ElevatorId &&
                    j.Floor == job.Floor &&
                    !j.IsCompleted);

                if (currentJob != null)
                {
                    currentJob.IsCompleted = true;
                    formRef.UpdateJobGridView();
                    await DatabaseHelper.InsertElevatorLogAsync(elevator.Id, fromFloor, job.Floor);
                }
            }
            elevator.Direction = ElevatorDirection.Idle;
            elevator.IsBusy = false;
        }

    }
}
