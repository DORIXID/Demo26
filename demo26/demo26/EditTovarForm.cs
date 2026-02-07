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
    //Тут я тоже не помню, что происходит
    public partial class EditTovarForm : Form
    {
        private string connString = "host=localhost:5432;username=postgres;database=demo26;password=123456";
        private string article;
        private bool isEditForm = true;

        public EditTovarForm(string article, bool isEditForm)
        {
            InitializeComponent();
            this.article = article;
            this.isEditForm = isEditForm;
            LoadAllDictionaries(); 
            if (isEditForm)
            {
                LoadTovarData();      
            }
            else
            {
                this.Text = "Создание нового товара";
                saveBtn.Text = "Создать";
            }
        }

        private void LoadDictionary(ComboBox combo, string tableName)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = $"SELECT id, name FROM {tableName} ORDER BY name";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    var list = new List<dynamic>();
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }

                    combo.DataSource = list;
                    combo.DisplayMember = "Name";
                    combo.ValueMember = "Id";
                }
            }
        }

        private void LoadAllDictionaries()
        {
            LoadDictionary(typeCB, "tovartypes");
            LoadDictionary(postavshikCB, "postavshiks");
            LoadDictionary(proizvoditelCB, "proizvoditels");
            LoadDictionary(cathegoryCB, "tovarcathegories");
        }

        private void LoadTovarData()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sql = @"
                SELECT article, tovar_type_id, cost, postavshik_id, proizvoditel_id,
                       tovar_cathegory_id, discount, count, descryption, photo
                FROM tovars
                WHERE article = @article;
            ";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@article", article);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            articleTB.Text = reader.GetString(0);
                            costTB.Text = reader.GetInt32(2).ToString();
                            discountTB.Text = reader.GetInt32(6).ToString();
                            countTB.Text = reader.GetInt32(7).ToString();
                            descryptionTB.Text = reader.GetString(8);
                            try {
                                imageTB.Text = reader.GetString(9);
                            } catch
                            {
                                imageTB.Text = "";
                            }

                            typeCB.SelectedValue = reader.GetInt32(1);
                            postavshikCB.SelectedValue = reader.GetInt32(3);
                            proizvoditelCB.SelectedValue = reader.GetInt32(4);
                            cathegoryCB.SelectedValue = reader.GetInt32(5);
                        }
                    }
                }
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (isEditForm)
            {
                EditTovar();
            }
            else
            {
                CreateNewTovar();
                this.Close();
            }
        }

        private void EditTovar()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string sql = @"
                    UPDATE tovars SET
                        tovar_type_id = @type,
                        cost = @cost,
                        postavshik_id = @postavshik,
                        proizvoditel_id = @proizvoditel,
                        tovar_cathegory_id = @category,
                        discount = @discount,
                        count = @count,
                        descryption = @descryption,
                        photo = @photo
                    WHERE article = @article;
                ";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@article", article);
                        cmd.Parameters.AddWithValue("@type", (int)typeCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@cost", int.Parse(costTB.Text));
                        cmd.Parameters.AddWithValue("@postavshik", (int)postavshikCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@proizvoditel", (int)proizvoditelCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@category", (int)cathegoryCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@discount", int.Parse(discountTB.Text));
                        cmd.Parameters.AddWithValue("@count", int.Parse(countTB.Text));
                        cmd.Parameters.AddWithValue("@descryption", descryptionTB.Text);
                        cmd.Parameters.AddWithValue("@photo", imageTB.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Сохранено");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void CreateNewTovar()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string sql = @"
                INSERT INTO tovars 
                (article, tovar_type_id, unitofmeasure_id, cost, postavshik_id, 
                 proizvoditel_id, tovar_cathegory_id, discount, count, descryption, photo)
                VALUES
                (@article, @type, @unit, @cost, @postavshik, 
                 @proizvoditel, @category, @discount, @count, @descryption, @photo);
            ";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@article", Guid.NewGuid().ToString());
                        cmd.Parameters.AddWithValue("@type", (int)typeCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@unit", 1);
                        cmd.Parameters.AddWithValue("@postavshik", (int)postavshikCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@proizvoditel", (int)proizvoditelCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@category", (int)cathegoryCB.SelectedValue);
                        cmd.Parameters.AddWithValue("@cost", int.Parse(costTB.Text));
                        cmd.Parameters.AddWithValue("@discount", int.Parse(discountTB.Text));
                        cmd.Parameters.AddWithValue("@count", int.Parse(countTB.Text));
                        cmd.Parameters.AddWithValue("@descryption", descryptionTB.Text);
                        cmd.Parameters.AddWithValue("@photo", imageTB.Text);

                        int rows = cmd.ExecuteNonQuery(); if (rows == 0) { MessageBox.Show("INSERT не выполнился — строка не создана"); }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании товара:\n" + ex.Message);
            }
        }


        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EditTovarForm_Load(object sender, EventArgs e)
        {

        }
    }

}
