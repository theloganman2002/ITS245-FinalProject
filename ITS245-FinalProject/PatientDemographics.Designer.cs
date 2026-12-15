namespace ITS245_FinalProject
{
    partial class PatientDemographics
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
            lb_PID = new Label();
            lb_FName = new Label();
            lb_LName = new Label();
            lb_age = new Label();
            tb_PID = new TextBox();
            tb_FName = new TextBox();
            tb_LName = new TextBox();
            tb_Age = new TextBox();
            panel1 = new Panel();
            btn_add = new Button();
            btn_modify = new Button();
            btn_save = new Button();
            panel2 = new Panel();
            btn_patientselect = new Button();
            btn_medications = new Button();
            btn_allergies = new Button();
            btn_ProbList = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // lb_PID
            // 
            lb_PID.AutoSize = true;
            lb_PID.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_PID.Location = new Point(52, 93);
            lb_PID.Name = "lb_PID";
            lb_PID.Size = new Size(138, 37);
            lb_PID.TabIndex = 0;
            lb_PID.Text = "Patient ID:";
            // 
            // lb_FName
            // 
            lb_FName.AutoSize = true;
            lb_FName.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_FName.Location = new Point(52, 179);
            lb_FName.Name = "lb_FName";
            lb_FName.Size = new Size(150, 37);
            lb_FName.TabIndex = 1;
            lb_FName.Text = "First Name:";
            // 
            // lb_LName
            // 
            lb_LName.AutoSize = true;
            lb_LName.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_LName.Location = new Point(52, 261);
            lb_LName.Name = "lb_LName";
            lb_LName.Size = new Size(148, 37);
            lb_LName.TabIndex = 2;
            lb_LName.Text = "Last Name:";
            // 
            // lb_age
            // 
            lb_age.AutoSize = true;
            lb_age.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_age.Location = new Point(52, 339);
            lb_age.Name = "lb_age";
            lb_age.Size = new Size(70, 37);
            lb_age.TabIndex = 3;
            lb_age.Text = "Age:";
            // 
            // tb_PID
            // 
            tb_PID.Location = new Point(245, 103);
            tb_PID.Name = "tb_PID";
            tb_PID.Size = new Size(200, 39);
            tb_PID.TabIndex = 4;
            // 
            // tb_FName
            // 
            tb_FName.Location = new Point(245, 180);
            tb_FName.Name = "tb_FName";
            tb_FName.Size = new Size(200, 39);
            tb_FName.TabIndex = 5;
            // 
            // tb_LName
            // 
            tb_LName.Location = new Point(248, 271);
            tb_LName.Name = "tb_LName";
            tb_LName.Size = new Size(200, 39);
            tb_LName.TabIndex = 6;
            // 
            // tb_Age
            // 
            tb_Age.Location = new Point(245, 340);
            tb_Age.Name = "tb_Age";
            tb_Age.Size = new Size(200, 39);
            tb_Age.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(btn_save);
            panel1.Controls.Add(btn_modify);
            panel1.Controls.Add(btn_add);
            panel1.Location = new Point(12, 494);
            panel1.Name = "panel1";
            panel1.Size = new Size(986, 116);
            panel1.TabIndex = 8;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(53, 33);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(150, 46);
            btn_add.TabIndex = 0;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            // 
            // btn_modify
            // 
            btn_modify.Location = new Point(252, 33);
            btn_modify.Name = "btn_modify";
            btn_modify.Size = new Size(150, 46);
            btn_modify.TabIndex = 1;
            btn_modify.Text = "Modify";
            btn_modify.UseVisualStyleBackColor = true;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.White;
            btn_save.Location = new Point(760, 33);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(150, 46);
            btn_save.TabIndex = 2;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveCaption;
            panel2.Controls.Add(btn_ProbList);
            panel2.Controls.Add(btn_allergies);
            panel2.Controls.Add(btn_medications);
            panel2.Controls.Add(btn_patientselect);
            panel2.Location = new Point(760, 43);
            panel2.Name = "panel2";
            panel2.Size = new Size(223, 424);
            panel2.TabIndex = 9;
            // 
            // btn_patientselect
            // 
            btn_patientselect.Location = new Point(21, 47);
            btn_patientselect.Name = "btn_patientselect";
            btn_patientselect.Size = new Size(187, 46);
            btn_patientselect.TabIndex = 0;
            btn_patientselect.Text = "Select Patient";
            btn_patientselect.UseVisualStyleBackColor = true;
            // 
            // btn_medications
            // 
            btn_medications.Location = new Point(21, 148);
            btn_medications.Name = "btn_medications";
            btn_medications.Size = new Size(187, 46);
            btn_medications.TabIndex = 1;
            btn_medications.Text = "Medications";
            btn_medications.UseVisualStyleBackColor = true;
            // 
            // btn_allergies
            // 
            btn_allergies.Location = new Point(21, 256);
            btn_allergies.Name = "btn_allergies";
            btn_allergies.Size = new Size(187, 46);
            btn_allergies.TabIndex = 2;
            btn_allergies.Text = "Allergies";
            btn_allergies.UseVisualStyleBackColor = true;
            // 
            // btn_ProbList
            // 
            btn_ProbList.Location = new Point(21, 364);
            btn_ProbList.Name = "btn_ProbList";
            btn_ProbList.Size = new Size(187, 46);
            btn_ProbList.TabIndex = 3;
            btn_ProbList.Text = "Problems List";
            btn_ProbList.UseVisualStyleBackColor = true;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(1010, 622);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(tb_Age);
            Controls.Add(tb_LName);
            Controls.Add(tb_FName);
            Controls.Add(tb_PID);
            Controls.Add(lb_age);
            Controls.Add(lb_LName);
            Controls.Add(lb_FName);
            Controls.Add(lb_PID);
            Name = "Form2";
            Text = "Form2";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb_PID;
        private Label lb_FName;
        private Label lb_LName;
        private Label lb_age;
        private TextBox tb_PID;
        private TextBox tb_FName;
        private TextBox tb_LName;
        private TextBox tb_Age;
        private Panel panel1;
        private Button btn_save;
        private Button btn_modify;
        private Button btn_add;
        private Panel panel2;
        private Button btn_ProbList;
        private Button btn_allergies;
        private Button btn_medications;
        private Button btn_patientselect;
    }
}