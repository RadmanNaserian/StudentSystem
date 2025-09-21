namespace StudentSystem
{
    partial class Form2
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
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            Label1 = new Label();
            label2 = new Label();
            Add = new Button();
            back = new LinkLabel();
            SuspendLayout();
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(12, 100);
            txtFirstname.Multiline = true;
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(134, 29);
            txtFirstname.TabIndex = 0;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(12, 194);
            txtLastname.Multiline = true;
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(134, 28);
            txtLastname.TabIndex = 1;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.BackColor = Color.Transparent;
            Label1.Location = new Point(12, 54);
            Label1.Name = "Label1";
            Label1.Size = new Size(68, 19);
            Label1.TabIndex = 2;
            Label1.Text = "Firstname";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 160);
            label2.Name = "label2";
            label2.Size = new Size(67, 19);
            label2.TabIndex = 3;
            label2.Text = "Lastname";
            // 
            // Add
            // 
            Add.Location = new Point(12, 259);
            Add.Name = "Add";
            Add.Size = new Size(76, 41);
            Add.TabIndex = 4;
            Add.Text = "Add!";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // back
            // 
            back.AutoSize = true;
            back.Location = new Point(163, 383);
            back.Name = "back";
            back.Size = new Size(72, 19);
            back.TabIndex = 5;
            back.TabStop = true;
            back.Text = "Main form";
            back.LinkClicked += back_LinkClicked;
            // 
            // Form2
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(247, 411);
            Controls.Add(back);
            Controls.Add(Add);
            Controls.Add(label2);
            Controls.Add(Label1);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstname;
        private TextBox txtLastname;
        private Label Label1;
        private Label label2;
        private Button Add;
        private LinkLabel back;
    }
}