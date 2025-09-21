namespace StudentSystem
{
    partial class Lesson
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
            checkMath = new CheckBox();
            checkScience = new CheckBox();
            checkLitrature = new CheckBox();
            checkHistory = new CheckBox();
            btnSubmit = new Button();
            dataGridView1 = new DataGridView();
            radioSummer = new RadioButton();
            radioSpring = new RadioButton();
            radioFall = new RadioButton();
            radioWinter = new RadioButton();
            checkPhysics = new CheckBox();
            linkLabel1 = new LinkLabel();
            mathTeacher = new ComboBox();
            scienceTeacher = new ComboBox();
            litratureTeacher = new ComboBox();
            phyisicsTeacher = new ComboBox();
            teacherHistory = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // checkMath
            // 
            checkMath.AutoSize = true;
            checkMath.Location = new Point(229, 12);
            checkMath.Name = "checkMath";
            checkMath.Size = new Size(54, 19);
            checkMath.TabIndex = 0;
            checkMath.Text = "Math";
            checkMath.UseVisualStyleBackColor = true;
            checkMath.CheckedChanged += checkMath_CheckedChanged_1;
            // 
            // checkScience
            // 
            checkScience.AutoSize = true;
            checkScience.Location = new Point(421, 12);
            checkScience.Name = "checkScience";
            checkScience.Size = new Size(66, 19);
            checkScience.TabIndex = 1;
            checkScience.Text = "Science";
            checkScience.UseVisualStyleBackColor = true;
            checkScience.CheckedChanged += checkScience_CheckedChanged;
            // 
            // checkLitrature
            // 
            checkLitrature.AutoSize = true;
            checkLitrature.Location = new Point(421, 48);
            checkLitrature.Name = "checkLitrature";
            checkLitrature.Size = new Size(70, 19);
            checkLitrature.TabIndex = 2;
            checkLitrature.Text = "Litrature";
            checkLitrature.UseVisualStyleBackColor = true;
            checkLitrature.CheckedChanged += checkLitrature_CheckedChanged;
            // 
            // checkHistory
            // 
            checkHistory.AutoSize = true;
            checkHistory.Location = new Point(605, 46);
            checkHistory.Name = "checkHistory";
            checkHistory.Size = new Size(64, 19);
            checkHistory.TabIndex = 3;
            checkHistory.Text = "History";
            checkHistory.UseVisualStyleBackColor = true;
            checkHistory.CheckedChanged += checkHistory_CheckedChanged;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(7, 71);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(75, 23);
            btnSubmit.TabIndex = 4;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(107, 100);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(669, 242);
            dataGridView1.TabIndex = 5;
            // 
            // radioSummer
            // 
            radioSummer.AutoSize = true;
            radioSummer.Location = new Point(324, 75);
            radioSummer.Name = "radioSummer";
            radioSummer.Size = new Size(70, 19);
            radioSummer.TabIndex = 6;
            radioSummer.TabStop = true;
            radioSummer.Text = "Summer";
            radioSummer.UseVisualStyleBackColor = true;
            // 
            // radioSpring
            // 
            radioSpring.AutoSize = true;
            radioSpring.Location = new Point(256, 75);
            radioSpring.Name = "radioSpring";
            radioSpring.Size = new Size(59, 19);
            radioSpring.TabIndex = 7;
            radioSpring.TabStop = true;
            radioSpring.Text = "Spring";
            radioSpring.UseVisualStyleBackColor = true;
            // 
            // radioFall
            // 
            radioFall.AutoSize = true;
            radioFall.Location = new Point(128, 76);
            radioFall.Name = "radioFall";
            radioFall.Size = new Size(43, 19);
            radioFall.TabIndex = 8;
            radioFall.TabStop = true;
            radioFall.Text = "Fall";
            radioFall.UseVisualStyleBackColor = true;
            // 
            // radioWinter
            // 
            radioWinter.AutoSize = true;
            radioWinter.Location = new Point(190, 75);
            radioWinter.Name = "radioWinter";
            radioWinter.Size = new Size(60, 19);
            radioWinter.TabIndex = 9;
            radioWinter.TabStop = true;
            radioWinter.Text = "Winter";
            radioWinter.UseVisualStyleBackColor = true;
            // 
            // checkPhysics
            // 
            checkPhysics.AutoSize = true;
            checkPhysics.Location = new Point(605, 12);
            checkPhysics.Name = "checkPhysics";
            checkPhysics.Size = new Size(65, 19);
            checkPhysics.TabIndex = 10;
            checkPhysics.Text = "Physics";
            checkPhysics.UseVisualStyleBackColor = true;
            checkPhysics.CheckedChanged += checkPhysics_CheckedChanged;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(-2, 328);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(84, 15);
            linkLabel1.TabIndex = 11;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Go back home";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // mathTeacher
            // 
            mathTeacher.FormattingEnabled = true;
            mathTeacher.Location = new Point(297, 12);
            mathTeacher.Name = "mathTeacher";
            mathTeacher.Size = new Size(97, 23);
            mathTeacher.TabIndex = 12;
            mathTeacher.Text = "Select teacher";
            // 
            // scienceTeacher
            // 
            scienceTeacher.FormattingEnabled = true;
            scienceTeacher.Location = new Point(489, 12);
            scienceTeacher.Name = "scienceTeacher";
            scienceTeacher.Size = new Size(97, 23);
            scienceTeacher.TabIndex = 13;
            scienceTeacher.Text = "Select teacher";
            // 
            // litratureTeacher
            // 
            litratureTeacher.FormattingEnabled = true;
            litratureTeacher.Location = new Point(489, 47);
            litratureTeacher.Name = "litratureTeacher";
            litratureTeacher.Size = new Size(97, 23);
            litratureTeacher.TabIndex = 14;
            litratureTeacher.Text = "Select teacher";
            // 
            // phyisicsTeacher
            // 
            phyisicsTeacher.FormattingEnabled = true;
            phyisicsTeacher.Location = new Point(673, 12);
            phyisicsTeacher.Name = "phyisicsTeacher";
            phyisicsTeacher.Size = new Size(97, 23);
            phyisicsTeacher.TabIndex = 15;
            phyisicsTeacher.Text = "Select teacher";
            // 
            // teacherHistory
            // 
            teacherHistory.FormattingEnabled = true;
            teacherHistory.Location = new Point(673, 46);
            teacherHistory.Name = "teacherHistory";
            teacherHistory.Size = new Size(97, 23);
            teacherHistory.TabIndex = 16;
            teacherHistory.Text = "Select teacher";
            // 
            // Lesson
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            ClientSize = new Size(780, 354);
            Controls.Add(teacherHistory);
            Controls.Add(phyisicsTeacher);
            Controls.Add(litratureTeacher);
            Controls.Add(scienceTeacher);
            Controls.Add(mathTeacher);
            Controls.Add(linkLabel1);
            Controls.Add(checkPhysics);
            Controls.Add(radioSummer);
            Controls.Add(radioWinter);
            Controls.Add(radioSpring);
            Controls.Add(dataGridView1);
            Controls.Add(radioFall);
            Controls.Add(btnSubmit);
            Controls.Add(checkHistory);
            Controls.Add(checkLitrature);
            Controls.Add(checkScience);
            Controls.Add(checkMath);
            Name = "Lesson";
            Text = "Lesson";
            Load += Lesson_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkMath;
        private CheckBox checkScience;
        private CheckBox checkLitrature;
        private CheckBox checkHistory;
        private Button btnSubmit;
        private DataGridView dataGridView1;
        private RadioButton radioSummer;
        private RadioButton radioSpring;
        private RadioButton radioFall;
        private RadioButton radioWinter;
        private CheckBox checkPhysics;
        private LinkLabel linkLabel1;
        private ComboBox mathTeacher;
        private ComboBox scienceTeacher;
        private ComboBox litratureTeacher;
        private ComboBox phyisicsTeacher;
        private ComboBox teacherHistory;
    }
}