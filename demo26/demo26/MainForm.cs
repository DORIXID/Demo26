using Npgsql;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace demo26
{
    public partial class MainForm : Form
    {
        private string connString = "host=localhost:5432;database=demo26;username=postgres;password=123456";
        private string role = "";
        private string fio = "";
        public MainForm(string role, string fio)
        {
            this.role = role;
            this.fio = fio;
            InitializeComponent();
            LoadCatalog();        }

        //Загружаем каталог товаров в зависимости от роли пользователя, сортируем и фильтруем
        private void LoadCatalog()
        {
            flowLayoutPanel.Controls.Clear();
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                //Тут настраиваем видимость элементов управления в зависимости от роли пользователя (криво, но работает, на демо лучше сделаю)
                if (this.role == "")
                {
                    this.searchBtn.Visible = false;
                    this.radioBtnASC.Visible = false;
                    this.radioBtnDESC.Visible = false;
                    this.cathegoryLbl.Visible = false;
                    this.searchBox.Visible = false;
                    this.orderB.Visible = false;
                    this.cathegoryLbl.Visible = false;
                    this.createTovarBtn.Visible = false;
                    this.disableCheckBox.Visible = false;
                    this.userLbl.Text = "Роль: Гость";
                }
                else if (this.role == "Авторизированный клиент")
                {
                    this.searchBtn.Visible = false;
                    this.radioBtnASC.Visible = false;
                    this.radioBtnDESC.Visible = false;
                    this.cathegoryLbl.Visible = false;
                    this.searchBox.Visible = false;
                    this.orderB.Visible = false;
                    this.cathegoryLbl.Visible = false;
                    this.createTovarBtn.Visible = false;
                    this.disableCheckBox.Visible = false;
                    this.userLbl.Text = "Роль: \nАвторизованный клиент";
                }
                else
                {
                    this.userLbl.Text = fio + "\nРоль:" + role;
                }
                string sort = radioBtnASC.Checked ? "ASC" : "DESC";
                string filter = disableCheckBox.Checked ? " AND tovars.count > 0" : "";
                string search = "";

                //Тут настраиваем по какому полю будет происходить поиск в зависимости от выбранного пункта в комбобоксе
                switch (cathegoryCB.SelectedIndex)
                {
                    case -1:
                        search = "descryption";
                        break;
                    case 0:
                        search = "descryption";
                        break;
                    case 1:
                        search = "proizvoditels.name";
                        break;
                    case 2:
                        search = "postavshiks.name";
                        break;
                    case 3:
                        search = "tovarcathegories.name";
                        break;
                    case 4:
                        search = "tovartypes.name";
                        break;
                }
                string query = $@"SELECT article, 
                                    tovartypes.name AS tovar_type, 
                                    cost, 
                                    postavshiks.name AS postavshik , 
                                    proizvoditels.name AS proizvoditel, 
                                    tovarcathegories.name AS tovarcathegorie, 
                                    discount, 
                                    count, 
                                    descryption,
                                    photo
	                                FROM public.tovars
	                                JOIN tovartypes ON tovartypes.id = tovars.tovar_type_id
	                                JOIN unitofmeasure ON unitofmeasure.id = tovars.unitofmeasure_id
	                                JOIN public.postavshiks ON postavshiks.id = tovars.postavshik_id
	                                JOIN proizvoditels ON proizvoditels.id = tovars.proizvoditel_id
	                                JOIN tovarcathegories ON tovarcathegories.id = tovars.tovar_cathegory_id
	                                WHERE {search} ILIKE @searched{filter}
	                                ORDER BY count {sort}";
                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    //Тут распихиваем данные из БД по элементам управления на панели(userControl), а также настраиваем их вид в зависимости от данных
                    cmd.Parameters.AddWithValue("@searched", "%" + searchBox.Text + "%");
                    var reader = cmd.ExecuteReader();
                    while(reader.Read())
                    {
                        UserControlMain panel = new UserControlMain();
                        panel.articleLbl.Text = (reader.GetString(0));
                        panel.tovarTypeLbl.Text = "|    Тип: " + reader.GetString(1);
                        panel.costLbl.Text = reader.GetInt32(2).ToString();
                        panel.discountLbl.Font = new Font("Times New Roman", 12, FontStyle.Bold);
                        panel.costLbl.Font = new Font("Times New Roman", 12, FontStyle.Strikeout);
                        panel.costLbl.ForeColor = Color.Red;
                        panel.newCostLbl.Text = (reader.GetInt32(2) - reader.GetInt32(2) / 100 * reader.GetInt32(6)).ToString();
                        panel.postavshikLbl.Text = "Поставщик: " + reader.GetString(3);
                        panel.proizvoditelLbl.Text = "Производитель: " + reader.GetString(4);
                        panel.cathegoryLbl.Text = "Категория: " + reader.GetString(5);
                        panel.discountLbl.Text = "Скидка: " + reader.GetInt32(6).ToString() + "%";
                        if (reader.GetInt32(6) > 15)
                        {
                            panel.ForeColor = Color.SeaGreen;
                        }
                        panel.countLbl.Text = "Количество: " + reader.GetInt32(7).ToString();
                        if (reader.GetInt32(7) < 1) {
                            panel.ForeColor = Color.Blue;
                        }
                        panel.discryptionLbl.Text = "Описание: " + reader.GetString(8);
                        try
                        {
                            panel.pictureBox.Image = Image.FromFile("Z:\\PROJECTS\\demoEkz\\demo26\\ПУ\\Модуль 1\\importTrue\\" + reader.GetString(9));
                        }
                        catch
                        {
                            panel.pictureBox.Image = Image.FromFile("Z:\\PROJECTS\\demoEkz\\demo26\\ПУ\\Модуль 1\\importTrue\\picture.png");
                        }
                        if (this.role == "Администратор")
                        {
                            panel.editBtn.Visible = true;
                            panel.deleteBtn.Visible = true;
                        }
                        flowLayoutPanel.Controls.Add(panel);
                    }

                }
            }

        }
        //Здесь просто пустышки, чтобы не ругалось, что обработчики событий не используются(мне лень по событиям бегать что бы убрать)

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadCatalog();
        }

        private void radioBtnASC_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioBtnDESC_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cathegoryLbl_Click(object sender, EventArgs e)
        {

        }

        //Переходы между формами
        private void backBtn_Click(object sender, EventArgs e)
        {
            LoginForm newForm = new LoginForm();
            newForm.Show();
            this.Hide();
        }

        private void createTovarBtn_Click(object sender, EventArgs e)
        {
            EditTovarForm editForm = new EditTovarForm("", false);
            editForm.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            OrdersForm ordersForm = new OrdersForm(role, fio);
            ordersForm.Show();
        }

        private void searchBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void cathegoryCB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
