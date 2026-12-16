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
            btn_Undo = new Button();
            btn_Delete = new Button();
            btn_Save = new Button();
            btn_Modify = new Button();
            btn_Add = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            btn_PatientDemographics = new Button();
            btn_Allergies = new Button();
            btn_GenMedHistory = new Button();
            btn_SelectPatient = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            tb_ProbDescription = new TextBox();
            tb_ProbCode = new TextBox();
            tb_ProbSeverity = new TextBox();
            tb_OnsetNote = new TextBox();
            tb_VerificationStatus = new TextBox();
            tb_ClinicalStatus = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            dtp_OnsetDate = new DateTimePicker();
            label10 = new Label();
            dtp_ResolutionDate = new DateTimePicker();
            label11 = new Label();
            tb_ProviderID = new TextBox();
            label12 = new Label();
            dtp_RecordDateTime = new DateTimePicker();
            panel3 = new Panel();
            label13 = new Label();
            panel4 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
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
            panel1.TabIndex = 9;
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
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 39);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(779, 94);
            dataGridView1.TabIndex = 10;
            dataGridView1.DataBindingComplete += dataGridView1_DataBindingComplete;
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
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveCaption;
            panel2.Controls.Add(btn_PatientDemographics);
            panel2.Controls.Add(btn_Allergies);
            panel2.Controls.Add(btn_GenMedHistory);
            panel2.Controls.Add(btn_SelectPatient);
            panel2.Location = new Point(669, 155);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(120, 199);
            panel2.TabIndex = 13;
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
            // btn_Allergies
            // 
            btn_Allergies.Location = new Point(11, 101);
            btn_Allergies.Margin = new Padding(2, 1, 2, 1);
            btn_Allergies.Name = "btn_Allergies";
            btn_Allergies.Size = new Size(101, 39);
            btn_Allergies.TabIndex = 2;
            btn_Allergies.Text = "Allergies";
            btn_Allergies.UseVisualStyleBackColor = true;
            btn_Allergies.Click += btn_Allergies_Click;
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 6);
            label3.Name = "label3";
            label3.Size = new Size(123, 15);
            label3.TabIndex = 14;
            label3.Text = "Problem Description*:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 85);
            label4.Name = "label4";
            label4.Size = new Size(86, 15);
            label4.TabIndex = 15;
            label4.Text = "Problem Code:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(5, 110);
            label5.Name = "label5";
            label5.Size = new Size(99, 15);
            label5.TabIndex = 16;
            label5.Text = "Problem Severity:";
            // 
            // tb_ProbDescription
            // 
            tb_ProbDescription.Location = new Point(5, 24);
            tb_ProbDescription.Multiline = true;
            tb_ProbDescription.Name = "tb_ProbDescription";
            tb_ProbDescription.Size = new Size(237, 58);
            tb_ProbDescription.TabIndex = 17;
            // 
            // tb_ProbCode
            // 
            tb_ProbCode.Location = new Point(97, 82);
            tb_ProbCode.Name = "tb_ProbCode";
            tb_ProbCode.Size = new Size(145, 23);
            tb_ProbCode.TabIndex = 18;
            // 
            // tb_ProbSeverity
            // 
            tb_ProbSeverity.Location = new Point(110, 107);
            tb_ProbSeverity.Name = "tb_ProbSeverity";
            tb_ProbSeverity.Size = new Size(132, 23);
            tb_ProbSeverity.TabIndex = 19;
            // 
            // tb_OnsetNote
            // 
            tb_OnsetNote.Location = new Point(255, 24);
            tb_OnsetNote.Multiline = true;
            tb_OnsetNote.Name = "tb_OnsetNote";
            tb_OnsetNote.Size = new Size(290, 58);
            tb_OnsetNote.TabIndex = 25;
            // 
            // tb_VerificationStatus
            // 
            tb_VerificationStatus.Location = new Point(120, 153);
            tb_VerificationStatus.Name = "tb_VerificationStatus";
            tb_VerificationStatus.Size = new Size(122, 23);
            tb_VerificationStatus.TabIndex = 24;
            // 
            // tb_ClinicalStatus
            // 
            tb_ClinicalStatus.Location = new Point(95, 130);
            tb_ClinicalStatus.Name = "tb_ClinicalStatus";
            tb_ClinicalStatus.Size = new Size(147, 23);
            tb_ClinicalStatus.TabIndex = 23;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(250, 6);
            label6.Name = "label6";
            label6.Size = new Size(70, 15);
            label6.TabIndex = 22;
            label6.Text = "Onset Note:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(5, 156);
            label7.Name = "label7";
            label7.Size = new Size(109, 15);
            label7.TabIndex = 21;
            label7.Text = "Verification Status*:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(5, 133);
            label8.Name = "label8";
            label8.Size = new Size(89, 15);
            label8.TabIndex = 20;
            label8.Text = "Clinical Status*:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(255, 85);
            label9.Name = "label9";
            label9.Size = new Size(68, 15);
            label9.TabIndex = 26;
            label9.Text = "Onset Date:";
            // 
            // dtp_OnsetDate
            // 
            dtp_OnsetDate.CustomFormat = "yyyy-MM-dd";
            dtp_OnsetDate.Format = DateTimePickerFormat.Custom;
            dtp_OnsetDate.Location = new Point(330, 82);
            dtp_OnsetDate.Name = "dtp_OnsetDate";
            dtp_OnsetDate.ShowCheckBox = true;
            dtp_OnsetDate.Size = new Size(215, 23);
            dtp_OnsetDate.TabIndex = 27;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(255, 110);
            label10.Name = "label10";
            label10.Size = new Size(93, 15);
            label10.TabIndex = 28;
            label10.Text = "Resolution Date:";
            // 
            // dtp_ResolutionDate
            // 
            dtp_ResolutionDate.CustomFormat = "yyyy-MM-dd";
            dtp_ResolutionDate.Format = DateTimePickerFormat.Custom;
            dtp_ResolutionDate.Location = new Point(358, 107);
            dtp_ResolutionDate.Name = "dtp_ResolutionDate";
            dtp_ResolutionDate.ShowCheckBox = true;
            dtp_ResolutionDate.Size = new Size(187, 23);
            dtp_ResolutionDate.TabIndex = 29;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(255, 133);
            label11.Name = "label11";
            label11.Size = new Size(73, 15);
            label11.TabIndex = 30;
            label11.Text = "Provider ID*:";
            // 
            // tb_ProviderID
            // 
            tb_ProviderID.Location = new Point(334, 130);
            tb_ProviderID.Name = "tb_ProviderID";
            tb_ProviderID.Size = new Size(211, 23);
            tb_ProviderID.TabIndex = 31;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(255, 156);
            label12.Name = "label12";
            label12.Size = new Size(120, 15);
            label12.TabIndex = 32;
            label12.Text = "Date/Time of Record:";
            // 
            // dtp_RecordDateTime
            // 
            dtp_RecordDateTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtp_RecordDateTime.Format = DateTimePickerFormat.Custom;
            dtp_RecordDateTime.Location = new Point(376, 153);
            dtp_RecordDateTime.Name = "dtp_RecordDateTime";
            dtp_RecordDateTime.ShowCheckBox = true;
            dtp_RecordDateTime.Size = new Size(169, 23);
            dtp_RecordDateTime.TabIndex = 33;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.InactiveCaption;
            panel3.Controls.Add(dtp_RecordDateTime);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(tb_ProviderID);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(dtp_ResolutionDate);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(dtp_OnsetDate);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(tb_OnsetNote);
            panel3.Controls.Add(tb_VerificationStatus);
            panel3.Controls.Add(tb_ClinicalStatus);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(tb_ProbSeverity);
            panel3.Controls.Add(tb_ProbCode);
            panel3.Controls.Add(tb_ProbDescription);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(40, 155);
            panel3.Name = "panel3";
            panel3.Size = new Size(557, 192);
            panel3.TabIndex = 34;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(40, 360);
            label13.Name = "label13";
            label13.Size = new Size(99, 15);
            label13.TabIndex = 35;
            label13.Text = "* : Required fields";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.Info;
            panel4.Controls.Add(label2);
            panel4.Controls.Add(label1);
            panel4.Location = new Point(10, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(779, 30);
            panel4.TabIndex = 36;
            // 
            // ProblemsList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(panel4);
            Controls.Add(label13);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Name = "ProblemsList";
            Text = "ProblemsListForm";
            Load += ProblemsList_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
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
        private Button btn_GenMedHistory;
        private Button btn_SelectPatient;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox tb_ProbDescription;
        private TextBox tb_ProbCode;
        private TextBox tb_ProbSeverity;
        private TextBox tb_OnsetNote;
        private TextBox tb_VerificationStatus;
        private TextBox tb_ClinicalStatus;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private DateTimePicker dtp_OnsetDate;
        private Label label10;
        private DateTimePicker dtp_ResolutionDate;
        private Label label11;
        private TextBox tb_ProviderID;
        private Label label12;
        private DateTimePicker dtp_RecordDateTime;
        private Panel panel3;
        private Label label13;
        private Button btn_Undo;
        private Button btn_Delete;
        private Panel panel4;
    }
}