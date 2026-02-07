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
    public partial class AddOrderForm : Form
    {
        //Тут происходят страшные вещи из за нормализации бд(из за промежуточных таблиц), сам уже не помню как тут что работает, но когда джон гайд выпустит
        //потренируюсь еще, но уже с нормпльным кодом, а пока так
        private string connString = "host=localhost:5432;database=demo26;username=postgres;password=123456";
        private string role = "";
        private string fio = "";

        public AddOrderForm(string role, string fio)
        {
            this.role = role;
            this.fio = fio;
            InitializeComponent();
            LoadDictionaries();
        }

        private void LoadDictionaries()
        {
            LoadDictionary(userCB, "users", "id", "full_name");
            LoadDictionary(statusCB, "orderstatuses", "id", "name");
            LoadDictionary(pointCB, "pointofdeliverys", "id", "name");
            LoadDictionary(tovarCB, "tovars", "article", "article");
        }

        private void LoadDictionary(ComboBox combo, string table, string value, string display)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = $"SELECT {value}, {display} FROM {table} ORDER BY {display}";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    var list = new List<dynamic>();
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            Id = reader.GetValue(0),
                            Name = reader.GetString(1)
                        });
                    }

                    combo.DataSource = list;
                    combo.DisplayMember = "Name";
                    combo.ValueMember = "Id";
                }
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int orderId = CreateOrder();
                AddOrderTovar(orderId);

                MessageBox.Show("Заказ успешно создан");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private int CreateOrder()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = @"
                INSERT INTO orders (date_of_order, date_of_delivery, point_of_delivery_id, user_id, code, order_status_id)
                VALUES (@orderDate, @deliveryDate, @point, @user, @code, @status)
                RETURNING id;
            ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@orderDate", dateOrderPicker.Value.Date);
                    cmd.Parameters.AddWithValue("@deliveryDate", dateDeliveryPicker.Value.Date);
                    cmd.Parameters.AddWithValue("@point", (int)pointCB.SelectedValue);
                    cmd.Parameters.AddWithValue("@user", (int)userCB.SelectedValue);
                    cmd.Parameters.AddWithValue("@code", codeTB.Text);
                    cmd.Parameters.AddWithValue("@status", (int)statusCB.SelectedValue);

                    return (int)cmd.ExecuteScalar();
                }
            }
        }

        private void AddOrderTovar(int orderId)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = @"
                INSERT INTO ordertovars (oder_id, tovar_id, quantity)
                VALUES (@orderId, @tovar, @quantity);
            ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    cmd.Parameters.AddWithValue("@tovar", tovarCB.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@quantity", int.Parse(quantityTB.Text));

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void backBtn_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            MainForm ordersForm = new MainForm(role, fio);
            ordersForm.Show();
        }

        private void codeTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }

}
