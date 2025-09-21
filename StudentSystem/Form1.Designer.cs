namespace StudentSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            Row = new DataGridViewTextBoxColumn();
            btnEdit = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            searchFilter = new ComboBox();
            btnAddresses = new Button();
            btnSelectLesson = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Row });
            dataGridView1.Location = new Point(12, 88);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(450, 335);
            dataGridView1.TabIndex = 0;
            dataGridView1.RowPostPaint += dataGridView1_RowPostPaint;
            // 
            // Row
            // 
            Row.HeaderText = "Row";
            Row.Name = "Row";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(493, 42);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(81, 31);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(580, 42);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(81, 31);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(493, 88);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(295, 39);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add new";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 42);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(279, 27);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(387, 42);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(81, 27);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // searchFilter
            // 
            searchFilter.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            searchFilter.FormattingEnabled = true;
            searchFilter.Items.AddRange(new object[] { "Firstname", "Lastname", "Id", "No filter" });
            searchFilter.Location = new Point(297, 42);
            searchFilter.Name = "searchFilter";
            searchFilter.Size = new Size(84, 27);
            searchFilter.TabIndex = 6;
            searchFilter.Tag = "";
            searchFilter.Text = "Search by";
            // 
            // btnAddresses
            // 
            btnAddresses.Location = new Point(493, 144);
            btnAddresses.Name = "btnAddresses";
            btnAddresses.Size = new Size(127, 37);
            btnAddresses.TabIndex = 8;
            btnAddresses.Text = "Adjust addresses";
            btnAddresses.UseVisualStyleBackColor = true;
            btnAddresses.Click += btnAddresses_Click;
            // 
            // btnSelectLesson
            // 
            btnSelectLesson.Location = new Point(493, 207);
            btnSelectLesson.Name = "btnSelectLesson";
            btnSelectLesson.Size = new Size(127, 30);
            btnSelectLesson.TabIndex = 9;
            btnSelectLesson.Text = "ChooseLesson";
            btnSelectLesson.UseVisualStyleBackColor = true;
            btnSelectLesson.Click += btnSelectLesson_Click;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSelectLesson);
            Controls.Add(btnAddresses);
            Controls.Add(searchFilter);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnAdd);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(dataGridView1);
            Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnAdd;
        private TextBox txtSearch;
        private Button btnSearch;
        private ComboBox searchFilter;
        private DataGridViewTextBoxColumn Row;
        private Button btnAddresses;
        private Button btnSelectLesson;
    }
}
