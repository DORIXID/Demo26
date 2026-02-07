using System;
using System.Windows.Forms;
using Npgsql;

namespace demo26
{
    public partial class LoginForm : Form
    {
        private string connString = "host=localhost:5432;database=demo26;username=postgres;password=123456";
        public LoginForm()
        {
            InitializeComponent();
        }

        //Ну тут вроде все понятно должно быть
        private void loginBtn_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query = @"SELECT userroles.name, full_name FROM users JOIN userroles ON userroles.id = users.role_id WHERE password = @password AND login = @login";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@login", loginTxtBox.Text);
                    cmd.Parameters.AddWithValue("@password", passwordTxtBox.Text);
                    var reader = cmd.ExecuteReader();
                    reader.Read();
                    try 
                    {
                        string role = reader.GetString(0);
                        string fio = reader.GetString(1);
                        MainForm newForm = new MainForm(role, fio);
                        newForm.Show();
                        this.Hide();

                    } catch(Exception ex)
                    {
                        MessageBox.Show("Неправильный логин или пароль\n" + ex.ToString());
                    }
                }
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm newForm = new MainForm("", "");
            newForm.Show();
            this.Hide();
        }
    }
}
