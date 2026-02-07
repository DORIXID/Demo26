namespace demo26
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.searchBtn = new System.Windows.Forms.Button();
            this.radioBtnDESC = new System.Windows.Forms.RadioButton();
            this.cathegoryLbl = new System.Windows.Forms.Label();
            this.radioBtnASC = new System.Windows.Forms.RadioButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.backBtn = new System.Windows.Forms.Button();
            this.userLbl = new System.Windows.Forms.Label();
            this.disableCheckBox = new System.Windows.Forms.CheckBox();
            this.createTovarBtn = new System.Windows.Forms.Button();
            this.orderB = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cathegoryCB = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // flowLayoutPanel
            // 
            this.flowLayoutPanel.AutoScroll = true;
            this.flowLayoutPanel.BackColor = System.Drawing.Color.Chartreuse;
            this.flowLayoutPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel.Location = new System.Drawing.Point(12, 12);
            this.flowLayoutPanel.Name = "flowLayoutPanel";
            this.flowLayoutPanel.Size = new System.Drawing.Size(924, 641);
            this.flowLayoutPanel.TabIndex = 0;
            this.flowLayoutPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel_Paint);
            // 
            // searchBox
            // 
            this.searchBox.BackColor = System.Drawing.Color.Chartreuse;
            this.searchBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchBox.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.searchBox.Location = new System.Drawing.Point(947, 255);
            this.searchBox.Name = "searchBox";
            this.searchBox.Size = new System.Drawing.Size(216, 29);
            this.searchBox.TabIndex = 1;
            this.searchBox.TextChanged += new System.EventHandler(this.searchBox_TextChanged);
            // 
            // searchBtn
            // 
            this.searchBtn.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.searchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.searchBtn.Font = new System.Drawing.Font("Times New Roman", 18.25F);
            this.searchBtn.Location = new System.Drawing.Point(947, 290);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(216, 50);
            this.searchBtn.TabIndex = 7;
            this.searchBtn.Text = "Поиск";
            this.searchBtn.UseVisualStyleBackColor = false;
            this.searchBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // radioBtnDESC
            // 
            this.radioBtnDESC.AutoSize = true;
            this.radioBtnDESC.Location = new System.Drawing.Point(948, 66);
            this.radioBtnDESC.Name = "radioBtnDESC";
            this.radioBtnDESC.Size = new System.Drawing.Size(79, 17);
            this.radioBtnDESC.TabIndex = 8;
            this.radioBtnDESC.TabStop = true;
            this.radioBtnDESC.Text = "Убыванию";
            this.radioBtnDESC.UseVisualStyleBackColor = true;
            this.radioBtnDESC.CheckedChanged += new System.EventHandler(this.radioBtnDESC_CheckedChanged);
            // 
            // cathegoryLbl
            // 
            this.cathegoryLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.cathegoryLbl.Location = new System.Drawing.Point(944, 44);
            this.cathegoryLbl.Name = "cathegoryLbl";
            this.cathegoryLbl.Size = new System.Drawing.Size(159, 19);
            this.cathegoryLbl.TabIndex = 6;
            this.cathegoryLbl.Text = "Сортировка по:";
            this.cathegoryLbl.Click += new System.EventHandler(this.cathegoryLbl_Click);
            // 
            // radioBtnASC
            // 
            this.radioBtnASC.AutoSize = true;
            this.radioBtnASC.Location = new System.Drawing.Point(948, 90);
            this.radioBtnASC.Name = "radioBtnASC";
            this.radioBtnASC.Size = new System.Drawing.Size(93, 17);
            this.radioBtnASC.TabIndex = 9;
            this.radioBtnASC.TabStop = true;
            this.radioBtnASC.Text = "Возрастанию";
            this.radioBtnASC.UseVisualStyleBackColor = true;
            this.radioBtnASC.CheckedChanged += new System.EventHandler(this.radioBtnASC_CheckedChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(947, 531);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(126, 126);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // backBtn
            // 
            this.backBtn.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.backBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.backBtn.Font = new System.Drawing.Font("Times New Roman", 18.25F);
            this.backBtn.Location = new System.Drawing.Point(947, 469);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(216, 50);
            this.backBtn.TabIndex = 11;
            this.backBtn.Text = "Назад";
            this.backBtn.UseVisualStyleBackColor = false;
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click);
            // 
            // userLbl
            // 
            this.userLbl.AutoEllipsis = true;
            this.userLbl.Font = new System.Drawing.Font("Times New Roman", 10.25F);
            this.userLbl.Location = new System.Drawing.Point(945, 9);
            this.userLbl.Name = "userLbl";
            this.userLbl.Size = new System.Drawing.Size(220, 35);
            this.userLbl.TabIndex = 12;
            // 
            // disableCheckBox
            // 
            this.disableCheckBox.AutoSize = true;
            this.disableCheckBox.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.disableCheckBox.Location = new System.Drawing.Point(947, 207);
            this.disableCheckBox.Name = "disableCheckBox";
            this.disableCheckBox.Size = new System.Drawing.Size(227, 42);
            this.disableCheckBox.TabIndex = 13;
            this.disableCheckBox.Text = "Исключить отсутствующие \r\nна складе";
            this.disableCheckBox.UseVisualStyleBackColor = true;
            // 
            // createTovarBtn
            // 
            this.createTovarBtn.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.createTovarBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.createTovarBtn.Font = new System.Drawing.Font("Times New Roman", 18.25F);
            this.createTovarBtn.Location = new System.Drawing.Point(947, 359);
            this.createTovarBtn.Name = "createTovarBtn";
            this.createTovarBtn.Size = new System.Drawing.Size(216, 50);
            this.createTovarBtn.TabIndex = 14;
            this.createTovarBtn.Text = "Создать товар";
            this.createTovarBtn.UseVisualStyleBackColor = false;
            this.createTovarBtn.Click += new System.EventHandler(this.createTovarBtn_Click);
            // 
            // orderB
            // 
            this.orderB.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.orderB.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.orderB.Font = new System.Drawing.Font("Times New Roman", 18.25F);
            this.orderB.Location = new System.Drawing.Point(947, 415);
            this.orderB.Name = "orderB";
            this.orderB.Size = new System.Drawing.Size(216, 50);
            this.orderB.TabIndex = 15;
            this.orderB.Text = "Заказы";
            this.orderB.UseVisualStyleBackColor = false;
            this.orderB.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.label1.Location = new System.Drawing.Point(944, 145);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 19);
            this.label1.TabIndex = 16;
            this.label1.Text = "Поиск по:";
            // 
            // cathegoryCB
            // 
            this.cathegoryCB.BackColor = System.Drawing.Color.Chartreuse;
            this.cathegoryCB.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cathegoryCB.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.cathegoryCB.FormattingEnabled = true;
            this.cathegoryCB.Items.AddRange(new object[] {
            "Описанию",
            "Производителю",
            "Поставщику",
            "Категории",
            "Типу"});
            this.cathegoryCB.Location = new System.Drawing.Point(948, 172);
            this.cathegoryCB.Name = "cathegoryCB";
            this.cathegoryCB.Size = new System.Drawing.Size(216, 29);
            this.cathegoryCB.TabIndex = 25;
            this.cathegoryCB.SelectedIndexChanged += new System.EventHandler(this.cathegoryCB_SelectedIndexChanged);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1171, 665);
            this.Controls.Add(this.cathegoryCB);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.orderB);
            this.Controls.Add(this.createTovarBtn);
            this.Controls.Add(this.disableCheckBox);
            this.Controls.Add(this.userLbl);
            this.Controls.Add(this.backBtn);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.radioBtnASC);
            this.Controls.Add(this.radioBtnDESC);
            this.Controls.Add(this.searchBtn);
            this.Controls.Add(this.cathegoryLbl);
            this.Controls.Add(this.searchBox);
            this.Controls.Add(this.flowLayoutPanel);
            this.Name = "MainForm";
            this.Text = "Каталог";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.RadioButton radioBtnDESC;
        public System.Windows.Forms.Label cathegoryLbl;
        private System.Windows.Forms.RadioButton radioBtnASC;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button backBtn;
        public System.Windows.Forms.Label userLbl;
        private System.Windows.Forms.CheckBox disableCheckBox;
        private System.Windows.Forms.Button createTovarBtn;
        private System.Windows.Forms.Button orderB;
        public System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cathegoryCB;
    }
}