namespace ITS245_FinalProject
{
    partial class Allergies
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
            panel2 = new Panel();
            btn_PatientDemographics = new Button();
            btn_ProbList = new Button();
            btn_GenMedHistory = new Button();
            btn_SelectPatient = new Button();
            panel1 = new Panel();
            btn_Undo = new Button();
            btn_Delete = new Button();
            btn_Save = new Button();
            btn_Modify = new Button();
            btn_Add = new Button();
            dataGridView1 = new DataGridView();
            panel4 = new Panel();
            label2 = new Label();
            label1 = new Label();
            tb_AllergyID = new TextBox();
            tb_Allergy = new TextBox();
            tb_Symptoms = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveCaption;
            panel2.Controls.Add(btn_PatientDemographics);
            panel2.Controls.Add(btn_ProbList);
            panel2.Controls.Add(btn_GenMedHistory);
            panel2.Controls.Add(btn_SelectPatient);
            panel2.Location = new Point(670, 98);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(120, 199);
            panel2.TabIndex = 14;
            // 
            // btn_PatientDemographics
            // 
            btn_PatientDemographics.Location = new Point(11, 142);
            btn_PatientDemographics.Margin = new Padding(2, 1, 2, 1);
            btn_PatientDemographics.Name = "btn_PatientDemographics";
            btn_PatientDemographics.Size = new Size(101, 49);
            btn_PatientDemographics.TabIndex = 3;
            btn_PatientDemographics.Text = "Patient Demographics";
            btn_PatientDemographics.UseVisualStyleBackColor = true;
            btn_PatientDemographics.Click += btn_PatientDemographics_Click;
            // 
            // btn_ProbList
            // 
            btn_ProbList.Location = new Point(11, 101);
            btn_ProbList.Margin = new Padding(2, 1, 2, 1);
            btn_ProbList.Name = "btn_ProbList";
            btn_ProbList.Size = new Size(101, 39);
            btn_ProbList.TabIndex = 2;
            btn_ProbList.Text = "Problem List";
            btn_ProbList.UseVisualStyleBackColor = true;
            btn_ProbList.Click += btn_ProbList_Click;
            // 
            // btn_GenMedHistory
            // 
            btn_GenMedHistory.Location = new Point(11, 46);
            btn_GenMedHistory.Margin = new Padding(2, 1, 2, 1);
            btn_GenMedHistory.Name = "btn_GenMedHistory";
            btn_GenMedHistory.Size = new Size(101, 53);
            btn_GenMedHistory.TabIndex = 1;
            btn_GenMedHistory.Text = "General Med History";
            btn_GenMedHistory.UseVisualStyleBackColor = true;
            btn_GenMedHistory.Click += btn_GenMedHistory_Click;
            // 
            // btn_SelectPatient
            // 
            btn_SelectPatient.Location = new Point(11, 6);
            btn_SelectPatient.Margin = new Padding(2, 1, 2, 1);
            btn_SelectPatient.Name = "btn_SelectPatient";
            btn_SelectPatient.Size = new Size(101, 38);
            btn_SelectPatient.TabIndex = 0;
            btn_SelectPatient.Text = "Select Patient";
            btn_SelectPatient.UseVisualStyleBackColor = true;
            btn_SelectPatient.Click += btn_SelectPatient_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(btn_Undo);
            panel1.Controls.Add(btn_Delete);
            panel1.Controls.Add(btn_Save);
            panel1.Controls.Add(btn_Modify);
            panel1.Controls.Add(btn_Add);
            panel1.Location = new Point(11, 386);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(778, 54);
            panel1.TabIndex = 10;
            // 
            // btn_Undo
            // 
            btn_Undo.Location = new Point(355, 15);
            btn_Undo.Name = "btn_Undo";
            btn_Undo.Size = new Size(75, 23);
            btn_Undo.TabIndex = 4;
            btn_Undo.Text = "Undo";
            btn_Undo.UseVisualStyleBackColor = true;
            btn_Undo.Click += btn_Undo_Click;
            // 
            // btn_Delete
            // 
            btn_Delete.Location = new Point(248, 15);
            btn_Delete.Name = "btn_Delete";
            btn_Delete.Size = new Size(75, 23);
            btn_Delete.TabIndex = 3;
            btn_Delete.Text = "Delete";
            btn_Delete.UseVisualStyleBackColor = true;
            btn_Delete.Click += btn_Delete_Click;
            // 
            // btn_Save
            // 
            btn_Save.BackColor = Color.White;
            btn_Save.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_Save.Location = new Point(674, 15);
            btn_Save.Margin = new Padding(2, 1, 2, 1);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(81, 22);
            btn_Save.TabIndex = 2;
            btn_Save.Text = "Save";
            btn_Save.UseVisualStyleBackColor = false;
            btn_Save.Click += btn_Save_Click;
            // 
            // btn_Modify
            // 
            btn_Modify.Location = new Point(136, 15);
            btn_Modify.Margin = new Padding(2, 1, 2, 1);
            btn_Modify.Name = "btn_Modify";
            btn_Modify.Size = new Size(81, 22);
            btn_Modify.TabIndex = 1;
            btn_Modify.Text = "Modify";
            btn_Modify.UseVisualStyleBackColor = true;
            btn_Modify.Click += btn_Modify_Click;
            // 
            // btn_Add
            // 
            btn_Add.Location = new Point(29, 15);
            btn_Add.Margin = new Padding(2, 1, 2, 1);
            btn_Add.Name = "btn_Add";
            btn_Add.Size = new Size(81, 22);
            btn_Add.TabIndex = 0;
            btn_Add.Text = "Add";
            btn_Add.UseVisualStyleBackColor = true;
            btn_Add.Click += btn_Add_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(9, 12);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(325, 370);
            dataGridView1.TabIndex = 15;
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.Info;
            panel4.Controls.Add(label2);
            panel4.Controls.Add(label1);
            panel4.Location = new Point(346, 12);
            panel4.Name = "panel4";
            panel4.Size = new Size(442, 30);
            panel4.TabIndex = 37;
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
            // tb_AllergyID
            // 
            tb_AllergyID.Location = new Point(420, 95);
            tb_AllergyID.Name = "tb_AllergyID";
            tb_AllergyID.ReadOnly = true;
            tb_AllergyID.Size = new Size(100, 23);
            tb_AllergyID.TabIndex = 38;
            // 
            // tb_Allergy
            // 
            tb_Allergy.Location = new Point(420, 142);
            tb_Allergy.Name = "tb_Allergy";
            tb_Allergy.Size = new Size(190, 23);
            tb_Allergy.TabIndex = 39;
            // 
            // tb_Symptoms
            // 
            tb_Symptoms.Location = new Point(420, 202);
            tb_Symptoms.Multiline = true;
            tb_Symptoms.Name = "tb_Symptoms";
            tb_Symptoms.Size = new Size(225, 132);
            tb_Symptoms.TabIndex = 40;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(347, 98);
            label3.Name = "label3";
            label3.Size = new Size(61, 15);
            label3.TabIndex = 41;
            label3.Text = "Allergy ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(347, 145);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 42;
            label4.Text = "Allergy:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(347, 205);
            label5.Name = "label5";
            label5.Size = new Size(67, 15);
            label5.TabIndex = 43;
            label5.Text = "Symptoms:";
            // 
            // Allergies
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(tb_Symptoms);
            Controls.Add(tb_Allergy);
            Controls.Add(tb_AllergyID);
            Controls.Add(panel4);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "Allergies";
            Text = "Allergies";
            Load += Allergies_Load;
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private Button btn_PatientDemographics;
        private Button btn_ProbList;
        private Button btn_GenMedHistory;
        private Button btn_SelectPatient;
        private Panel panel1;
        private Button btn_Undo;
        private Button btn_Delete;
        private Button btn_Save;
        private Button btn_Modify;
        private Button btn_Add;
        private DataGridView dataGridView1;
        private Panel panel4;
        private Label label2;
        private Label label1;
        private TextBox tb_AllergyID;
        private TextBox tb_Allergy;
        private TextBox tb_Symptoms;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}