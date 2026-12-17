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
            tb_HosptialMR = new TextBox();
            tb_LName = new TextBox();
            tb_FName = new TextBox();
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
            tb_StreetAddy = new TextBox();
            label3 = new Label();
            tb_MI = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            tb_City = new TextBox();
            label7 = new Label();
            tb_State = new TextBox();
            label8 = new Label();
            tb_Zip = new TextBox();
            label9 = new Label();
            tb_Country = new TextBox();
            label10 = new Label();
            tb_Citizen = new TextBox();
            label11 = new Label();
            tb_Phone = new TextBox();
            label12 = new Label();
            tb_Emergency = new TextBox();
            label13 = new Label();
            tb_Email = new TextBox();
            label14 = new Label();
            tb_SSN = new TextBox();
            label15 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label16 = new Label();
            tb_Gender = new TextBox();
            label17 = new Label();
            tb_Ethnicity = new TextBox();
            label18 = new Label();
            tb_Religion = new TextBox();
            label19 = new Label();
            tb_Married = new TextBox();
            label20 = new Label();
            tb_Employment = new TextBox();
            label21 = new Label();
            tb_Referral = new TextBox();
            label22 = new Label();
            tb_Primary = new TextBox();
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
            lb_FName.Location = new Point(12, 240);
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
            lb_LName.Location = new Point(11, 172);
            lb_LName.Margin = new Padding(2, 0, 2, 0);
            lb_LName.Name = "lb_LName";
            lb_LName.Size = new Size(77, 19);
            lb_LName.TabIndex = 2;
            lb_LName.Text = "Last Name:";
            // 
            // tb_HosptialMR
            // 
            tb_HosptialMR.Location = new Point(100, 138);
            tb_HosptialMR.Margin = new Padding(2, 1, 2, 1);
            tb_HosptialMR.Name = "tb_HosptialMR";
            tb_HosptialMR.Size = new Size(110, 23);
            tb_HosptialMR.TabIndex = 5;
            // 
            // tb_LName
            // 
            tb_LName.Location = new Point(100, 171);
            tb_LName.Margin = new Padding(2, 1, 2, 1);
            tb_LName.Name = "tb_LName";
            tb_LName.Size = new Size(110, 23);
            tb_LName.TabIndex = 6;
            // 
            // tb_FName
            // 
            tb_FName.Location = new Point(100, 239);
            tb_FName.Margin = new Padding(2, 1, 2, 1);
            tb_FName.Name = "tb_FName";
            tb_FName.Size = new Size(110, 23);
            tb_FName.TabIndex = 7;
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
            // tb_StreetAddy
            // 
            tb_StreetAddy.Location = new Point(120, 277);
            tb_StreetAddy.Name = "tb_StreetAddy";
            tb_StreetAddy.Size = new Size(90, 23);
            tb_StreetAddy.TabIndex = 39;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 139);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(83, 19);
            label3.TabIndex = 40;
            label3.Text = "HosptialMR:";
            // 
            // tb_MI
            // 
            tb_MI.Location = new Point(107, 205);
            tb_MI.Name = "tb_MI";
            tb_MI.Size = new Size(103, 23);
            tb_MI.TabIndex = 41;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(11, 206);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(91, 19);
            label4.TabIndex = 42;
            label4.Text = "Middle Initial:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(11, 278);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(101, 19);
            label5.TabIndex = 43;
            label5.Text = "Street Address:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(13, 316);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(36, 19);
            label6.TabIndex = 44;
            label6.Text = "City:";
            // 
            // tb_City
            // 
            tb_City.Location = new Point(54, 315);
            tb_City.Name = "tb_City";
            tb_City.Size = new Size(60, 23);
            tb_City.TabIndex = 45;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(120, 316);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(43, 19);
            label7.TabIndex = 46;
            label7.Text = "State:";
            // 
            // tb_State
            // 
            tb_State.Location = new Point(168, 315);
            tb_State.Name = "tb_State";
            tb_State.Size = new Size(42, 23);
            tb_State.TabIndex = 47;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(214, 139);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(67, 19);
            label8.TabIndex = 48;
            label8.Text = "Zip Code:";
            // 
            // tb_Zip
            // 
            tb_Zip.Location = new Point(286, 138);
            tb_Zip.Name = "tb_Zip";
            tb_Zip.Size = new Size(90, 23);
            tb_Zip.TabIndex = 49;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(214, 172);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(62, 19);
            label9.TabIndex = 50;
            label9.Text = "Country:";
            // 
            // tb_Country
            // 
            tb_Country.Location = new Point(286, 171);
            tb_Country.Name = "tb_Country";
            tb_Country.Size = new Size(90, 23);
            tb_Country.TabIndex = 51;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(214, 206);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(78, 19);
            label10.TabIndex = 52;
            label10.Text = "Citizenship:";
            // 
            // tb_Citizen
            // 
            tb_Citizen.Location = new Point(298, 205);
            tb_Citizen.Name = "tb_Citizen";
            tb_Citizen.Size = new Size(78, 23);
            tb_Citizen.TabIndex = 53;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(214, 240);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(63, 19);
            label11.TabIndex = 54;
            label11.Text = "Phone# :";
            // 
            // tb_Phone
            // 
            tb_Phone.Location = new Point(282, 239);
            tb_Phone.Name = "tb_Phone";
            tb_Phone.Size = new Size(94, 23);
            tb_Phone.TabIndex = 55;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.Location = new Point(214, 278);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(87, 19);
            label12.TabIndex = 56;
            label12.Text = "Emergency#:";
            // 
            // tb_Emergency
            // 
            tb_Emergency.Location = new Point(306, 277);
            tb_Emergency.Name = "tb_Emergency";
            tb_Emergency.Size = new Size(70, 23);
            tb_Emergency.TabIndex = 57;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(215, 316);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Size = new Size(44, 19);
            label13.TabIndex = 58;
            label13.Text = "Email:";
            // 
            // tb_Email
            // 
            tb_Email.Location = new Point(264, 315);
            tb_Email.Name = "tb_Email";
            tb_Email.Size = new Size(112, 23);
            tb_Email.TabIndex = 59;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(381, 172);
            label14.Margin = new Padding(2, 0, 2, 0);
            label14.Name = "label14";
            label14.Size = new Size(36, 19);
            label14.TabIndex = 60;
            label14.Text = "SSN:";
            // 
            // tb_SSN
            // 
            tb_SSN.Location = new Point(427, 171);
            tb_SSN.Name = "tb_SSN";
            tb_SSN.Size = new Size(90, 23);
            tb_SSN.TabIndex = 61;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(381, 139);
            label15.Margin = new Padding(2, 0, 2, 0);
            label15.Name = "label15";
            label15.Size = new Size(41, 19);
            label15.TabIndex = 62;
            label15.Text = "DOB:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(427, 138);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 63;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.Location = new Point(522, 171);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(57, 19);
            label16.TabIndex = 64;
            label16.Text = "Gender:";
            // 
            // tb_Gender
            // 
            tb_Gender.Location = new Point(584, 170);
            tb_Gender.Name = "tb_Gender";
            tb_Gender.Size = new Size(63, 23);
            tb_Gender.TabIndex = 65;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(522, 206);
            label17.Margin = new Padding(2, 0, 2, 0);
            label17.Name = "label17";
            label17.Size = new Size(64, 19);
            label17.TabIndex = 66;
            label17.Text = "Ethnicity:";
            // 
            // tb_Ethnicity
            // 
            tb_Ethnicity.Location = new Point(584, 205);
            tb_Ethnicity.Name = "tb_Ethnicity";
            tb_Ethnicity.Size = new Size(63, 23);
            tb_Ethnicity.TabIndex = 67;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.Location = new Point(381, 206);
            label18.Margin = new Padding(2, 0, 2, 0);
            label18.Name = "label18";
            label18.Size = new Size(60, 19);
            label18.TabIndex = 68;
            label18.Text = "Religion:";
            // 
            // tb_Religion
            // 
            tb_Religion.Location = new Point(446, 205);
            tb_Religion.Name = "tb_Religion";
            tb_Religion.Size = new Size(71, 23);
            tb_Religion.TabIndex = 69;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.Location = new Point(381, 240);
            label19.Margin = new Padding(2, 0, 2, 0);
            label19.Name = "label19";
            label19.Size = new Size(63, 19);
            label19.TabIndex = 70;
            label19.Text = "Married?";
            // 
            // tb_Married
            // 
            tb_Married.Location = new Point(444, 239);
            tb_Married.Name = "tb_Married";
            tb_Married.Size = new Size(73, 23);
            tb_Married.TabIndex = 71;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label20.Location = new Point(381, 278);
            label20.Margin = new Padding(2, 0, 2, 0);
            label20.Name = "label20";
            label20.Size = new Size(89, 19);
            label20.TabIndex = 72;
            label20.Text = "Employment:";
            // 
            // tb_Employment
            // 
            tb_Employment.Location = new Point(475, 277);
            tb_Employment.Name = "tb_Employment";
            tb_Employment.Size = new Size(172, 23);
            tb_Employment.TabIndex = 73;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.Location = new Point(381, 316);
            label21.Margin = new Padding(2, 0, 2, 0);
            label21.Name = "label21";
            label21.Size = new Size(58, 19);
            label21.TabIndex = 74;
            label21.Text = "Referral:";
            // 
            // tb_Referral
            // 
            tb_Referral.Location = new Point(444, 315);
            tb_Referral.Name = "tb_Referral";
            tb_Referral.Size = new Size(203, 23);
            tb_Referral.TabIndex = 75;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label22.Location = new Point(522, 240);
            label22.Margin = new Padding(2, 0, 2, 0);
            label22.Name = "label22";
            label22.Size = new Size(59, 19);
            label22.TabIndex = 76;
            label22.Text = "Primary:";
            // 
            // tb_Primary
            // 
            tb_Primary.Location = new Point(586, 239);
            tb_Primary.Name = "tb_Primary";
            tb_Primary.Size = new Size(61, 23);
            tb_Primary.TabIndex = 77;
            // 
            // PatientDemographics
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(803, 434);
            Controls.Add(tb_Primary);
            Controls.Add(label22);
            Controls.Add(tb_Referral);
            Controls.Add(label21);
            Controls.Add(tb_Employment);
            Controls.Add(label20);
            Controls.Add(tb_Married);
            Controls.Add(label19);
            Controls.Add(tb_Religion);
            Controls.Add(label18);
            Controls.Add(tb_Ethnicity);
            Controls.Add(label17);
            Controls.Add(tb_Gender);
            Controls.Add(label16);
            Controls.Add(dateTimePicker1);
            Controls.Add(label15);
            Controls.Add(tb_SSN);
            Controls.Add(label14);
            Controls.Add(tb_Email);
            Controls.Add(label13);
            Controls.Add(tb_Emergency);
            Controls.Add(label12);
            Controls.Add(tb_Phone);
            Controls.Add(label11);
            Controls.Add(tb_Citizen);
            Controls.Add(label10);
            Controls.Add(tb_Country);
            Controls.Add(label9);
            Controls.Add(tb_Zip);
            Controls.Add(label8);
            Controls.Add(tb_State);
            Controls.Add(label7);
            Controls.Add(tb_City);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(tb_MI);
            Controls.Add(label3);
            Controls.Add(tb_StreetAddy);
            Controls.Add(panel4);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(tb_FName);
            Controls.Add(tb_LName);
            Controls.Add(tb_HosptialMR);
            Controls.Add(lb_LName);
            Controls.Add(lb_FName);
            Margin = new Padding(2, 1, 2, 1);
            Name = "PatientDemographics";
            Text = "PatientDemographicsForm";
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
        private TextBox tb_HosptialMR;
        private TextBox tb_LName;
        private TextBox tb_FName;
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
        private TextBox tb_StreetAddy;
        private Label label3;
        private TextBox tb_MI;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox tb_City;
        private Label label7;
        private TextBox tb_State;
        private Label label8;
        private TextBox tb_Zip;
        private Label label9;
        private TextBox tb_Country;
        private Label label10;
        private TextBox tb_Citizen;
        private Label label11;
        private TextBox tb_Phone;
        private Label label12;
        private TextBox tb_Emergency;
        private Label label13;
        private TextBox tb_Email;
        private Label label14;
        private TextBox tb_SSN;
        private Label label15;
        private DateTimePicker dateTimePicker1;
        private Label label16;
        private TextBox tb_Gender;
        private Label label17;
        private TextBox tb_Ethnicity;
        private Label label18;
        private TextBox tb_Religion;
        private Label label19;
        private TextBox tb_Married;
        private Label label20;
        private TextBox tb_Employment;
        private Label label21;
        private TextBox tb_Referral;
        private Label label22;
        private TextBox tb_Primary;
    }
}