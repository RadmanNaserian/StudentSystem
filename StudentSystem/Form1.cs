using System.Data;
using System.Drawing;
using Microsoft.Data.SqlClient;
namespace StudentSystem
{
    public partial class Form1 : Form
    {
        public int SelectedId(int selected)
        {
            selected = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

            return selected;
        }
        public string Firstname(string firstname, string lastname)
        {
            firstname = dataGridView1.SelectedRows[0].Cells["FirstName"].Value.ToString();
            lastname = dataGridView1.SelectedRows[0].Cells["LastName"].Value.ToString();

            return firstname + lastname;
        }

        public Form1()
        {
            InitializeComponent();
            LoadGridviewData();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {


            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
                string firstName = dataGridView1.SelectedRows[0].Cells["FirstName"].Value.ToString();
                string lastName = dataGridView1.SelectedRows[0].Cells["LastName"].Value.ToString();
                var messageBox = MessageBox.Show($"Are you sure you want to delete student {firstName} {lastName} with Id of {id}", "Confirm delete.", MessageBoxButtons.YesNo);
                if (messageBox == DialogResult.Yes)
                {


                    var parameter = new Dictionary<string, object>
                    {
                        { "@Id" , id }
                    };

                    string query = "delete from students where Id = @id";
                    DataService service = new DataService();
                    await service.ExecuteNonQueryAsync(query, parameter);
                    LoadGridviewData();

                }

            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Search();
        }

        private void LoadGridviewData()
        {
            var dataService = new DataService();
            dataGridView1.DataSource = dataService.GetAllStudents();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

                this.Hide();
                EditForm editForm = new EditForm(selectedId);
                editForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a row to edit.");
            }

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Search();
        }
        private void Search()
        {
            string filter = "";
            string cmd = "select * from students";

            dataGridView1.DataSource = null;
            dataGridView1.Rows.Clear();

            var dataService = new DataService();
            SqlConnection con = new SqlConnection(dataService._connectionString);

            if (searchFilter.SelectedIndex == 0)
            {
                filter = "FirstName like '%" + txtSearch.Text + "%'";
            }
            else if (searchFilter.SelectedIndex == 1)
            {
                filter = "LastName like '%" + txtSearch.Text + "%'";
            }
            else if (searchFilter.SelectedIndex == 2)
            {
                filter = "Id like '%" + txtSearch.Text + "%'";
            }

            else if (searchFilter.SelectedIndex == 3)
            {
                filter = $"FirstName LIKE '%{txtSearch.Text}%' OR LastName LIKE '%{txtSearch.Text}%' OR Convert(Id, 'System.String') LIKE '%{txtSearch.Text}%'";
            }

            else
            {
                MessageBox.Show("No filter selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            SqlDataAdapter adpt = new SqlDataAdapter(cmd, con);
            DataSet ds = new DataSet();
            adpt.Fill(ds);
            DataView dv = new DataView();
            dv = ds.Tables[0].DefaultView;

            dv.RowFilter = filter;
            dataGridView1.DataSource = dv;
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            this.dataGridView1.Rows[e.RowIndex].Cells["Row"].Value = (e.RowIndex + 1).ToString();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAddresses_Click(object sender, EventArgs e)
        {
            Addresses addresses = new Addresses();
            addresses.Show();
            this.Hide();
        }

        private void btnSelectLesson_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

                this.Hide();
                Lesson lesson = new Lesson(selectedId);
                lesson.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a row to edit.");
            }
        }
    }
}
