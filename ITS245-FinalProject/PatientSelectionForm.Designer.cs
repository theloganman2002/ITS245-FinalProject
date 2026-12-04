namespace ITS245_FinalProject
{
    partial class PatientSelectionForm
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
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            btn_Demographics = new Button();
            lbl_Patient = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(497, 321);
            dataGridView1.TabIndex = 0;
            dataGridView1.RowHeaderMouseClick += dataGridView1_RowHeaderMouseClick;
            // 
            // panel1
            // 
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btn_Demographics);
            panel1.Location = new Point(515, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(273, 321);
            panel1.TabIndex = 1;
            // 
            // button4
            // 
            button4.Location = new Point(3, 189);
            button4.Name = "button4";
            button4.Size = new Size(267, 56);
            button4.TabIndex = 3;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(3, 127);
            button3.Name = "button3";
            button3.Size = new Size(267, 56);
            button3.TabIndex = 2;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(3, 65);
            button2.Name = "button2";
            button2.Size = new Size(267, 56);
            button2.TabIndex = 1;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // btn_Demographics
            // 
            btn_Demographics.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_Demographics.Location = new Point(3, 3);
            btn_Demographics.Name = "btn_Demographics";
            btn_Demographics.Size = new Size(267, 56);
            btn_Demographics.TabIndex = 0;
            btn_Demographics.Text = "Demographics";
            btn_Demographics.UseVisualStyleBackColor = true;
            btn_Demographics.Click += btn_Demographics_Click;
            // 
            // lbl_Patient
            // 
            lbl_Patient.AutoSize = true;
            lbl_Patient.Location = new Point(12, 376);
            lbl_Patient.Name = "lbl_Patient";
            lbl_Patient.Size = new Size(59, 25);
            lbl_Patient.TabIndex = 4;
            lbl_Patient.Text = "label1";
            // 
            // PatientSelectionForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbl_Patient);
            Controls.Add(panel1);
            Controls.Add(dataGridView1);
            Name = "PatientSelectionForm";
            Text = "PatientSelectionForm";
            Load += PatientSelectionForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Panel panel1;
        private Button btn_Demographics;
        private Button button4;
        private Button button3;
        private Button button2;
        private Label lbl_Patient;
    }
}