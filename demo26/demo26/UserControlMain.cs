using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo26
{
    public partial class UserControlMain : UserControl
    {
        private string connString = "host=localhost:5432;username=postgres;database=demo26;password=123456";
        public UserControlMain()
        {
            InitializeComponent();
        }

        private void articleLbl_Click(object sender, EventArgs e)
        {

        }

        private void postavshikLbl_Click(object sender, EventArgs e)
        {

        }

        private void countLbl_Click(object sender, EventArgs e)
        {

        }

        private void proizvoditelLbl_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox_Click(object sender, EventArgs e)
        {

        }

        private void UserControlMain_Load(object sender, EventArgs e)
        {

        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query = @"DELETE FROM public.tovars WHERE article LIKE @article;";
                using(var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@article", this.articleLbl.Text.Substring(0));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Товар удален");
                }
            }
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            EditTovarForm editForm = new EditTovarForm(this.articleLbl.Text, true);
            editForm.Show();
        }
    }
}
