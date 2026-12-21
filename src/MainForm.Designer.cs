namespace CoinLaundry
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            lblTitle = new Label();
            btnWashing = new Button();
            btnCharge = new Button();
            btnDryer = new Button();
            btnStatus = new Button();
            btnCharge10 = new Button();
            btnCharge30 = new Button();
            btnCharge50 = new Button();
            btnCharge100 = new Button();
            lblBalance = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Ivory;
            lblTitle.Font = new Font("한컴 말랑말랑 Bold", 26.2499962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Olive;
            lblTitle.Location = new Point(316, 73);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(172, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "코인세탁방";
            lblTitle.UseWaitCursor = true;
            // 
            // btnWashing
            // 
            btnWashing.BackColor = SystemColors.ButtonHighlight;
            btnWashing.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold);
            btnWashing.Location = new Point(200, 164);
            btnWashing.Name = "btnWashing";
            btnWashing.Size = new Size(160, 84);
            btnWashing.TabIndex = 2;
            btnWashing.Text = "세탁기";
            btnWashing.UseVisualStyleBackColor = false;
            btnWashing.Click += btnWashing_Click;
            // 
            // btnCharge
            // 
            btnCharge.BackColor = SystemColors.ButtonHighlight;
            btnCharge.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold);
            btnCharge.Location = new Point(435, 278);
            btnCharge.Name = "btnCharge";
            btnCharge.Size = new Size(154, 82);
            btnCharge.TabIndex = 2;
            btnCharge.Text = "회원권 충전";
            btnCharge.UseVisualStyleBackColor = false;
            btnCharge.Click += btnCharge_Click;
            // 
            // btnDryer
            // 
            btnDryer.BackColor = SystemColors.ButtonHighlight;
            btnDryer.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold);
            btnDryer.Location = new Point(435, 164);
            btnDryer.Name = "btnDryer";
            btnDryer.Size = new Size(154, 84);
            btnDryer.TabIndex = 2;
            btnDryer.Text = "건조기";
            btnDryer.UseVisualStyleBackColor = false;
            btnDryer.Click += btnDryer_Click;
            // 
            // btnStatus
            // 
            btnStatus.BackColor = SystemColors.ButtonHighlight;
            btnStatus.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold);
            btnStatus.Location = new Point(200, 278);
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(160, 82);
            btnStatus.TabIndex = 2;
            btnStatus.Text = "이용 현황";
            btnStatus.UseVisualStyleBackColor = false;
            btnStatus.Click += btnStatus_Click;
            // 
            // btnCharge10
            // 
            btnCharge10.BackColor = Color.Ivory;
            btnCharge10.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            btnCharge10.Location = new Point(435, 433);
            btnCharge10.Name = "btnCharge10";
            btnCharge10.Size = new Size(84, 35);
            btnCharge10.TabIndex = 3;
            btnCharge10.Text = "1만원 충전";
            btnCharge10.UseVisualStyleBackColor = false;
            btnCharge10.Visible = false;
            btnCharge10.Click += btnCharge10_Click;
            // 
            // btnCharge30
            // 
            btnCharge30.BackColor = Color.Ivory;
            btnCharge30.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            btnCharge30.Location = new Point(537, 433);
            btnCharge30.Name = "btnCharge30";
            btnCharge30.Size = new Size(81, 35);
            btnCharge30.TabIndex = 3;
            btnCharge30.Text = "3만원 충전";
            btnCharge30.UseVisualStyleBackColor = false;
            btnCharge30.Visible = false;
            btnCharge30.Click += btnCharge30_Click;
            // 
            // btnCharge50
            // 
            btnCharge50.BackColor = Color.Ivory;
            btnCharge50.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            btnCharge50.Location = new Point(434, 483);
            btnCharge50.Name = "btnCharge50";
            btnCharge50.Size = new Size(84, 37);
            btnCharge50.TabIndex = 3;
            btnCharge50.Text = "5만원 충전";
            btnCharge50.UseVisualStyleBackColor = false;
            btnCharge50.Visible = false;
            btnCharge50.Click += btnCharge50_Click;
            // 
            // btnCharge100
            // 
            btnCharge100.BackColor = Color.Ivory;
            btnCharge100.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            btnCharge100.Location = new Point(537, 483);
            btnCharge100.Name = "btnCharge100";
            btnCharge100.Size = new Size(81, 37);
            btnCharge100.TabIndex = 3;
            btnCharge100.Text = "10만원 충전";
            btnCharge100.UseVisualStyleBackColor = false;
            btnCharge100.Visible = false;
            btnCharge100.Click += btnCharge100_Click;
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Location = new Point(435, 391);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(97, 15);
            lblBalance.TabIndex = 4;
            lblBalance.Text = "회원권 잔액: 0원";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(784, 561);
            Controls.Add(lblBalance);
            Controls.Add(btnCharge100);
            Controls.Add(btnCharge50);
            Controls.Add(btnCharge30);
            Controls.Add(btnCharge10);
            Controls.Add(btnCharge);
            Controls.Add(btnStatus);
            Controls.Add(btnDryer);
            Controls.Add(btnWashing);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "코인세탁방";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label2;
        private Button btnWashing;
        private Button btnCharge50;
        private Button btnCharge100;
        private Button btnCharge;
        private Button btnDryer;
        private Button btnStatus;
        private Button btnCharge10;
        private Button btnCharge30;
        private Label lblBalance;
    }
}
