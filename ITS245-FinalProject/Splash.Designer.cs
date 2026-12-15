namespace ITS245_FinalProject
{
    partial class Splash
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
            label1 = new Label();
            btn_GoToLogin = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(32, 69);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(490, 37);
            label1.TabIndex = 0;
            label1.Text = "Medical Record Dabase Access Client";
            // 
            // btn_GoToLogin
            // 
            btn_GoToLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn_GoToLogin.Location = new Point(200, 150);
            btn_GoToLogin.Margin = new Padding(2);
            btn_GoToLogin.Name = "btn_GoToLogin";
            btn_GoToLogin.Size = new Size(149, 35);
            btn_GoToLogin.TabIndex = 1;
            btn_GoToLogin.Text = "Go To Login";
            btn_GoToLogin.UseVisualStyleBackColor = true;
            btn_GoToLogin.Click += btn_GoToLogin_Click;
            // 
            // Splash
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(560, 270);
            Controls.Add(btn_GoToLogin);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "Splash";
            Text = "Splash";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btn_GoToLogin;
    }
}