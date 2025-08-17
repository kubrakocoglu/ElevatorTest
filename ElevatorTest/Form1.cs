using System.Diagnostics;
using System.Threading.Tasks;
using ElevatorTest.Enums;
using ElevatorTest.Models;
namespace ElevatorTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            CheckForIllegalCrossThreadCalls = false;
            InitializeComponent();
            gvSortedRequests.AutoGenerateColumns = true;
        }

        int testFloor = 3;

        RequestService requestService = new();
        AnalyzeService analyzeService = new();

        Random random = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            Form_Init();
        }

        private async Task Form_Init()
        {
            lastFloor = 1; 

            ElevatorData.RequestList = new List<ElevatorRequest>();
            ElevatorData.JobList = new List<ElevatorJobModel>();

            ElevatorData.ElevatorList = new List<ElevatorModel>
    {
            new ElevatorModel
            {
                Id = 1,
                CurrentFloor = 0,
                Direction = ElevatorDirection.Idle
            }
            };

            requestService.OnRequestCompleted += RequestService_OnRequestCompleted;
            analyzeService.OnAnalyzeStarted += AnalyzeService_OnAnalyzeStarted;
            analyzeService.OnAnalyzeCompleted += AnalyzeService_OnAnalyzeCompleted;
            analyzeService.OnAnalyzeError += AnalyzeService_OnAnalyzeError;
            analyzeService.OnNewJobAssigned += HandleNewJobAssigned;

            btnUp1.Click += FloorCall_Click;
            btnDown2.Click += FloorCall_Click;
            btnUp2.Click += FloorCall_Click;
            btnDown3.Click += FloorCall_Click;
            btnUp3.Click += FloorCall_Click;
            btnDown4.Click += FloorCall_Click;


            this.Show();

            Task.Run(() => analyzeService.AnalyzeRequests());
        }
        private void AnalyzeService_OnAnalyzeError(string obj)
        {
            MessageBox.Show("Arýza");
            restart();
        }
        async void restart()
        { await Task.Run(() => analyzeService.AnalyzeRequests()); }
        private void AnalyzeService_OnAnalyzeCompleted()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(AnalyzeService_OnAnalyzeCompleted));
                return;
            }

            pbJob.BackColor = Color.Aqua;

            if (ElevatorData.JobList != null && ElevatorData.JobList.Any())
            {
                gvJob.DataSource = ElevatorData.JobList
                    .OrderByDescending(o => o.Time)
                    .ToList();
            }

            if (ElevatorData.RequestList != null && ElevatorData.RequestList.Any())
            {
                gvRequest.DataSource = ElevatorData.RequestList
                    .OrderByDescending(o => o.RequestTime)
                    .ToList();
            }
        }

        private void AnalyzeService_OnAnalyzeStarted()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(AnalyzeService_OnAnalyzeStarted));
                return;
            }

            pbJob.BackColor = Color.Yellow;
        }

        private void RequestService_OnRequestCompleted()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(RequestService_OnRequestCompleted));
                return;
            }


            gvRequest.DataSource = ElevatorData.RequestList.OrderByDescending(o => o.RequestTime).ToList();
            UpdateSortedRequestGrid();
            var elevator = ElevatorData.ElevatorList.FirstOrDefault(e => e.Id == 1);
            if (elevator != null && elevator.Direction == ElevatorDirection.Idle)
            {
                var taskService = new TaskService();
                _ = taskService.StartElevatorMovement(elevator, async (f, d) => await UpdateFloorLabel(f, d), this); // Fire and forget
            }
        }

        async void MakeRequest(ElevatorRequest elevatorRequestModel)
        {
            await requestService.ButtonRequest(elevatorRequestModel);
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            ElevatorRequest elevatorRequestModel = new()
            {
                ElevatorId = 1,
                RequestFloor = random.Next(0, 5),
                RequestTime = DateTime.Now,
                IsAnalyzed = false
            };

            // 1. Ýsteði oluþtur
            MakeRequest(elevatorRequestModel);

            // 2. Görev listesini güncelle (göstermek için)
            gvJob.DataSource = ElevatorData.JobList
            .OrderByDescending(o => o.Time)
            .ToList();

            // 3. Simülasyonu baþlat
            var taskService = new TaskService();
            var elevator = ElevatorData.ElevatorList.FirstOrDefault(e => e.Id == 1);
            if (elevator != null)
            {
                await taskService.StartElevatorMovement(elevator, async (f, d) => await UpdateFloorLabel(f, d), this);
            }
        }

        private async Task UpdateFloorLabel(int floor, bool openDoor = false)
        {
            if (InvokeRequired)
            {
                await Task.Run(() => Invoke(new Action(async () => await UpdateFloorLabel(floor, openDoor))));
                return;
            }
            lblCurrentFloor.Text = $"Kat: {floor}";

            int baseY = 703;
            int floorHeight = 160;
            int newY = baseY - (floor * floorHeight);
            await MoveElevatorSmoothly(lastFloor, floor);
            lastFloor = floor;

            if (openDoor)
            {
                pbElevator.Image = Properties.Resources.asansor_acik;

                var timer = new System.Windows.Forms.Timer();
                timer.Interval = 2000;
                timer.Tick += (s, e) =>
                {
                    pbElevator.Image = Properties.Resources.asansor_kapali;
                    timer.Stop();
                    timer.Dispose();
                };
                timer.Start();
            }
        }
        private void UpdateSortedRequestGrid()
        {
            gvSortedRequests.AutoGenerateColumns = true;

            gvSortedRequests.DataSource = null;
            gvSortedRequests.DataSource = ElevatorData.RequestList
                .Select((r, index) => new
                {
                    r.RequestFloor,
                    Direction = r.Direction.ToString(),
                    r.RequestTime,
                    RequestType = r.RequestType.ToString(),
                    Index = index // yeni ek sýralama kriteri
                })
                .OrderByDescending(x => x.RequestTime)
                .ThenByDescending(x => x.Index)
                .ToList();

            gvSortedRequests.Refresh();
        }

        private async void btnFloor1_Click(object sender, EventArgs e)
        {
            ElevatorRequest model = new()
            {
                ElevatorId = 1,
                RequestFloor = 1,
                RequestTime = DateTime.Now,
                IsAnalyzed = false
            };

            await requestService.ButtonRequest(model);
            var taskService = new TaskService();
            var elevator = ElevatorData.ElevatorList.FirstOrDefault(e => e.Id == 1);
            if (elevator != null)
            {
                await taskService.StartElevatorMovement(elevator, async (f, d) => await UpdateFloorLabel(f, d), this);
            }
        }

        private async void btnFloor2_Click(object sender, EventArgs e)
        {
            ElevatorRequest model = new()
            {
                ElevatorId = 1,
                RequestFloor = 2,
                RequestTime = DateTime.Now,
                IsAnalyzed = false
            };
            
            await requestService.ButtonRequest(model);
            var taskService = new TaskService();
            var elevator = ElevatorData.ElevatorList.FirstOrDefault(e => e.Id == 2);
            if (elevator != null)
            {
                await taskService.StartElevatorMovement(elevator, async (f, d) => await UpdateFloorLabel(f, d), this);
            }
        }

        private async void btnFloor3_Click(object sender, EventArgs e)
        {
            ElevatorRequest model = new()
            {
                ElevatorId = 1,
                RequestFloor = 3,
                RequestTime = DateTime.Now,
                IsAnalyzed = false
            };
           
            await requestService.ButtonRequest(model);
            var taskService = new TaskService();
            var elevator = ElevatorData.ElevatorList.FirstOrDefault(e => e.Id == 3);
            if (elevator != null)
            {
                await taskService.StartElevatorMovement(elevator, async (f, d) => await UpdateFloorLabel(f, d), this);
            }
        }

        private async void btnFloor4_Click(object sender, EventArgs e)
        {
            ElevatorRequest model = new()
            {
                ElevatorId = 1,
                RequestFloor = 4,
                RequestTime = DateTime.Now,
                IsAnalyzed = false
            };
            
            await requestService.ButtonRequest(model);
            var taskService = new TaskService();
            var elevator = ElevatorData.ElevatorList.FirstOrDefault(e => e.Id == 4);
            if (elevator != null)
            {
                await taskService.StartElevatorMovement(elevator, async (f, d) => await UpdateFloorLabel(f, d), this);
            }
        }

        public void UpdateJobGridView()
        {
            var count = ElevatorData.JobList.Count;
            if (InvokeRequired)
            {
                Invoke(new Action(UpdateJobGridView));
                return;
            }

            gvJob.DataSource = null;
            gvJob.DataSource = ElevatorData.JobList
                .OrderByDescending(o => o.Time)
                .Select(j => new
                {
                    j.ElevatorId,
                    j.Floor,
                    j.JobOrder,
                    j.Time,
                    j.IsCompleted
                })
                .ToList();
            gvJob.ClearSelection();
        }
        private async void HandleNewJobAssigned(ElevatorModel elevator)
        {
            try
            {
                if (ElevatorData.JobList?.Any(j => j.ElevatorId == elevator.Id && !j.IsCompleted) == true)
                {
                    var taskService = new TaskService();
                    await taskService.StartElevatorMovement(elevator, async (f, d) => await UpdateFloorLabel(f, d), this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görev baþlatýlýrken hata oluþtu:\n" + ex.Message);
            }
        }

        private async void FloorCall_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                string[] info = btn.Tag.ToString().Split('_');
                int floor = int.Parse(info[0]);
                ElevatorDirection direction = Enum.Parse<ElevatorDirection>(info[1]);

                var request = new ElevatorRequest
                {
                    ElevatorId = 1,
                    RequestFloor = floor,
                    RequestTime = DateTime.Now,
                    IsAnalyzed = false,
                    Direction = direction,
                    RequestType = RequestType.External
                };

                await requestService.ButtonRequest(request); // EF Core
                UpdateSortedRequestGrid();

                var elevator = ElevatorData.ElevatorList.FirstOrDefault(e => e.Id == 1);
                if (elevator != null && elevator.Direction == ElevatorDirection.Idle)
                {
                    var taskService = new TaskService();
                    _ = taskService.StartElevatorMovement(elevator, async (f, d) => await UpdateFloorLabel(f, d), this);
                }

            }
        }
        private int lastFloor = 0;
        private async Task MoveElevatorSmoothly(int startFloor, int targetFloor )
        {
            int baseY = 703;
            int floorHeight = 160;

            int startY = baseY - (startFloor * floorHeight);
            int endY = baseY - (targetFloor * floorHeight);

            int step = startY > endY ? -2 : 2;
            int currentY = startY;

            while ((step < 0 && currentY > endY) || (step > 0 && currentY < endY))
            {
                currentY += step;
                pbElevator.Location = new Point(pbElevator.Location.X, currentY);
                await Task.Delay(15);
            }

            pbElevator.Location = new Point(pbElevator.Location.X, endY);
        }

    }
}
