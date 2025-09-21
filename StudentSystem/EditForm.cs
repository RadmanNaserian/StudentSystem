namespace StudentSystem
{
    public partial class EditForm : Form
    {
        int _selectedId;
        public EditForm(int selectedId)
        {
            InitializeComponent();
            _selectedId = selectedId;
            GetStudentById();
        }


        private void EditForm_Load(object sender, EventArgs e)
        {

        }

        private void GetStudentById()
        {
            DataService ds = new DataService();
            var studentRecord = ds.GetStudentById(this._selectedId);
            string Id = studentRecord[0][0].ToString();
            string firstName = studentRecord[0][1].ToString();
            string lastName = studentRecord[0][2].ToString();

            txtId.Text = Id;
            txtFirstname.Text = firstName;
            txtLastname.Text = lastName;
        }
        private void selectedId_TextChanged(object sender, EventArgs e)
        {

        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            DataService dataService = new DataService();
            var result = await dataService.UpdateStudent(txtId.Text, txtFirstname.Text, txtLastname.Text);

            if (result == true)
            {
                MessageBox.Show("Student updated successfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Something went wrong, Please try again");
            }

            this.Hide();
            Form1 form = new Form1();
            form.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
