using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace StudentSystem
{
    public partial class Addresses : Form
    {
        public Addresses()
        {
            InitializeComponent();
            LoadAddresses();
        }

        private void Addresses_Load(object sender, EventArgs e)
        {

        }
        private void LoadAddresses()
        {
            DataService ds = new DataService();
            dataGridView1.DataSource = ds.GetAddresses();
        }

        private async void Add_Click(object sender, EventArgs e)
        {
            string query = "insert into Addresses (StudentId,Address,Active,Deleted) values (@StudentId,@Address,@Active,0)";
            var parameters = new Dictionary<string, object>();
            if (checkActive.Checked)
            {
                parameters = new Dictionary<string, object>()
                {
                    {"@StudentId",txtId.Text},
                    {"@Address",txtAddress.Text },
                    {"@Active",1 }
                };
            }
            else 
            {
                parameters = new Dictionary<string, object>()
                {
                    {"@StudentId",txtId.Text},
                    {"@Address",txtAddress.Text },
                    {"@Active",0 }
                };
            }

            DataService ds = new DataService();
            await ds.ExecuteNonQueryAsync(query,parameters);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string query = "Select * from Addresses where Deleted = 0";

            string filter = "Id like '%" + txtSearchId.Text + "%'";


            SqlDataAdapter adpt = new SqlDataAdapter(query, filter);

            DataSet ds = new DataSet();
            adpt.Fill(ds);
            DataView dv = new DataView();
            dv = ds.Tables[0].DefaultView;

            dv.RowFilter = filter;
            dataGridView1.DataSource = dv;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
