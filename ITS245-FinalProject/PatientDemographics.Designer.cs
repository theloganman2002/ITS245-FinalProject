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
            lb_FName = new Label();
            lb_LName = new Label();
            lb_age = new Label();
            tb_FName = new TextBox();
            tb_LName = new TextBox();
            tb_Age = new TextBox();
            panel1 = new Panel();
            btn_Undo = new Button();
            btn_Delete = new Button();
            btn_save = new Button();
            btn_modify = new Button();
            btn_add = new Button();
            panel2 = new Panel();
            btn_ProbList = new Button();
            btn_allergies = new Button();
            btn_GenMedHistory = new Button();
            btn_patientselect = new Button();
            dataGridView1 = new DataGridView();
            panel4 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // lb_FName
            // 
            lb_FName.AutoSize = true;
            lb_FName.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_FName.Location = new Point(13, 139);
            lb_FName.Margin = new Padding(2, 0, 2, 0);
            lb_FName.Name = "lb_FName";
            lb_FName.Size = new Size(78, 19);
            lb_FName.TabIndex = 1;
            lb_FName.Text = "First Name:";
            // 
            // lb_LName
            // 
            lb_LName.AutoSize = true;
            lb_LName.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_LName.Location = new Point(13, 177);
            lb_LName.Margin = new Padding(2, 0, 2, 0);
            lb_LName.Name = "lb_LName";
            lb_LName.Size = new Size(77, 19);
            lb_LName.TabIndex = 2;
            lb_LName.Text = "Last Name:";
            // 
            // lb_age
            // 
            lb_age.AutoSize = true;
            lb_age.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lb_age.Location = new Point(11, 219);
            lb_age.Margin = new Padding(2, 0, 2, 0);
            lb_age.Name = "lb_age";
            lb_age.Size = new Size(36, 19);
            lb_age.TabIndex = 3;
            lb_age.Text = "Age:";
            // 
            // tb_FName
            // 
            tb_FName.Location = new Point(117, 139);
            tb_FName.Margin = new Padding(2, 1, 2, 1);
            tb_FName.Name = "tb_FName";
            tb_FName.Size = new Size(110, 23);
            tb_FName.TabIndex = 5;
            // 
            // tb_LName
            // 
            tb_LName.Location = new Point(119, 182);
            tb_LName.Margin = new Padding(2, 1, 2, 1);
            tb_LName.Name = "tb_LName";
            tb_LName.Size = new Size(110, 23);
            tb_LName.TabIndex = 6;
            // 
            // tb_Age
            // 
            tb_Age.Location = new Point(117, 214);
            tb_Age.Margin = new Padding(2, 1, 2, 1);
            tb_Age.Name = "tb_Age";
            tb_Age.Size = new Size(110, 23);
            tb_Age.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(btn_Undo);
            panel1.Controls.Add(btn_Delete);
            panel1.Controls.Add(btn_save);
            panel1.Controls.Add(btn_modify);
            panel1.Controls.Add(btn_add);
            panel1.Location = new Point(11, 370);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(779, 54);
            panel1.TabIndex = 8;
            // 
            // btn_Undo
            // 
            btn_Undo.Location = new Point(274, 14);
            btn_Undo.Name = "btn_Undo";
            btn_Undo.Size = new Size(75, 23);
            btn_Undo.TabIndex = 5;
            btn_Undo.Text = "Undo";
            btn_Undo.UseVisualStyleBackColor = true;
            btn_Undo.Click += btn_Undo_Click;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(193, 14);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(75, 23);
            btn_Delete.TabIndex = 4;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.White;
            btn_save.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_save.Location = new Point(670, 15);
            btn_save.Margin = new Padding(2, 1, 2, 1);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(81, 22);
            btn_save.TabIndex = 2;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // btn_modify
            // 
            btn_modify.Location = new Point(107, 15);
            btn_modify.Margin = new Padding(2, 1, 2, 1);
            btn_modify.Name = "btn_modify";
            btn_modify.Size = new Size(81, 22);
            btn_modify.TabIndex = 1;
            btn_modify.Text = "Modify";
            btn_modify.UseVisualStyleBackColor = true;
            btn_modify.Click += btn_modify_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(22, 15);
            btn_add.Margin = new Padding(2, 1, 2, 1);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(81, 22);
            btn_add.TabIndex = 0;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveCaption;
            panel2.Controls.Add(btn_ProbList);
            panel2.Controls.Add(btn_allergies);
            panel2.Controls.Add(btn_GenMedHistory);
            panel2.Controls.Add(btn_patientselect);
            panel2.Location = new Point(670, 139);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(120, 199);
            panel2.TabIndex = 9;
            // 
            // btn_ProbList
            // 
            btn_ProbList.Location = new Point(11, 139);
            btn_ProbList.Margin = new Padding(2, 1, 2, 1);
            btn_ProbList.Name = "btn_ProbList";
            btn_ProbList.Size = new Size(101, 46);
            btn_ProbList.TabIndex = 3;
            btn_ProbList.Text = "Problems List";
            btn_ProbList.UseVisualStyleBackColor = true;
            btn_ProbList.Click += btn_ProbList_Click;
            // 
            // btn_allergies
            // 
            btn_allergies.Location = new Point(11, 101);
            btn_allergies.Margin = new Padding(2, 1, 2, 1);
            btn_allergies.Name = "btn_allergies";
            btn_allergies.Size = new Size(101, 36);
            btn_allergies.TabIndex = 2;
            btn_allergies.Text = "Allergies";
            btn_allergies.UseVisualStyleBackColor = true;
            btn_allergies.Click += btn_allergies_Click;
            // 
            // btn_GenMedHistory
            // 
            btn_GenMedHistory.Location = new Point(11, 54);
            btn_GenMedHistory.Margin = new Padding(2, 1, 2, 1);
            btn_GenMedHistory.Name = "btn_GenMedHistory";
            btn_GenMedHistory.Size = new Size(101, 45);
            btn_GenMedHistory.TabIndex = 1;
            btn_GenMedHistory.Text = "General Med History";
            btn_GenMedHistory.UseVisualStyleBackColor = true;
            btn_GenMedHistory.Click += btn_GenMedHistory_Click;
            // 
            // btn_patientselect
            // 
            btn_patientselect.Location = new Point(11, 11);
            btn_patientselect.Margin = new Padding(2, 1, 2, 1);
            btn_patientselect.Name = "btn_patientselect";
            btn_patientselect.Size = new Size(101, 41);
            btn_patientselect.TabIndex = 0;
            btn_patientselect.Text = "Select Patient";
            btn_patientselect.UseVisualStyleBackColor = true;
            btn_patientselect.Click += btn_patientselect_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(11, 48);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(779, 73);
            dataGridView1.TabIndex = 16;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.Info;
            panel4.Controls.Add(label2);
            panel4.Controls.Add(label1);
            panel4.Location = new Point(12, 12);
            panel4.Name = "panel4";
            panel4.Size = new Size(779, 30);
            panel4.TabIndex = 38;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(1, 6);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 12;
            label2.Text = "Patient: ";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.Location = new Point(74, 6);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 11;
            label1.Text = "label1";
            // 
            // PatientDemographics
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(803, 434);
            Controls.Add(panel4);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(tb_Age);
            Controls.Add(tb_LName);
            Controls.Add(tb_FName);
            Controls.Add(lb_age);
            Controls.Add(lb_LName);
            Controls.Add(lb_FName);
            Margin = new Padding(2, 1, 2, 1);
            Name = "PatientDemographics";
            Text = "Form2";
            Load += PatientDemographics_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lb_FName;
        private Label lb_LName;
        private Label lb_age;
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
        private Button btn_GenMedHistory;
        private Button btn_patientselect;
        private Button btn_Delete;
        private Button btn_Undo;
        private DataGridView dataGridView1;
        private Panel panel4;
        private Label label2;
        private Label label1;
    }
}