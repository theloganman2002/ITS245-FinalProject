namespace ITS245_FinalProject
{
    partial class GeneralMedicalHistory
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
            btn_Allergies = new Button();
            btn_ProblemsList = new Button();
            btn_SelectPatient = new Button();
            panel1 = new Panel();
            btn_Undo = new Button();
            btn_Delete = new Button();
            btn_Save = new Button();
            btn_Modify = new Button();
            btn_Add = new Button();
            panel4 = new Panel();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            panel3 = new Panel();
            tb_ObtainedBy = new TextBox();
            label23 = new Label();
            tb_MedHistoryNotes = new TextBox();
            label22 = new Label();
            tb_MensesFreq = new TextBox();
            label21 = new Label();
            chkb_MensesMonthly = new CheckBox();
            tb_LMPStatus = new TextBox();
            tb_NumOfChild = new TextBox();
            tb_Rh = new TextBox();
            tb_BloodType = new TextBox();
            tb_Dietary = new TextBox();
            tb_DrugDuration = new TextBox();
            tb_DrugType = new TextBox();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            tb_Drug = new TextBox();
            tb_AlcoholDuration = new TextBox();
            tb_AlcoholQuantity = new TextBox();
            tb_Alcohol = new TextBox();
            tb_TobaccoDuration = new TextBox();
            tb_TobaccoQuantity = new TextBox();
            tb_Tobacco = new TextBox();
            tb_BehavioralHistory = new TextBox();
            tb_Education = new TextBox();
            tb_MaritalStatus = new TextBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveCaption;
            panel2.Controls.Add(btn_PatientDemographics);
            panel2.Controls.Add(btn_Allergies);
            panel2.Controls.Add(btn_ProblemsList);
            panel2.Controls.Add(btn_SelectPatient);
            panel2.Location = new Point(669, 160);
            panel2.Margin = new Padding(2, 1, 2, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(120, 199);
            panel2.TabIndex = 14;
            // 
            // btn_PatientDemographics
            // 
            btn_PatientDemographics.Location = new Point(11, 140);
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
            btn_Allergies.Location = new Point(11, 99);
            btn_Allergies.Margin = new Padding(2, 1, 2, 1);
            btn_Allergies.Name = "btn_Allergies";
            btn_Allergies.Size = new Size(101, 39);
            btn_Allergies.TabIndex = 2;
            btn_Allergies.Text = "Allergies";
            btn_Allergies.UseVisualStyleBackColor = true;
            btn_Allergies.Click += btn_Allergies_Click;
            // 
            // btn_ProblemsList
            // 
            btn_ProblemsList.Location = new Point(11, 55);
            btn_ProblemsList.Margin = new Padding(2, 1, 2, 1);
            btn_ProblemsList.Name = "btn_ProblemsList";
            btn_ProblemsList.Size = new Size(101, 42);
            btn_ProblemsList.TabIndex = 1;
            btn_ProblemsList.Text = "Problems List";
            btn_ProblemsList.UseVisualStyleBackColor = true;
            btn_ProblemsList.Click += btn_ProblemsList_Click;
            // 
            // btn_SelectPatient
            // 
            btn_SelectPatient.Location = new Point(11, 15);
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
            // panel4
            // 
            panel4.BackColor = SystemColors.Info;
            panel4.Controls.Add(label2);
            panel4.Controls.Add(label1);
            panel4.Location = new Point(10, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(779, 30);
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
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 39);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(779, 94);
            dataGridView1.TabIndex = 13;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.InactiveCaption;
            panel3.Controls.Add(tb_ObtainedBy);
            panel3.Controls.Add(label23);
            panel3.Controls.Add(tb_MedHistoryNotes);
            panel3.Controls.Add(label22);
            panel3.Controls.Add(tb_MensesFreq);
            panel3.Controls.Add(label21);
            panel3.Controls.Add(chkb_MensesMonthly);
            panel3.Controls.Add(tb_LMPStatus);
            panel3.Controls.Add(tb_NumOfChild);
            panel3.Controls.Add(tb_Rh);
            panel3.Controls.Add(tb_BloodType);
            panel3.Controls.Add(tb_Dietary);
            panel3.Controls.Add(tb_DrugDuration);
            panel3.Controls.Add(tb_DrugType);
            panel3.Controls.Add(label20);
            panel3.Controls.Add(label19);
            panel3.Controls.Add(label18);
            panel3.Controls.Add(label17);
            panel3.Controls.Add(label16);
            panel3.Controls.Add(label15);
            panel3.Controls.Add(label14);
            panel3.Controls.Add(tb_Drug);
            panel3.Controls.Add(tb_AlcoholDuration);
            panel3.Controls.Add(tb_AlcoholQuantity);
            panel3.Controls.Add(tb_Alcohol);
            panel3.Controls.Add(tb_TobaccoDuration);
            panel3.Controls.Add(tb_TobaccoQuantity);
            panel3.Controls.Add(tb_Tobacco);
            panel3.Controls.Add(tb_BehavioralHistory);
            panel3.Controls.Add(tb_Education);
            panel3.Controls.Add(tb_MaritalStatus);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(label12);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(11, 139);
            panel3.Name = "panel3";
            panel3.Size = new Size(647, 231);
            panel3.TabIndex = 38;
            // 
            // tb_ObtainedBy
            // 
            tb_ObtainedBy.Location = new Point(474, 202);
            tb_ObtainedBy.Name = "tb_ObtainedBy";
            tb_ObtainedBy.Size = new Size(170, 23);
            tb_ObtainedBy.TabIndex = 41;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(393, 205);
            label23.Name = "label23";
            label23.Size = new Size(75, 15);
            label23.TabIndex = 40;
            label23.Text = "Obtained By:";
            // 
            // tb_MedHistoryNotes
            // 
            tb_MedHistoryNotes.Location = new Point(393, 50);
            tb_MedHistoryNotes.Multiline = true;
            tb_MedHistoryNotes.Name = "tb_MedHistoryNotes";
            tb_MedHistoryNotes.Size = new Size(251, 149);
            tb_MedHistoryNotes.TabIndex = 39;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(393, 33);
            label22.Name = "label22";
            label22.Size = new Size(127, 15);
            label22.TabIndex = 38;
            label22.Text = "Medical History Notes:";
            // 
            // tb_MensesFreq
            // 
            tb_MensesFreq.Location = new Point(533, 7);
            tb_MensesFreq.Name = "tb_MensesFreq";
            tb_MensesFreq.Size = new Size(111, 23);
            tb_MensesFreq.TabIndex = 37;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(393, 10);
            label21.Name = "label21";
            label21.Size = new Size(134, 15);
            label21.TabIndex = 36;
            label21.Text = "Menstruates Frequently:";
            // 
            // chkb_MensesMonthly
            // 
            chkb_MensesMonthly.AutoSize = true;
            chkb_MensesMonthly.Location = new Point(350, 206);
            chkb_MensesMonthly.Name = "chkb_MensesMonthly";
            chkb_MensesMonthly.Size = new Size(15, 14);
            chkb_MensesMonthly.TabIndex = 35;
            chkb_MensesMonthly.UseVisualStyleBackColor = true;
            // 
            // tb_LMPStatus
            // 
            tb_LMPStatus.Location = new Point(293, 176);
            tb_LMPStatus.Name = "tb_LMPStatus";
            tb_LMPStatus.Size = new Size(94, 23);
            tb_LMPStatus.TabIndex = 34;
            // 
            // tb_NumOfChild
            // 
            tb_NumOfChild.Location = new Point(343, 152);
            tb_NumOfChild.Name = "tb_NumOfChild";
            tb_NumOfChild.Size = new Size(44, 23);
            tb_NumOfChild.TabIndex = 33;
            // 
            // tb_Rh
            // 
            tb_Rh.Location = new Point(251, 127);
            tb_Rh.Name = "tb_Rh";
            tb_Rh.Size = new Size(136, 23);
            tb_Rh.TabIndex = 32;
            // 
            // tb_BloodType
            // 
            tb_BloodType.Location = new Point(296, 102);
            tb_BloodType.Name = "tb_BloodType";
            tb_BloodType.Size = new Size(91, 23);
            tb_BloodType.TabIndex = 31;
            // 
            // tb_Dietary
            // 
            tb_Dietary.Location = new Point(274, 79);
            tb_Dietary.Name = "tb_Dietary";
            tb_Dietary.Size = new Size(113, 23);
            tb_Dietary.TabIndex = 30;
            // 
            // tb_DrugDuration
            // 
            tb_DrugDuration.Location = new Point(312, 55);
            tb_DrugDuration.Name = "tb_DrugDuration";
            tb_DrugDuration.Size = new Size(75, 23);
            tb_DrugDuration.TabIndex = 29;
            // 
            // tb_DrugType
            // 
            tb_DrugType.Location = new Point(291, 30);
            tb_DrugType.Name = "tb_DrugType";
            tb_DrugType.Size = new Size(96, 23);
            tb_DrugType.TabIndex = 28;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(221, 205);
            label20.Name = "label20";
            label20.Size = new Size(123, 15);
            label20.TabIndex = 27;
            label20.Text = "Menstruates Monthly:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(221, 179);
            label19.Name = "label19";
            label19.Size = new Size(66, 15);
            label19.TabIndex = 26;
            label19.Text = "LMPStatus:";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(221, 155);
            label18.Name = "label18";
            label18.Size = new Size(116, 15);
            label18.TabIndex = 25;
            label18.Text = "Number of Children:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(221, 130);
            label17.Name = "label17";
            label17.Size = new Size(24, 15);
            label17.TabIndex = 24;
            label17.Text = "Rh:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(221, 105);
            label16.Name = "label16";
            label16.Size = new Size(69, 15);
            label16.TabIndex = 23;
            label16.Text = "Blood Type:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(221, 82);
            label15.Name = "label15";
            label15.Size = new Size(47, 15);
            label15.TabIndex = 22;
            label15.Text = "Dietary:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(221, 58);
            label14.Name = "label14";
            label14.Size = new Size(85, 15);
            label14.TabIndex = 21;
            label14.Text = "Drug Duration:";
            // 
            // tb_Drug
            // 
            tb_Drug.Location = new Point(263, 7);
            tb_Drug.Name = "tb_Drug";
            tb_Drug.Size = new Size(124, 23);
            tb_Drug.TabIndex = 20;
            // 
            // tb_AlcoholDuration
            // 
            tb_AlcoholDuration.Location = new Point(109, 202);
            tb_AlcoholDuration.Name = "tb_AlcoholDuration";
            tb_AlcoholDuration.Size = new Size(106, 23);
            tb_AlcoholDuration.TabIndex = 19;
            // 
            // tb_AlcoholQuantity
            // 
            tb_AlcoholQuantity.Location = new Point(109, 176);
            tb_AlcoholQuantity.Name = "tb_AlcoholQuantity";
            tb_AlcoholQuantity.Size = new Size(106, 23);
            tb_AlcoholQuantity.TabIndex = 18;
            // 
            // tb_Alcohol
            // 
            tb_Alcohol.Location = new Point(60, 152);
            tb_Alcohol.Name = "tb_Alcohol";
            tb_Alcohol.Size = new Size(155, 23);
            tb_Alcohol.TabIndex = 17;
            // 
            // tb_TobaccoDuration
            // 
            tb_TobaccoDuration.Location = new Point(113, 127);
            tb_TobaccoDuration.Name = "tb_TobaccoDuration";
            tb_TobaccoDuration.Size = new Size(102, 23);
            tb_TobaccoDuration.TabIndex = 16;
            // 
            // tb_TobaccoQuantity
            // 
            tb_TobaccoQuantity.Location = new Point(113, 102);
            tb_TobaccoQuantity.Name = "tb_TobaccoQuantity";
            tb_TobaccoQuantity.Size = new Size(102, 23);
            tb_TobaccoQuantity.TabIndex = 15;
            // 
            // tb_Tobacco
            // 
            tb_Tobacco.Location = new Point(63, 79);
            tb_Tobacco.Name = "tb_Tobacco";
            tb_Tobacco.Size = new Size(152, 23);
            tb_Tobacco.TabIndex = 14;
            // 
            // tb_BehavioralHistory
            // 
            tb_BehavioralHistory.Location = new Point(115, 55);
            tb_BehavioralHistory.Name = "tb_BehavioralHistory";
            tb_BehavioralHistory.Size = new Size(100, 23);
            tb_BehavioralHistory.TabIndex = 13;
            // 
            // tb_Education
            // 
            tb_Education.Location = new Point(72, 30);
            tb_Education.Name = "tb_Education";
            tb_Education.Size = new Size(143, 23);
            tb_Education.TabIndex = 12;
            // 
            // tb_MaritalStatus
            // 
            tb_MaritalStatus.Location = new Point(91, 7);
            tb_MaritalStatus.Name = "tb_MaritalStatus";
            tb_MaritalStatus.Size = new Size(124, 23);
            tb_MaritalStatus.TabIndex = 11;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(221, 33);
            label13.Name = "label13";
            label13.Size = new Size(64, 15);
            label13.TabIndex = 10;
            label13.Text = "Drug Type:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(221, 10);
            label12.Name = "label12";
            label12.Size = new Size(36, 15);
            label12.TabIndex = 9;
            label12.Text = "Drug:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(3, 205);
            label11.Name = "label11";
            label11.Size = new Size(100, 15);
            label11.TabIndex = 8;
            label11.Text = "Alcohol Duration:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(3, 179);
            label10.Name = "label10";
            label10.Size = new Size(100, 15);
            label10.TabIndex = 7;
            label10.Text = "Alcohol Quantity:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(3, 155);
            label9.Name = "label9";
            label9.Size = new Size(51, 15);
            label9.TabIndex = 6;
            label9.Text = "Alcohol:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(3, 130);
            label8.Name = "label8";
            label8.Size = new Size(104, 15);
            label8.TabIndex = 5;
            label8.Text = "Tobacco Duration:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 105);
            label7.Name = "label7";
            label7.Size = new Size(104, 15);
            label7.TabIndex = 4;
            label7.Text = "Tobacco Quantity:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 82);
            label6.Name = "label6";
            label6.Size = new Size(55, 15);
            label6.TabIndex = 3;
            label6.Text = "Tobacco:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 58);
            label5.Name = "label5";
            label5.Size = new Size(106, 15);
            label5.TabIndex = 2;
            label5.Text = "Behavioral History:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 33);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 1;
            label4.Text = "Education:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 10);
            label3.Name = "label3";
            label3.Size = new Size(82, 15);
            label3.TabIndex = 0;
            label3.Text = "Marital Status:";
            // 
            // GeneralMedicalHistory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(dataGridView1);
            Controls.Add(panel4);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "GeneralMedicalHistory";
            Text = "GeneralMedicalHistoryForm";
            Load += GeneralMedicalHistory_Load;
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Button btn_PatientDemographics;
        private Button btn_Allergies;
        private Button btn_ProblemsList;
        private Button btn_SelectPatient;
        private Panel panel1;
        private Button btn_Undo;
        private Button btn_Delete;
        private Button btn_Save;
        private Button btn_Modify;
        private Button btn_Add;
        private Panel panel4;
        private Label label2;
        private Label label1;
        private DataGridView dataGridView1;
        private Panel panel3;
        private Label label4;
        private Label label3;
        private TextBox tb_BehavioralHistory;
        private TextBox tb_Education;
        private TextBox tb_MaritalStatus;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox tb_Tobacco;
        private TextBox tb_TobaccoDuration;
        private TextBox tb_TobaccoQuantity;
        private TextBox tb_AlcoholQuantity;
        private TextBox tb_Alcohol;
        private TextBox tb_AlcoholDuration;
        private TextBox tb_LMPStatus;
        private TextBox tb_NumOfChild;
        private TextBox tb_Rh;
        private TextBox tb_BloodType;
        private TextBox tb_Dietary;
        private TextBox tb_DrugDuration;
        private TextBox tb_DrugType;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label14;
        private TextBox tb_Drug;
        private TextBox tb_MensesFreq;
        private Label label21;
        private CheckBox chkb_MensesMonthly;
        private TextBox tb_ObtainedBy;
        private Label label23;
        private TextBox tb_MedHistoryNotes;
        private Label label22;
    }
}