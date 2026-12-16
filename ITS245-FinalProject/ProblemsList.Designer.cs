namespace ITS245_FinalProject
{
    partial class ProblemsList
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
            panel1 = new Panel();
            btn_Save = new Button();
            btn_Modify = new Button();
            btn_Add = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            btn_PatientDemographics = new Button();
            btn_Allergies = new Button();
            btn_Medications = new Button();
            btn_SelectPatient = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(btn_Save);
            panel1.Controls.Add(btn_Modify);
            panel1.Controls.Add(btn_Add);
            panel1.Location = new Point(11, 386);
            panel1.Margin = new Padding(2, 1, 2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(778, 54);
            panel1.TabIndex = 9;
            // 
            // btn_Save
            // 
            btn_Save.BackColor = Color.White;
            btn_Save.Location = new Point(674, 15);
            btn_Save.Margin = new Padding(2, 1, 2, 1);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(81, 22);
            btn_Save.TabIndex = 2;
            btn_Save.Text = "Save";
            btn_Save.UseVisualStyleBackColor = false;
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
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 39);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(779, 94);
            dataGridView1.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.Location = new Point(83, 9);
            label1.Name = "label1";
            label1.Size = new Size(51, 20);
            label1.TabIndex = 11;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(10, 9);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 12;
            label2.Text = "Patient: ";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveCaption;
            panel2.Controls.Add(btn_PatientDemographics);
            panel2.Controls.Add(btn_Allergies);
            panel2.Controls.Add(btn_Medications);
            panel2.Controls.Add(btn_SelectPatient);
            panel2.Location = new Point(669, 155);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(120, 199);
            panel2.TabIndex = 13;
            // 
            // btn_PatientDemographics
            // 
            btn_PatientDemographics.Location = new Point(11, 144);
            btn_PatientDemographics.Margin = new Padding(2, 1, 2, 1);
            btn_PatientDemographics.Name = "btn_PatientDemographics";
            btn_PatientDemographics.Size = new Size(101, 49);
            btn_PatientDemographics.TabIndex = 3;
            btn_PatientDemographics.Text = "Patient Demographics";
            btn_PatientDemographics.UseVisualStyleBackColor = true;
            btn_PatientDemographics.Click += btn_PatientDemographics_Click;
            // 
            // btn_Allergies
            // 
            btn_Allergies.Location = new Point(11, 108);
            btn_Allergies.Margin = new Padding(2, 1, 2, 1);
            btn_Allergies.Name = "btn_Allergies";
            btn_Allergies.Size = new Size(101, 22);
            btn_Allergies.TabIndex = 2;
            btn_Allergies.Text = "Allergies";
            btn_Allergies.UseVisualStyleBackColor = true;
            btn_Allergies.Click += btn_Allergies_Click;
            // 
            // btn_Medications
            // 
            btn_Medications.Location = new Point(11, 66);
            btn_Medications.Margin = new Padding(2, 1, 2, 1);
            btn_Medications.Name = "btn_Medications";
            btn_Medications.Size = new Size(101, 22);
            btn_Medications.TabIndex = 1;
            btn_Medications.Text = "Medications";
            btn_Medications.UseVisualStyleBackColor = true;
            btn_Medications.Click += btn_Medications_Click;
            // 
            // btn_SelectPatient
            // 
            btn_SelectPatient.Location = new Point(11, 22);
            btn_SelectPatient.Margin = new Padding(2, 1, 2, 1);
            btn_SelectPatient.Name = "btn_SelectPatient";
            btn_SelectPatient.Size = new Size(101, 22);
            btn_SelectPatient.TabIndex = 0;
            btn_SelectPatient.Text = "Select Patient";
            btn_SelectPatient.UseVisualStyleBackColor = true;
            btn_SelectPatient.Click += btn_SelectPatient_Click;
            // 
            // ProblemsList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "ProblemsList";
            Text = "ProblemsListForm";
            Load += ProblemsList_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btn_Save;
        private Button btn_Modify;
        private Button btn_Add;
        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Panel panel2;
        private Button btn_PatientDemographics;
        private Button btn_Allergies;
        private Button btn_Medications;
        private Button btn_SelectPatient;
    }
}