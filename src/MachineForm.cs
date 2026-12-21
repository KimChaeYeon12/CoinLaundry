using System;
using System.Windows.Forms;

namespace CoinLaundry
{
    public partial class MachineForm : Form
    {
        private bool isWashing;
        private bool isMember;
        private int selectedMachine;

        private System.Windows.Forms.Timer displayTimer;

        public static bool[] washingMachines = new bool[4];
        public static bool[] dryingMachines = new bool[4];

        public MachineForm(bool isWashing, bool isMember)
        {
            InitializeComponent();

            this.isWashing = isWashing;
            this.isMember = isMember;

            // 화면에 남은 시간을 표시하는 타이머
            displayTimer = new System.Windows.Forms.Timer();
            displayTimer.Interval = 1000;
            displayTimer.Tick += DisplayTimer_Tick;
            displayTimer.Start();

            if (isWashing)
            {
                lblTitle.Text = "세탁기를 선택해주세요";

                btnMachine1.Text = "세탁기 1번";
                btnMachine2.Text = "세탁기 2번";
                btnMachine3.Text = "세탁기 3번";
                btnMachine4.Text = "세탁기 4번";
            }
            else
            {
                lblTitle.Text = "건조기를 선택해주세요";

                btnMachine1.Text = "건조기 1번";
                btnMachine2.Text = "건조기 2번";
                btnMachine3.Text = "건조기 3번";
                btnMachine4.Text = "건조기 4번";
            }

            lblTimer.Visible = false;
        }

        private void btnMachine1_Click(object sender, EventArgs e)
        {
            SelectMachine(1);
        }

        private void btnMachine2_Click(object sender, EventArgs e)
        {
            SelectMachine(2);
        }

        private void btnMachine3_Click(object sender, EventArgs e)
        {
            SelectMachine(3);
        }

        private void btnMachine4_Click(object sender, EventArgs e)
        {
            SelectMachine(4);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            displayTimer.Stop();
            this.Close();
        }

