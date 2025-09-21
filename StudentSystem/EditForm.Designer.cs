namespace StudentSystem
{
    partial class EditForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtId = new TextBox();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            btnSave = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(111, 132);
            label1.Name = "label1";
            label1.Size = new Size(119, 27);
            label1.TabIndex = 0;
            label1.Text = "Selected Id";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(338, 132);
            label2.Name = "label2";
            label2.Size = new Size(113, 27);
            label2.TabIndex = 1;
            label2.Text = "First name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(566, 132);
            label3.Name = "label3";
            label3.Size = new Size(112, 27);
            label3.TabIndex = 2;
            label3.Text = "Last name";
            // 
            // txtId
            // 
            txtId.Location = new Point(111, 177);
            txtId.Multiline = true;
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(119, 34);
            txtId.TabIndex = 3;
            txtId.TextChanged += selectedId_TextChanged;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(338, 177);
            txtFirstname.Multiline = true;
            txtFirstname.Name = "txtFirstname";
            txtFirstname.Size = new Size(113, 34);
            txtFirstname.TabIndex = 4;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(566, 177);
            txtLastname.Multiline = true;
            txtLastname.Name = "txtLastname";
            txtLastname.Size = new Size(112, 34);
            txtLastname.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(740, 177);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(118, 34);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // button1
            // 
            button1.Location = new Point(751, 132);
            button1.Name = "button1";
            button1.Size = new Size(79, 26);
            button1.TabIndex = 8;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // EditForm
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(949, 293);
            Controls.Add(button1);
            Controls.Add(btnSave);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(txtId);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "EditForm";
            Text = "EditForm";
            Load += EditForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtId;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private Button btnSave;
        private Button button1;
    }
}