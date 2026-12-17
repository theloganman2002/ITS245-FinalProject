namespace ITS245_FinalProject
{
    partial class Procedures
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
            label2 = new Label();
            label1 = new Label();
            lb_PtName2 = new Label();
            lbl_PtName = new Label();
            btn_add = new Button();
            panel2 = new Panel();
            btn_delete = new Button();
            btn_undo = new Button();
            btn_save = new Button();
            btn_modify = new Button();
            lst_procedures = new ListBox();
            textBox1 = new TextBox();
            lb_id = new Label();
            lb_notes = new Label();
            tb_notes = new TextBox();
            lb_description = new Label();
            tb_description = new TextBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Info;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lb_PtName2);
            panel1.Controls.Add(lbl_PtName);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 70);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(476, 23);
            label2.Name = "label2";
            label2.Size = new Size(83, 32);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(391, 17);
            label1.Name = "label1";
            label1.Size = new Size(79, 40);
            label1.TabIndex = 2;
            label1.Text = "Age:";
            // 
            // lb_PtName2
            // 
            lb_PtName2.AutoSize = true;
            lb_PtName2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lb_PtName2.Location = new Point(142, 25);
            lb_PtName2.Name = "lb_PtName2";
            lb_PtName2.Size = new Size(243, 32);
            lb_PtName2.TabIndex = 1;
            lb_PtName2.Text = "No patient selected.";
            // 
            // lbl_PtName
            // 
            lbl_PtName.AutoSize = true;
            lbl_PtName.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_PtName.Location = new Point(23, 19);
            lbl_PtName.Name = "lbl_PtName";
            lbl_PtName.Size = new Size(122, 40);
            lbl_PtName.TabIndex = 0;
            lbl_PtName.Text = "Patient:";
            // 
            // btn_add
            // 
            btn_add.Location = new Point(45, 20);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(150, 46);
            btn_add.TabIndex = 1;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveCaption;
            panel2.Controls.Add(btn_delete);
            panel2.Controls.Add(btn_undo);
            panel2.Controls.Add(btn_save);
            panel2.Controls.Add(btn_modify);
            panel2.Controls.Add(btn_add);
            panel2.Location = new Point(553, 97);
            panel2.Name = "panel2";
            panel2.Size = new Size(235, 390);
            panel2.TabIndex = 2;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(45, 319);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(150, 46);
            btn_delete.TabIndex = 5;
            btn_delete.Text = "Delete";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_undo
            // 
            btn_undo.Location = new Point(45, 250);
            btn_undo.Name = "btn_undo";
            btn_undo.Size = new Size(150, 46);
            btn_undo.TabIndex = 4;
            btn_undo.Text = "Undo";
            btn_undo.UseVisualStyleBackColor = true;
            btn_undo.Click += btn_undo_Click;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(45, 176);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(150, 46);
            btn_save.TabIndex = 3;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = true;
            // 
            // btn_modify
            // 
            btn_modify.Location = new Point(45, 97);
            btn_modify.Name = "btn_modify";
            btn_modify.Size = new Size(150, 46);
            btn_modify.TabIndex = 2;
            btn_modify.Text = "Modify";
            btn_modify.UseVisualStyleBackColor = true;
            btn_modify.Click += btn_modify_Click;
            // 
            // lst_procedures
            // 
            lst_procedures.FormattingEnabled = true;
            lst_procedures.Location = new Point(12, 97);
            lst_procedures.Name = "lst_procedures";
            lst_procedures.Size = new Size(424, 260);
            lst_procedures.TabIndex = 3;
            lst_procedures.SelectedIndexChanged += Procedures_Load;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(175, 378);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(228, 39);
            textBox1.TabIndex = 4;
            // 
            // lb_id
            // 
            lb_id.AutoSize = true;
            lb_id.Location = new Point(12, 385);
            lb_id.Name = "lb_id";
            lb_id.Size = new Size(157, 32);
            lb_id.TabIndex = 5;
            lb_id.Text = "Procedure ID:";
            // 
            // lb_notes
            // 
            lb_notes.AutoSize = true;
            lb_notes.Location = new Point(12, 530);
            lb_notes.Name = "lb_notes";
            lb_notes.Size = new Size(82, 32);
            lb_notes.TabIndex = 6;
            lb_notes.Text = "Notes:";
            // 
            // tb_notes
            // 
            tb_notes.Location = new Point(128, 531);
            tb_notes.Multiline = true;
            tb_notes.Name = "tb_notes";
            tb_notes.Size = new Size(275, 92);
            tb_notes.TabIndex = 7;
            // 
            // lb_description
            // 
            lb_description.AutoSize = true;
            lb_description.Location = new Point(12, 434);
            lb_description.Name = "lb_description";
            lb_description.Size = new Size(127, 32);
            lb_description.TabIndex = 8;
            lb_description.Text = "Procedure:";
            // 
            // tb_description
            // 
            tb_description.Location = new Point(158, 434);
            tb_description.Multiline = true;
            tb_description.Name = "tb_description";
            tb_description.Size = new Size(245, 78);
            tb_description.TabIndex = 9;
            // 
            // Procedures
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(868, 635);
            Controls.Add(tb_description);
            Controls.Add(lb_description);
            Controls.Add(tb_notes);
            Controls.Add(lb_notes);
            Controls.Add(lb_id);
            Controls.Add(textBox1);
            Controls.Add(lst_procedures);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Procedures";
            Text = "Procedures";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label lbl_PtName;
        private Label lb_PtName2;
        private Label label1;
        private Label label2;
        private Button btn_add;
        private Panel panel2;
        private Button btn_save;
        private Button btn_modify;
        private Button btn_undo;
        private Button btn_delete;
        private ListBox lst_procedures;
        private TextBox textBox1;
        private Label lb_id;
        private Label lb_notes;
        private TextBox tb_notes;
        private Label lb_description;
        private TextBox tb_description;
    }
}