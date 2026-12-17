namespace ITS245_FinalProject
{
    partial class PatientSelection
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
            dataGridView1 = new DataGridView();
            panel1 = new Panel();
            btn_Allergies = new Button();
            btn_GenMedH = new Button();
            btn_Problems = new Button();
            btn_Demographics = new Button();
            lbl_Patient = new Label();
            label1 = new Label();
            panel2 = new Panel();
            tb_Search = new TextBox();
            label2 = new Label();
            btn_Procedures = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(8, 50);
            dataGridView1.Margin = new Padding(2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(409, 371);
            dataGridView1.TabIndex = 0;
            dataGridView1.RowHeaderMouseClick += dataGridView1_RowHeaderMouseClick;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Controls.Add(btn_Procedures);
            panel1.Controls.Add(btn_Allergies);
            panel1.Controls.Add(btn_GenMedH);
            panel1.Controls.Add(btn_Problems);
            panel1.Controls.Add(btn_Demographics);
            panel1.Location = new Point(421, 232);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(230, 189);
            panel1.TabIndex = 1;
            // 
            // btn_Allergies
            // 
            btn_Allergies.Font = new Font("Segoe UI", 10F);
            btn_Allergies.Location = new Point(0, 113);
            btn_Allergies.Margin = new Padding(2);
            btn_Allergies.Name = "btn_Allergies";
            btn_Allergies.Size = new Size(226, 34);
            btn_Allergies.TabIndex = 3;
            btn_Allergies.Text = "Allergies";
            btn_Allergies.UseVisualStyleBackColor = true;
            btn_Allergies.Click += btn_Allergies_Click;
            // 
            // btn_GenMedH
            // 
            btn_GenMedH.Font = new Font("Segoe UI", 10F);
            btn_GenMedH.Location = new Point(2, 76);
            btn_GenMedH.Margin = new Padding(2);
            btn_GenMedH.Name = "btn_GenMedH";
            btn_GenMedH.Size = new Size(226, 33);
            btn_GenMedH.TabIndex = 2;
            btn_GenMedH.Text = "General Med History";
            btn_GenMedH.UseVisualStyleBackColor = true;
            btn_GenMedH.Click += btn_GenMedH_Click;
            // 
            // btn_Problems
            // 
            btn_Problems.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Problems.Location = new Point(0, 39);
            btn_Problems.Margin = new Padding(2);
            btn_Problems.Name = "btn_Problems";
            btn_Problems.Size = new Size(226, 33);
            btn_Problems.TabIndex = 1;
            btn_Problems.Text = "Problems List";
            btn_Problems.UseVisualStyleBackColor = true;
            btn_Problems.Click += btn_Problems_Click;
            // 
            // btn_Demographics
            // 
            btn_Demographics.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Demographics.Location = new Point(2, 2);
            btn_Demographics.Margin = new Padding(2);
            btn_Demographics.Name = "btn_Demographics";
            btn_Demographics.Size = new Size(226, 33);
            btn_Demographics.TabIndex = 0;
            btn_Demographics.Text = "Demographics";
            btn_Demographics.UseVisualStyleBackColor = true;
            btn_Demographics.Click += btn_Demographics_Click;
            // 
            // lbl_Patient
            // 
            lbl_Patient.AutoSize = true;
            lbl_Patient.Location = new Point(75, 10);
            lbl_Patient.Margin = new Padding(2, 0, 2, 0);
            lbl_Patient.Name = "lbl_Patient";
            lbl_Patient.Size = new Size(119, 15);
            lbl_Patient.TabIndex = 4;
            lbl_Patient.Text = "No patient selected.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.Location = new Point(3, 6);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 5;
            label1.Text = "Patient: ";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Info;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lbl_Patient);
            panel2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            panel2.Location = new Point(9, 10);
            panel2.Name = "panel2";
            panel2.Size = new Size(408, 33);
            panel2.TabIndex = 6;
            // 
            // tb_Search
            // 
            tb_Search.Location = new Point(514, 50);
            tb_Search.Name = "tb_Search";
            tb_Search.Size = new Size(133, 23);
            tb_Search.TabIndex = 7;
            tb_Search.TextChanged += tb_Search_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(423, 53);
            label2.Name = "label2";
            label2.Size = new Size(85, 15);
            label2.TabIndex = 8;
            label2.Text = "Search Patient:";
            // 
            // btn_Procedures
            // 
            btn_Procedures.Font = new Font("Segoe UI", 10F);
            btn_Procedures.Location = new Point(0, 151);
            btn_Procedures.Margin = new Padding(2);
            btn_Procedures.Name = "btn_Procedures";
            btn_Procedures.Size = new Size(226, 34);
            btn_Procedures.TabIndex = 4;
            btn_Procedures.Text = "Procedures";
            btn_Procedures.UseVisualStyleBackColor = true;
            btn_Procedures.Click += btn_Procedures_Click;
            // 
            // PatientSelection
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(658, 432);
            Controls.Add(label2);
            Controls.Add(tb_Search);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Margin = new Padding(2);
            Name = "PatientSelection";
            Text = "PatientSelectionForm";
            Load += PatientSelectionForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Panel panel1;
        private Button btn_Demographics;
        private Button btn_Allergies;
        private Button btn_GenMedH;
        private Button btn_Problems;
        private Label lbl_Patient;
        private Label label1;
        private Panel panel2;
        private TextBox tb_Search;
        private Label label2;
        private Button btn_Procedures;
    }
}