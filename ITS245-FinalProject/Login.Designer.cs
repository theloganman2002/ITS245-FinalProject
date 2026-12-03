namespace ITS245_FinalProject
{
    partial class Login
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
            tb_User = new TextBox();
            tb_Password = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btn_Login = new Button();
            SuspendLayout();
            // 
            // tb_User
            // 
            tb_User.Location = new Point(319, 163);
            tb_User.Name = "tb_User";
            tb_User.Size = new Size(195, 31);
            tb_User.TabIndex = 0;
            // 
            // tb_Password
            // 
            tb_Password.Location = new Point(319, 215);
            tb_Password.Name = "tb_Password";
            tb_Password.Size = new Size(195, 31);
            tb_Password.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(178, 163);
            label1.Name = "label1";
            label1.Size = new Size(135, 32);
            label1.TabIndex = 2;
            label1.Text = "Username:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(184, 215);
            label2.Name = "label2";
            label2.Size = new Size(129, 32);
            label2.TabIndex = 3;
            label2.Text = "Password:";
            // 
            // btn_Login
            // 
            btn_Login.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Login.Location = new Point(319, 252);
            btn_Login.Name = "btn_Login";
            btn_Login.Size = new Size(195, 45);
            btn_Login.TabIndex = 4;
            btn_Login.Text = "Login";
            btn_Login.UseVisualStyleBackColor = true;
            btn_Login.Click += btn_Login_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_Login);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tb_Password);
            Controls.Add(tb_User);
            Name = "Login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tb_User;
        private TextBox tb_Password;
        private Label label1;
        private Label label2;
        private Button btn_Login;
    }
}