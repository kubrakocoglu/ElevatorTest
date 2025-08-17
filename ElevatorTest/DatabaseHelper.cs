using ElevatorTest.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevatorTest
{
    public class DatabaseHelper
    {
        private static string connectionString = @"Data Source = C:\Users\kocog\OneDrive\Masaüstü\ElevatorTest\ElevatorTest\ElevatorTest\bin\Debug\elevator.db; Version = 3;";
        public static async Task InsertElevatorLogAsync(int elevatorId, int fromFloor, int toFloor)
        {
            using (var context = new ElevatorDbContext())
            {
                var log = new ElevatorLog
                {
                    ElevatorId = elevatorId,
                    FromFloor = fromFloor,
                    ToFloor = toFloor,
                    MoveTime = DateTime.Now
                };

                context.ElevatorLogs.Add(log);
                await context.SaveChangesAsync();
            }
        }
        public static async Task InsertElevatorRequestAsync(ElevatorRequest request)
        {
            using var db = new ElevatorDbContext();

            db.ElevatorRequests.Add(request);
            await db.SaveChangesAsync();
        }


        public static async Task InsertAnalyzeLogAsync(int elevatorId, int fromFloor, int targetFloor, bool isUp, string decision)
        {
            using var db = new ElevatorDbContext();

            var log = new AnalyzeLog
            {
                ElevatorId = elevatorId,
                FromFloor = fromFloor,
                TargetFloor = targetFloor,
                IsUp = isUp,
                Decision = decision,
                AnalyzeTime = DateTime.Now
            };

            db.AnalyzeLog.Add(log);
            await db.SaveChangesAsync();
        }
    }
}
