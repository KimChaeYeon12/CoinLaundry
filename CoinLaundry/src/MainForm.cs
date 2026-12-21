using System;
using System.Windows.Forms;

namespace CoinLaundry
{
    public partial class MainForm : Form
    {
        public static int memberBalance = 0;
        public static int mileage = 0;

        public static int[] washingRemainingSeconds = new int[4];
        public static int[] dryingRemainingSeconds = new int[4];

        private System.Windows.Forms.Timer mainTimer;

        public MainForm()
        {
            InitializeComponent();

            mainTimer = new System.Windows.Forms.Timer();
            mainTimer.Interval = 1000;
            mainTimer.Tick += MainTimer_Tick;
            mainTimer.Start();

            // 처음에는 회원권 잔액 숨김
            lblBalance.Visible = false;
        }

        private void MainTimer_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                // 세탁기 시간 감소
                if (washingRemainingSeconds[i] > 0)
                {
                    washingRemainingSeconds[i]--;

                    if (washingRemainingSeconds[i] <= 0)
                    {
                        washingRemainingSeconds[i] = 0;
                        MachineForm.washingMachines[i] = false;
                    }
                }

                // 건조기 시간 감소
                if (dryingRemainingSeconds[i] > 0)
                {
                    dryingRemainingSeconds[i]--;

                    if (dryingRemainingSeconds[i] <= 0)
                    {
                        dryingRemainingSeconds[i] = 0;
                        MachineForm.dryingMachines[i] = false;
                    }
                }
            }
        }

        // =========================
        // 세탁기
        // =========================

        private void btnWashing_Click(object sender, EventArgs e)
        {
            // 다른 메뉴로 이동할 때 잔액 숨김
            lblBalance.Visible = false;
            HideChargeButtons();

            UserTypeForm userTypeForm =
                new UserTypeForm(true);

            userTypeForm.ShowDialog();
        }

        // =========================
        // 건조기
        // =========================

        private void btnDryer_Click(object sender, EventArgs e)
        {
            // 다른 메뉴로 이동할 때 잔액 숨김
            lblBalance.Visible = false;
            HideChargeButtons();

            UserTypeForm userTypeForm =
                new UserTypeForm(false);

            userTypeForm.ShowDialog();
        }

        // =========================
        // 이용 현황
        // =========================

        private void btnStatus_Click(object sender, EventArgs e)
        {
            // 다른 메뉴로 이동할 때 잔액 숨김
            lblBalance.Visible = false;
            HideChargeButtons();

            StatusForm statusForm =
                new StatusForm();

            statusForm.ShowDialog();
        }

        // =========================
        // 회원권 충전
        // =========================

        private void btnCharge_Click(object sender, EventArgs e)
        {
            string memberNumber =
                Microsoft.VisualBasic.Interaction.InputBox(
                    "회원번호를 입력해주세요.",
                    "회원번호 입력",
                    ""
                );

            // 취소하거나 아무것도 입력하지 않은 경우
            if (string.IsNullOrWhiteSpace(memberNumber))
            {
                lblBalance.Visible = false;
                HideChargeButtons();
                return;
            }

            // 회원번호를 입력했을 때만 잔액 표시
            lblBalance.Visible = true;

            lblBalance.Text =
                "회원권 잔액: " +
                MainForm.memberBalance.ToString("N0") +
                "원";

            // 충전 버튼 표시
            btnCharge10.Visible = true;
            btnCharge30.Visible = true;
            btnCharge50.Visible = true;
            btnCharge100.Visible = true;
        }

        // =========================
        // 1만원 충전
        // =========================

        private void btnCharge10_Click(object sender, EventArgs e)
        {
            MainForm.memberBalance += 10000;

            MessageBox.Show(
                "회원번호가 확인되었습니다.\n\n" +
                "10,000원이 충전되었습니다.\n\n" +
                "현재 잔액: " +
                MainForm.memberBalance.ToString("N0") +
                "원"
            );

            lblBalance.Text =
                "회원권 잔액: " +
                MainForm.memberBalance.ToString("N0") +
                "원";

            HideChargeButtons();
        }

        // =========================
        // 3만원 충전
        // =========================

        private void btnCharge30_Click(object sender, EventArgs e)
        {
            MainForm.memberBalance += 30000;

            MessageBox.Show(
                "회원번호가 확인되었습니다.\n\n" +
                "30,000원이 충전되었습니다.\n\n" +
                "현재 잔액: " +
                MainForm.memberBalance.ToString("N0") +
                "원"
            );

            lblBalance.Text =
                "회원권 잔액: " +
                MainForm.memberBalance.ToString("N0") +
                "원";

            HideChargeButtons();
        }

        // =========================
        // 5만원 충전
        // =========================

        private void btnCharge50_Click(object sender, EventArgs e)
        {
            MainForm.memberBalance += 50000;

            MessageBox.Show(
                "회원번호가 확인되었습니다.\n\n" +
                "50,000원이 충전되었습니다.\n\n" +
                "현재 잔액: " +
                MainForm.memberBalance.ToString("N0") +
                "원"
            );

            lblBalance.Text =
                "회원권 잔액: " +
                MainForm.memberBalance.ToString("N0") +
                "원";

            HideChargeButtons();
        }

        // =========================
        // 10만원 충전
        // =========================

        private void btnCharge100_Click(object sender, EventArgs e)
        {
            MainForm.memberBalance += 100000;

            MessageBox.Show(
                "회원번호가 확인되었습니다.\n\n" +
                "100,000원이 충전되었습니다.\n\n" +
                "현재 잔액: " +
                MainForm.memberBalance.ToString("N0") +
                "원"
            );

            lblBalance.Text =
                "회원권 잔액: " +
                MainForm.memberBalance.ToString("N0") +
                "원";

            HideChargeButtons();
        }

        // =========================
        // 충전 버튼 숨기기
        // =========================

        private void HideChargeButtons()
        {
            btnCharge10.Visible = false;
            btnCharge30.Visible = false;
            btnCharge50.Visible = false;
            btnCharge100.Visible = false;
        }
    }
}
