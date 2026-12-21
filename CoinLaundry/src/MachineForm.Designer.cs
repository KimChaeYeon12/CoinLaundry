namespace CoinLaundry
{
    partial class MachineForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MachineForm));
            lblTitle = new Label();
            btnMachine1 = new Button();
            btnMachine2 = new Button();
            btnMachine3 = new Button();
            btnMachine4 = new Button();
            btnBack = new Button();
            lblSetting = new Label();
            cmbOption = new ComboBox();
            btnStart = new Button();
            lblTimer = new Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("한컴 말랑말랑 Bold", 26.2499962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Olive;
            lblTitle.Location = new Point(195, 55);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(302, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "기계를 선택해주세요";
            // 
            // btnMachine1
            // 
            btnMachine1.BackColor = SystemColors.ButtonHighlight;
            btnMachine1.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMachine1.Location = new Point(106, 152);
            btnMachine1.Name = "btnMachine1";
            btnMachine1.Size = new Size(199, 79);
            btnMachine1.TabIndex = 1;
            btnMachine1.Text = "세탁기 1번";
            btnMachine1.UseVisualStyleBackColor = false;
            btnMachine1.Click += btnMachine1_Click;
            // 
            // btnMachine2
            // 
            btnMachine2.BackColor = SystemColors.ButtonHighlight;
            btnMachine2.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMachine2.Location = new Point(350, 152);
            btnMachine2.Name = "btnMachine2";
            btnMachine2.Size = new Size(199, 79);
            btnMachine2.TabIndex = 1;
            btnMachine2.Text = "세탁기 2번";
            btnMachine2.UseVisualStyleBackColor = false;
            btnMachine2.Click += btnMachine2_Click;
            // 
            // btnMachine3
            // 
            btnMachine3.BackColor = SystemColors.ButtonHighlight;
            btnMachine3.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMachine3.Location = new Point(106, 273);
            btnMachine3.Name = "btnMachine3";
            btnMachine3.Size = new Size(199, 79);
            btnMachine3.TabIndex = 1;
            btnMachine3.Text = "세탁기 3번";
            btnMachine3.UseVisualStyleBackColor = false;
            btnMachine3.Click += btnMachine3_Click;
            // 
            // btnMachine4
            // 
            btnMachine4.BackColor = SystemColors.ButtonHighlight;
            btnMachine4.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMachine4.Location = new Point(350, 273);
            btnMachine4.Name = "btnMachine4";
            btnMachine4.Size = new Size(199, 79);
            btnMachine4.TabIndex = 1;
            btnMachine4.Text = "세탁기 4번";
            btnMachine4.UseVisualStyleBackColor = false;
            btnMachine4.Click += btnMachine4_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = SystemColors.ButtonHighlight;
            btnBack.Location = new Point(266, 498);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(119, 29);
            btnBack.TabIndex = 2;
            btnBack.Text = "이전으로";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // lblSetting
            // 
            lblSetting.AutoSize = true;
            lblSetting.Location = new Point(297, 378);
            lblSetting.Name = "lblSetting";
            lblSetting.Size = new Size(59, 15);
            lblSetting.TabIndex = 3;
            lblSetting.Text = "이용 설정";
            lblSetting.Visible = false;
            // 
            // cmbOption
            // 
            cmbOption.FormattingEnabled = true;
            cmbOption.Location = new Point(264, 400);
            cmbOption.Name = "cmbOption";
            cmbOption.Size = new Size(121, 23);
            cmbOption.TabIndex = 4;
            cmbOption.Visible = false;
            // 
            // btnStart
            // 
            btnStart.BackColor = SystemColors.ButtonHighlight;
            btnStart.Location = new Point(276, 439);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(100, 41);
            btnStart.TabIndex = 5;
            btnStart.Text = "사용 시작";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Visible = false;
            btnStart.Click += btnStart_Click;
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Location = new Point(117, 378);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(97, 15);
            lblTimer.TabIndex = 6;
            lblTimer.Text = "남은 시간: 00:00";
            // 
            // MachineForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(684, 561);
            Controls.Add(lblTimer);
            Controls.Add(btnStart);
            Controls.Add(cmbOption);
            Controls.Add(lblSetting);
            Controls.Add(btnBack);
            Controls.Add(btnMachine4);
            Controls.Add(btnMachine3);
            Controls.Add(btnMachine2);
            Controls.Add(btnMachine1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MachineForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "기계 선택";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnMachine1;
        private Button btnMachine2;
        private Button btnMachine3;
        private Button btnMachine4;
        private Button btnBack;
        private Label lblSetting;
        private ComboBox cmbOption;
        private Button btnStart;
        private Label lblTimer;
    }
}