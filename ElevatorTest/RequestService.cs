using Microsoft.EntityFrameworkCore;
using System.Data.Entity.Infrastructure;
using System.Reflection;
using System.Windows.Forms;
using ElevatorTest.Models;
using System.Data.Entity;
namespace ElevatorTest;

public class RequestService
{
    public event Action OnRequestCompleted;
    
    public async Task ButtonRequest(ElevatorRequest request)
    {
		try
		{
            ElevatorData.RequestList.Add(request);
            
            using var db = new ElevatorDbContext();
            await db.Database.MigrateAsync();
            await db.Set<ElevatorRequest>().AddAsync(request);

            await db.SaveChangesAsync();

            
            ElevatorJobModel job = new()
            {
                ElevatorId = request.ElevatorId,
                Floor = request.RequestFloor,
                Time = request.RequestTime,
                JobOrder = ElevatorData.JobList.Count + 1,
                IsCompleted = false
            };

            ElevatorData.JobList.Add(job);
            //}
            
            OnRequestCompleted.Invoke();
        }
		catch (Exception ex)
		{
            // TODO: logla kullanıcıya göster
            MessageBox.Show("İstek kaydedilirken hata: " + ex.Message);
        }
  
  
    }
}
