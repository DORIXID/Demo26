namespace demo26
{
    partial class UserControlMain
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.articleLbl = new System.Windows.Forms.Label();
            this.tovarTypeLbl = new System.Windows.Forms.Label();
            this.costLbl = new System.Windows.Forms.Label();
            this.postavshikLbl = new System.Windows.Forms.Label();
            this.proizvoditelLbl = new System.Windows.Forms.Label();
            this.cathegoryLbl = new System.Windows.Forms.Label();
            this.discountLbl = new System.Windows.Forms.Label();
            this.countLbl = new System.Windows.Forms.Label();
            this.discryptionLbl = new System.Windows.Forms.Label();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.newCostLbl = new System.Windows.Forms.Label();
            this.editBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // articleLbl
            // 
            this.articleLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.articleLbl.Location = new System.Drawing.Point(280, 112);
            this.articleLbl.Name = "articleLbl";
            this.articleLbl.Size = new System.Drawing.Size(176, 19);
            this.articleLbl.TabIndex = 0;
            this.articleLbl.Click += new System.EventHandler(this.articleLbl_Click);
            // 
            // tovarTypeLbl
            // 
            this.tovarTypeLbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tovarTypeLbl.Location = new System.Drawing.Point(371, 17);
            this.tovarTypeLbl.Name = "tovarTypeLbl";
            this.tovarTypeLbl.Size = new System.Drawing.Size(238, 19);
            this.tovarTypeLbl.TabIndex = 1;
            this.tovarTypeLbl.Text = "Тип товара:";
            // 
            // costLbl
            // 
            this.costLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.costLbl.Location = new System.Drawing.Point(247, 36);
            this.costLbl.Name = "costLbl";
            this.costLbl.Size = new System.Drawing.Size(56, 19);
            this.costLbl.TabIndex = 2;
            // 
            // postavshikLbl
            // 
            this.postavshikLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.postavshikLbl.Location = new System.Drawing.Point(198, 93);
            this.postavshikLbl.Name = "postavshikLbl";
            this.postavshikLbl.Size = new System.Drawing.Size(245, 19);
            this.postavshikLbl.TabIndex = 3;
            this.postavshikLbl.Text = "Поставщик:";
            this.postavshikLbl.Click += new System.EventHandler(this.postavshikLbl_Click);
            // 
            // proizvoditelLbl
            // 
            this.proizvoditelLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.proizvoditelLbl.Location = new System.Drawing.Point(198, 55);
            this.proizvoditelLbl.Name = "proizvoditelLbl";
            this.proizvoditelLbl.Size = new System.Drawing.Size(245, 19);
            this.proizvoditelLbl.TabIndex = 4;
            this.proizvoditelLbl.Text = "Производитель:";
            this.proizvoditelLbl.Click += new System.EventHandler(this.proizvoditelLbl_Click);
            // 
            // cathegoryLbl
            // 
            this.cathegoryLbl.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.cathegoryLbl.Location = new System.Drawing.Point(198, 17);
            this.cathegoryLbl.Name = "cathegoryLbl";
            this.cathegoryLbl.Size = new System.Drawing.Size(167, 19);
            this.cathegoryLbl.TabIndex = 5;
            this.cathegoryLbl.Text = "Категория:";
            // 
            // discountLbl
            // 
            this.discountLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.discountLbl.Location = new System.Drawing.Point(707, 17);
            this.discountLbl.Name = "discountLbl";
            this.discountLbl.Size = new System.Drawing.Size(158, 19);
            this.discountLbl.TabIndex = 6;
            this.discountLbl.Text = "Скидка:";
            // 
            // countLbl
            // 
            this.countLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.countLbl.Location = new System.Drawing.Point(198, 74);
            this.countLbl.Name = "countLbl";
            this.countLbl.Size = new System.Drawing.Size(191, 19);
            this.countLbl.TabIndex = 7;
            this.countLbl.Text = "Количество:";
            this.countLbl.Click += new System.EventHandler(this.countLbl_Click);
            // 
            // discryptionLbl
            // 
            this.discryptionLbl.AutoEllipsis = true;
            this.discryptionLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.discryptionLbl.Location = new System.Drawing.Point(198, 131);
            this.discryptionLbl.Name = "discryptionLbl";
            this.discryptionLbl.Size = new System.Drawing.Size(501, 74);
            this.discryptionLbl.TabIndex = 8;
            this.discryptionLbl.Text = "Описание:";
            // 
            // pictureBox
            // 
            this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox.Location = new System.Drawing.Point(13, 17);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(179, 179);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox.TabIndex = 9;
            this.pictureBox.TabStop = false;
            this.pictureBox.Click += new System.EventHandler(this.pictureBox_Click);
            // 
            // newCostLbl
            // 
            this.newCostLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.newCostLbl.Location = new System.Drawing.Point(309, 36);
            this.newCostLbl.Name = "newCostLbl";
            this.newCostLbl.Size = new System.Drawing.Size(51, 19);
            this.newCostLbl.TabIndex = 10;
            // 
            // editBtn
            // 
            this.editBtn.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.editBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.editBtn.Location = new System.Drawing.Point(711, 47);
            this.editBtn.Name = "editBtn";
            this.editBtn.Size = new System.Drawing.Size(162, 35);
            this.editBtn.TabIndex = 11;
            this.editBtn.Text = "Редактировать";
            this.editBtn.UseVisualStyleBackColor = false;
            this.editBtn.Visible = false;
            this.editBtn.Click += new System.EventHandler(this.editBtn_Click);
            // 
            // deleteBtn
            // 
            this.deleteBtn.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.deleteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.25F);
            this.deleteBtn.Location = new System.Drawing.Point(711, 88);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(162, 35);
            this.deleteBtn.TabIndex = 12;
            this.deleteBtn.Text = "Удалить";
            this.deleteBtn.UseVisualStyleBackColor = false;
            this.deleteBtn.Visible = false;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.label1.Location = new System.Drawing.Point(198, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 19);
            this.label1.TabIndex = 13;
            this.label1.Text = "Цена:";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.label2.Location = new System.Drawing.Point(198, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 19);
            this.label2.TabIndex = 14;
            this.label2.Text = "Артикул:";
            // 
            // UserControlMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.editBtn);
            this.Controls.Add(this.newCostLbl);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.discryptionLbl);
            this.Controls.Add(this.countLbl);
            this.Controls.Add(this.discountLbl);
            this.Controls.Add(this.cathegoryLbl);
            this.Controls.Add(this.proizvoditelLbl);
            this.Controls.Add(this.postavshikLbl);
            this.Controls.Add(this.costLbl);
            this.Controls.Add(this.tovarTypeLbl);
            this.Controls.Add(this.articleLbl);
            this.Name = "UserControlMain";
            this.Size = new System.Drawing.Size(889, 214);
            this.Load += new System.EventHandler(this.UserControlMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label articleLbl;
        public System.Windows.Forms.Label tovarTypeLbl;
        public System.Windows.Forms.Label costLbl;
        public System.Windows.Forms.Label postavshikLbl;
        public System.Windows.Forms.Label proizvoditelLbl;
        public System.Windows.Forms.Label cathegoryLbl;
        public System.Windows.Forms.Label discountLbl;
        public System.Windows.Forms.Label countLbl;
        public System.Windows.Forms.Label discryptionLbl;
        public System.Windows.Forms.PictureBox pictureBox;
        public System.Windows.Forms.Label newCostLbl;
        public System.Windows.Forms.Button editBtn;
        public System.Windows.Forms.Button deleteBtn;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label2;
    }
}
