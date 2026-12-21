namespace CoinLaundry
{
    partial class UserTypeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserTypeForm));
            lblTitle = new Label();
            btnMember = new Button();
            btnNonMember = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Ivory;
            lblTitle.Font = new Font("한컴 말랑말랑 Bold", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Olive;
            lblTitle.Location = new Point(133, 89);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(274, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "이용자를 선택해주세요";
            // 
            // btnMember
            // 
            btnMember.BackColor = SystemColors.ButtonHighlight;
            btnMember.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMember.Location = new Point(182, 157);
            btnMember.Name = "btnMember";
            btnMember.Size = new Size(163, 60);
            btnMember.TabIndex = 1;
            btnMember.Text = "회원";
            btnMember.UseVisualStyleBackColor = false;
            btnMember.Click += btnMember_Click;
            // 
            // btnNonMember
            // 
            btnNonMember.BackColor = SystemColors.ButtonHighlight;
            btnNonMember.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNonMember.Location = new Point(182, 239);
            btnNonMember.Name = "btnNonMember";
            btnNonMember.Size = new Size(163, 60);
            btnNonMember.TabIndex = 1;
            btnNonMember.Text = "비회원";
            btnNonMember.UseVisualStyleBackColor = false;
            btnNonMember.Click += btnNonMember_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = SystemColors.ButtonHighlight;
            btnBack.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(205, 329);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(115, 42);
            btnBack.TabIndex = 1;
            btnBack.Text = "이전으로";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // UserTypeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(544, 440);
            Controls.Add(btnBack);
            Controls.Add(btnNonMember);
            Controls.Add(btnMember);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "UserTypeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "이용자 선택";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnMember;
        private Button btnNonMember;
        private Button btnBack;
    }
}