        private void SelectMachine(int machineNumber)
        {
            selectedMachine = machineNumber;

            bool isUsing;

            if (isWashing)
            {
                isUsing = washingMachines[machineNumber - 1];
            }
            else
            {
                isUsing = dryingMachines[machineNumber - 1];
            }

            // 사용 중인 기계
            if (isUsing)
            {
                int remaining;

                if (isWashing)
                {
                    remaining =
                        MainForm.washingRemainingSeconds[machineNumber - 1];
                }
                else
                {
                    remaining =
                        MainForm.dryingRemainingSeconds[machineNumber - 1];
                }

                int minutes = remaining / 60;
                int seconds = remaining % 60;

                lblTimer.Text =
                    "남은 시간: " +
                    minutes.ToString("00") +
                    ":" +
                    seconds.ToString("00");

                lblTimer.Visible = true;

                MessageBox.Show("현재 사용 중인 기계입니다.");
                return;
            }

            lblTimer.Visible = false;

            lblSetting.Visible = true;
            cmbOption.Visible = true;
            btnStart.Visible = true;

            cmbOption.Items.Clear();

            if (isWashing)
            {
                lblSetting.Text = "세탁 코스를 선택해주세요";

                cmbOption.Items.Add("표준 세탁 - 4,000원");
                cmbOption.Items.Add("강력 세탁 - 5,000원");
                cmbOption.Items.Add("섬세 세탁 - 6,000원");
            }
            else
            {
                lblSetting.Text = "건조 시간을 선택해주세요";

                cmbOption.Items.Add("30분 - 3,000원");
                cmbOption.Items.Add("40분 - 4,000원");
                cmbOption.Items.Add("50분 - 5,000원");
            }

            cmbOption.SelectedIndex = 0;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (selectedMachine == 0)
            {
                MessageBox.Show("기계를 선택해주세요.");
                return;
            }

            if (cmbOption.SelectedIndex == -1)
            {
                MessageBox.Show("이용 옵션을 선택해주세요.");
                return;
            }

            int price;

            // =========================
            // 요금 계산
            // =========================

            if (isWashing)
            {
                if (cmbOption.SelectedIndex == 0)
                {
                    price = 4000;
                }
                else if (cmbOption.SelectedIndex == 1)
                {
                    price = 5000;
                }
                else
                {
                    price = 6000;
                }
            }
            else
            {
                if (cmbOption.SelectedIndex == 0)
                {
                    price = 3000;
                }
                else if (cmbOption.SelectedIndex == 1)
                {
                    price = 4000;
                }
                else
                {
                    price = 5000;
                }
            }

            string machineType = isWashing ? "세탁기" : "건조기";
            string option = cmbOption.SelectedItem.ToString();

            // =========================
            // 비회원 카드 결제
            // =========================

            if (!isMember)
            {
                DialogResult result = MessageBox.Show(
                    machineType + " " +
                    selectedMachine +
                    "번\n" +
                    option +
                    "\n\n" +
                    "결제 금액: " +
                    price.ToString("N0") +
                    "원\n\n" +
                    "카드로 결제하시겠습니까?",
                    "카드 결제",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information
                );

                // 결제 취소
                if (result == DialogResult.No)
                {
                    MessageBox.Show("결제가 취소되었습니다.");
                    return;
                }

                // 카드 결제 완료
                MessageBox.Show(
                    "카드 결제가 완료되었습니다.\n\n" +
                    price.ToString("N0") +
                    "원이 결제되었습니다.",
                    "결제 완료",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }

            // =========================
            // 회원권 사용
            // =========================

            if (isMember)
            {
                if (MainForm.memberBalance < price)
                {
                    MessageBox.Show(
                        "회원권 잔액이 부족합니다.\n\n" +
                        "현재 잔액: " +
                        MainForm.memberBalance.ToString("N0") +
                        "원\n" +
                        "이용 요금: " +
                        price.ToString("N0") +
                        "원"
                    );

                    return;
                }

                // 회원권 잔액 차감
                MainForm.memberBalance -= price;

                // 결제 금액의 2% 마일리지 적립
                int earnedMileage = price * 2 / 100;
                MainForm.mileage += earnedMileage;
            }

            // =========================
            // 기계 사용 상태 변경
            // =========================

            if (isWashing)
            {
                washingMachines[selectedMachine - 1] = true;
            }
            else
            {
                dryingMachines[selectedMachine - 1] = true;
            }

            // =========================
            // 사용 시간 설정
            // =========================

            if (isWashing)
            {
                // 세탁기는 30분
                MainForm.washingRemainingSeconds[selectedMachine - 1]
                    = 60 * 30;
            }
            else
            {
                // 건조기는 선택한 시간에 따라 설정
                if (cmbOption.SelectedIndex == 0)
                {
                    MainForm.dryingRemainingSeconds[selectedMachine - 1]
                        = 60 * 30;
                }
                else if (cmbOption.SelectedIndex == 1)
                {
                    MainForm.dryingRemainingSeconds[selectedMachine - 1]
                        = 60 * 40;
                }
                else
                {
                    MainForm.dryingRemainingSeconds[selectedMachine - 1]
                        = 60 * 50;
                }
            }

            // 시작 즉시 시간 표시
            UpdateTimerDisplay();

            // =========================
            // 회원 결제 완료 메시지
            // =========================

            if (isMember)
            {
                int earnedMileage = price * 2 / 100;

                MessageBox.Show(
                    machineType +
                    " " +
                    selectedMachine +
                    "번\n" +
                    option +
                    "\n\n" +
                    price.ToString("N0") +
                    "원이 차감되었습니다.\n" +
                    "마일리지 " +
                    earnedMileage.ToString("N0") +
                    "P가 적립되었습니다.\n" +
                    "현재 마일리지: " +
                    MainForm.mileage.ToString("N0") +
                    "P\n" +
                    "남은 회원권: " +
                    MainForm.memberBalance.ToString("N0") +
                    "원"
                );
            }
            else
            {
                MessageBox.Show(
                    machineType +
                    " " +
                    selectedMachine +
                    "번\n" +
                    option +
                    "\n\n사용을 시작합니다."
                );
            }
        }

        // =========================
        // 1초마다 남은 시간 갱신
        // =========================

        private void DisplayTimer_Tick(object sender, EventArgs e)
        {
            if (selectedMachine == 0)
            {
                return;
            }

            bool isUsing;

            if (isWashing)
            {
                isUsing =
                    washingMachines[selectedMachine - 1];
            }
            else
            {
                isUsing =
                    dryingMachines[selectedMachine - 1];
            }

            if (!isUsing)
            {
                lblTimer.Visible = false;
                return;
            }

            UpdateTimerDisplay();
        }

        // =========================
        // 남은 시간 표시
        // =========================

        private void UpdateTimerDisplay()
        {
            int remaining;

            if (isWashing)
            {
                remaining =
                    MainForm.washingRemainingSeconds[selectedMachine - 1];
            }
            else
            {
                remaining =
                    MainForm.dryingRemainingSeconds[selectedMachine - 1];
            }

            int minutes = remaining / 60;
            int seconds = remaining % 60;

            lblTimer.Text =
                "남은 시간: " +
                minutes.ToString("00") +
                ":" +
                seconds.ToString("00");

            lblTimer.Visible = true;
        }

        private void lblTimer_Click(object sender, EventArgs e)
        {
        }
    }
}