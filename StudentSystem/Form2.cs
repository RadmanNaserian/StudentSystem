using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentSystem
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private async void Add_Click(object sender, EventArgs e)
        {
            string query = "insert into students (Firstname,Lastname) values (@Firstname,@Lastname)";

            var parameters = new Dictionary<string, object>
                {
                    {"@firstName",txtFirstname.Text },
                    {"@lastName",txtLastname.Text}
                };
            var dataService = new DataService();
            await dataService.ExecuteNonQueryAsync(query, parameters);

            MessageBox.Show("Student inserted successfully.", "Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();
            Form1 form1 = new Form1();
            form1.Show();

        }

        private void back_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.Show();
        }
    }
}
