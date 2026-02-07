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
    public partial class UserControlOrder : UserControl
    {
        private string connString = "host=localhost:5432;database=demo26;username=postgres;password=123456";
        public UserControlOrder()
        {
            InitializeComponent();
        }

        private void pointLbl_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void deleteB_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = "DELETE FROM orders WHERE id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", Int32.Parse(this.orderLbl.Text));
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Заказ удалён");
        }
    }
}
