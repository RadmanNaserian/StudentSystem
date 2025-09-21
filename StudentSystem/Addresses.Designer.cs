namespace StudentSystem
{
    partial class Addresses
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
            btnDelete = new Button();
            txtAddress = new TextBox();
            btnAdd = new Button();
            txtSearchId = new TextBox();
            label1 = new Label();
            checkActive = new CheckBox();
            txtId = new TextBox();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(776, 139);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(678, 216);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 29);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(12, 214);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(337, 32);
            txtAddress.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(536, 214);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 32);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add new";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += Add_Click;
            // 
            // txtSearchId
            // 
            txtSearchId.Location = new Point(688, 167);
            txtSearchId.Name = "txtSearchId";
            txtSearchId.Size = new Size(100, 23);
            txtSearchId.TabIndex = 4;
            txtSearchId.TextChanged += textBox2_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(565, 170);
            label1.Name = "label1";
            label1.Size = new Size(108, 15);
            label1.TabIndex = 5;
            label1.Text = "Filter by student Id:";
            // 
            // checkActive
            // 
            checkActive.AutoSize = true;
            checkActive.Location = new Point(462, 220);
            checkActive.Name = "checkActive";
            checkActive.Size = new Size(57, 22);
            checkActive.TabIndex = 6;
            checkActive.Text = "Active";
            checkActive.UseCompatibleTextRendering = true;
            checkActive.UseVisualStyleBackColor = true;
            // 
            // txtId
            // 
            txtId.Location = new Point(381, 219);
            txtId.Name = "txtId";
            txtId.Size = new Size(55, 23);
            txtId.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(375, 201);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 8;
            label2.Text = "Student Id";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(130, 196);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 9;
            label3.Text = "Address";
            // 
            // Addresses
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 283);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtId);
            Controls.Add(checkActive);
            Controls.Add(label1);
            Controls.Add(txtSearchId);
            Controls.Add(btnAdd);
            Controls.Add(txtAddress);
            Controls.Add(btnDelete);
            Controls.Add(dataGridView1);
            Name = "Addresses";
            Text = "Addresses";
            Load += Addresses_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnDelete;
        private TextBox txtAddress;
        private Button btnAdd;
        private TextBox txtSearchId;
        private Label label1;
        private CheckBox checkActive;
        private TextBox txtId;
        private Label label2;
        private Label label3;
    }
}