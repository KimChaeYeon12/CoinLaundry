using System;
using System.Windows.Forms;

namespace CoinLaundry
{
    public partial class StatusForm : Form
    {
        private System.Windows.Forms.Timer statusTimer;

        public StatusForm()
        {
            InitializeComponent();

            // 이전으로 버튼 연결
            btnBack.Click += btnBack_Click;

            // 상태 갱신 타이머
            statusTimer = new System.Windows.Forms.Timer();
            statusTimer.Interval = 1000;
            statusTimer.Tick += StatusTimer_Tick;
            statusTimer.Start();

            // 창을 처음 열었을 때 바로 상태 표시
            UpdateStatus();
        }

        private void StatusTimer_Tick(object sender, EventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            // =========================
            // 세탁기
            // =========================

            for (int i = 0; i < 4; i++)
            {
                if (MachineForm.washingMachines[i])
                {
                    int remaining =
                        MainForm.washingRemainingSeconds[i];

                    int minutes = remaining / 60;
                    int seconds = remaining % 60;

                    string text =
                        "세탁기 " + (i + 1) + "번\n" +
                        "사용 중\n" +
                        "남은 시간: " +
                        minutes.ToString("00") + ":" +
                        seconds.ToString("00");

                    if (i == 0)
                        btnWashing1.Text = text;
                    else if (i == 1)
                        btnWashing2.Text = text;
                    else if (i == 2)
                        btnWashing3.Text = text;
                    else if (i == 3)
                        btnWashing4.Text = text;
                }
                else
                {
                    string text =
                        "세탁기 " + (i + 1) + "번\n" +
                        "사용 가능";

                    if (i == 0)
                        btnWashing1.Text = text;
                    else if (i == 1)
                        btnWashing2.Text = text;
                    else if (i == 2)
                        btnWashing3.Text = text;
                    else if (i == 3)
                        btnWashing4.Text = text;
                }
            }


            // =========================
            // 건조기
            // =========================

            for (int i = 0; i < 4; i++)
            {
                if (MachineForm.dryingMachines[i])
                {
                    int remaining =
                        MainForm.dryingRemainingSeconds[i];

                    int minutes = remaining / 60;
                    int seconds = remaining % 60;

                    string text =
                        "건조기 " + (i + 1) + "번\n" +
                        "사용 중\n" +
                        "남은 시간: " +
                        minutes.ToString("00") + ":" +
                        seconds.ToString("00");

                    if (i == 0)
                        btnDrying1.Text = text;
                    else if (i == 1)
                        btnDrying2.Text = text;
                    else if (i == 2)
                        btnDrying3.Text = text;
                    else if (i == 3)
                        btnDrying4.Text = text;
                }
                else
                {
                    string text =
                        "건조기 " + (i + 1) + "번\n" +
                        "사용 가능";

                    if (i == 0)
                        btnDrying1.Text = text;
                    else if (i == 1)
                        btnDrying2.Text = text;
                    else if (i == 2)
                        btnDrying3.Text = text;
                    else if (i == 3)
                        btnDrying4.Text = text;
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (statusTimer != null)
            {
                statusTimer.Stop();
            }

            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (statusTimer != null)
            {
                statusTimer.Stop();
                statusTimer.Dispose();
            }

            base.OnFormClosed(e);
        }
    }
}