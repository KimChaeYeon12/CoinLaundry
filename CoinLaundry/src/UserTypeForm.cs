using System;
using System.Windows.Forms;

namespace CoinLaundry
{
    public partial class UserTypeForm : Form
    {
        private bool isWashing;
        private bool isMember;

        public UserTypeForm(bool isWashing)
        {
            InitializeComponent();

            this.isWashing = isWashing;
        }

        private void btnMember_Click(object sender, EventArgs e)
        {
            string memberNumber = Microsoft.VisualBasic.Interaction.InputBox(
                "회원번호를 입력해주세요.",
                "회원번호 입력",
                ""
            );

            if (string.IsNullOrWhiteSpace(memberNumber))
            {
                MessageBox.Show("회원번호를 입력해주세요.");
                return;
            }

            isMember = true;

            MachineForm machineForm =
                new MachineForm(isWashing, isMember);

            machineForm.ShowDialog();
        }

        private void btnNonMember_Click(object sender, EventArgs e)
        {
            isMember = false;

            MachineForm machineForm =
                new MachineForm(isWashing, isMember);

            machineForm.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}