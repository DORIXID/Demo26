using Npgsql;
using System;
using System.Windows.Forms;

namespace demo26
{
    public partial class OrdersForm : Form
    {
        private string connString = "host=localhost:5432;database=demo26;username=postgres;password=123456";
        private string role = "";
        private string fio = "";
        public OrdersForm(string role, string fio)
        {
            this.role = role;
            this.fio = fio;
            InitializeComponent();
            LoadOrders();
        }
        //Тут код аналогичный main form, только с другой формой и другими данными, но в целом все должно быть понятно, ереси в коде нет.
        private void LoadOrders()
        {
            flowLayoutPanel.Controls.Clear();

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = @"
                SELECT 
                    orders.id,
                    orders.date_of_order,
                    orders.date_of_delivery,
                    pointofdeliverys.name AS point,
                    users.full_name AS user_name,
                    orderstatuses.name AS status
                FROM orders
                JOIN pointofdeliverys ON pointofdeliverys.id = orders.point_of_delivery_id
                JOIN users ON users.id = orders.user_id
                JOIN orderstatuses ON orderstatuses.id = orders.order_status_id
                ORDER BY orders.id DESC;
            ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int orderId = reader.GetInt32(0);

                        UserControlOrder card = new UserControlOrder();
                        card.orderLbl.Text = orderId.ToString();
                        card.orderDateLbl.Text = "Дата заказа: " + reader.GetDateTime(1).ToShortDateString();
                        card.deliveryDateLbl.Text = "Дата доставки: " + reader.GetDateTime(2).ToShortDateString();
                        card.pointLbl.Text = "Пункт выдачи: " + reader.GetString(3);
                        card.userLbl.Text = "Пользователь: " + reader.GetString(4);
                        card.statusLbl.Text = "Статус: " + reader.GetString(5);

                        // Загружаем товары внутри заказа
                        card.tovarsLbl.Text = LoadOrderTovars(orderId);

                        flowLayoutPanel.Controls.Add(card);
                    }
                }
            }
        }

        private string LoadOrderTovars(int orderId)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = "SELECT tovar_id, quantity FROM ordertovars WHERE oder_id = @id";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", orderId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        string result = "";

                        while (reader.Read())
                        {
                            result += result + $"{reader.GetString(0)} — {reader.GetInt32(1)} шт.   ";
                        }

                        return result;
                    }
                }
            }
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void backBtn_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            MainForm newForm = new MainForm(role, fio);
            newForm.Show();
        }

        private void createOrderBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddOrderForm newForm = new AddOrderForm(role, fio);
            newForm.Show();
        }
    }

}
