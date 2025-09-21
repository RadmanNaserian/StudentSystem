using System.Data;

namespace StudentSystem
{
    public partial class Lesson : Form
    {
        int _selectedId;
        const int rowNumberForId = 0;
        public Lesson(int selectedId)
        {
            InitializeComponent();
            LoadDataGridView();
            _selectedId = selectedId;
        }

        private void Lesson_Load(object sender, EventArgs e)
        {

        }
        //public int GetSemester(int semesterId)
        //{
        //    semesterId = 0;
        //    if (radioSpring.Checked)
        //    {
        //        semesterId = 1;
        //    }
        //    else if (radioSummer.Checked)
        //    {
        //        semesterId = 2;
        //    }
        //    else if (radioFall.Checked)
        //    {
        //        semesterId = 3;
        //    }
        //    else if (radioWinter.Checked)
        //    {
        //        semesterId = 4;
        //    }

        //    if (semesterId == 0)
        //    {
        //        MessageBox.Show("No semester selected!");
        //        throw new Exception("No id was selected!");
        //    }

        //    return semesterId;
        //}
        public int GetSemester()
        {
            int semesterId = radioSpring.Checked ? 1
                            : radioSummer.Checked ? 2
                            : radioFall.Checked ? 3
                            : radioWinter.Checked ? 4
                            : 0;

            if (semesterId == 0)
            {
                throw new InvalidOperationException("No semester selected.");
            }

            return semesterId;
        }

        private async Task AssignLesson(string lesson)
        {
            int semesterId = GetSemester();
            DataService ds = new DataService();
            var firstParameters = new Dictionary<string, object>()
                       {
                             { "@lesson", lesson }
                       };

            string firstquery = "select id from lessons where lesson = @lesson";

            var lessonResult = await ds.ExecuteQueryAsync(firstquery, firstParameters);

            int lessonId = Convert.ToInt32(lessonResult.Rows[rowNumberForId]["id"]);
            string query = "insert into StudentLesson (StudentId,LessonId,Semester) values (@student,@lessonId,@semester)";

            var parameters = new Dictionary<string, object>()
                    {
                         {"@semester" , semesterId },
                         {"@student" , _selectedId},
                         {"@lessonId" , lessonId}
                    };

            await ds.ExecuteNonQueryAsync(query, parameters);
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                int semesterId = GetSemester();
                CheckBox[] checkBoxes = { checkLitrature, checkScience, checkPhysics, checkHistory };
                string[] subjects = { "Litrature", "Science", "Physics", "History" };

                for (int i = 0; i < checkBoxes.Length; i++)
                {
                    if (checkBoxes[i].Checked)
                    {
                        await AssignLesson(subjects[i]);
                    }
                }

                MessageBox.Show("Success!");
                LoadDataGridView();
            }
            catch (InvalidOperationException)
            {

                MessageBox.Show("No semester selected!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred with: {ex.Message}");
            }
           
        }

        private void LoadDataGridView()
        {
            DataService ds = new DataService();
            dataGridView1.DataSource = ds.GetStudentLesson();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private async void checkHistory_CheckedChanged(object sender, EventArgs e)
        {
            if (checkHistory.Checked)
            {
                await LoadTeachersAsync("History", teacherHistory);
            }
        }
        private async Task LoadTeachersAsync(string lessonName, ComboBox comboBox)
        {
            var firstParameters = new Dictionary<string, object>()
            {
                  { "@lesson", lessonName }
            };

            string firstquery = "select id from lessons where lesson = @lesson";
            DataService dataService = new DataService();

            var lessonResult = await dataService.ExecuteQueryAsync(firstquery, firstParameters);

            if (lessonResult.Rows.Count > 0)
            {
                int lessonId = Convert.ToInt32(lessonResult.Rows[0]["id"]);

                string query = "select concat(t.firstname, ' ', t.lastname) as fullname " +
                               "from teacherLesson tl " +
                               "join teachers t on tl.teacherId = t.teacherid " +
                               "where tl.lessonId = @id";

                var parameters = new Dictionary<string, object>()
                {
                            { "@id", lessonId }
                };

                var teacherResult = await dataService.ExecuteQueryAsync(query, parameters);

                comboBox.Items.Clear();

                foreach (DataRow row in teacherResult.Rows)
                {
                    comboBox.Items.Add(row["fullname"].ToString());
                }

                if (comboBox.Items.Count > 0)
                {
                    comboBox.SelectedIndex = 0;
                }
            }
            else
            {
                MessageBox.Show("lesson not found.");
            }
        }

        private async void checkPhysics_CheckedChanged(object sender, EventArgs e)
        {
            await LoadTeachersAsync("Phyisics", phyisicsTeacher);
        }

        private async void checkMath_CheckedChanged_1(object sender, EventArgs e)
        {
            await LoadTeachersAsync("Math", mathTeacher);
        }

        private async void checkScience_CheckedChanged(object sender, EventArgs e)
        {
            await LoadTeachersAsync("Science", scienceTeacher);
        }

        private async void checkLitrature_CheckedChanged(object sender, EventArgs e)
        {
            await LoadTeachersAsync("litrature", litratureTeacher);
        }
    }
}
