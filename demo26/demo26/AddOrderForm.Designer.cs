namespace demo26
{
    partial class AddOrderForm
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
            this.quantityTB = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.codeTB = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.userCB = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.pointCB = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tovarCB = new System.Windows.Forms.ComboBox();
            this.lable = new System.Windows.Forms.Label();
            this.statusCB = new System.Windows.Forms.ComboBox();
            this.backBtn = new System.Windows.Forms.Button();
            this.saveBtn = new System.Windows.Forms.Button();
            this.cathegoryLbl = new System.Windows.Forms.Label();
            this.dateOrderPicker = new System.Windows.Forms.DateTimePicker();
            this.dateDeliveryPicker = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // quantityTB
            // 
            this.quantityTB.BackColor = System.Drawing.Color.Chartreuse;
            this.quantityTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.quantityTB.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.quantityTB.Location = new System.Drawing.Point(616, 102);
            this.quantityTB.Name = "quantityTB";
            this.quantityTB.Size = new System.Drawing.Size(173, 29);
            this.quantityTB.TabIndex = 54;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.label8.Location = new System.Drawing.Point(616, 80);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(159, 19);
            this.label8.TabIndex = 53;
            this.label8.Text = "Количество";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.label6.Location = new System.Drawing.Point(395, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(159, 19);
            this.label6.TabIndex = 49;
            this.label6.Text = "Дата заказа";
            // 
            // codeTB
            // 
            this.codeTB.BackColor = System.Drawing.Color.Chartreuse;
            this.codeTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.codeTB.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.codeTB.Location = new System.Drawing.Point(616, 171);
            this.codeTB.Name = "codeTB";
            this.codeTB.Size = new System.Drawing.Size(173, 29);
            this.codeTB.TabIndex = 48;
            this.codeTB.TextChanged += new System.EventHandler(this.codeTB_TextChanged);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.label5.Location = new System.Drawing.Point(612, 148);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(159, 19);
            this.label5.TabIndex = 47;
            this.label5.Text = "Код для получения";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // userCB
            // 
            this.userCB.BackColor = System.Drawing.Color.Chartreuse;
            this.userCB.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.userCB.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.userCB.FormattingEnabled = true;
            this.userCB.Location = new System.Drawing.Point(49, 35);
            this.userCB.Name = "userCB";
            this.userCB.Size = new System.Drawing.Size(329, 29);
            this.userCB.TabIndex = 46;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.label4.Location = new System.Drawing.Point(49, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(159, 19);
            this.label4.TabIndex = 45;
            this.label4.Text = "Пользователь";
            // 
            // pointCB
            // 
            this.pointCB.BackColor = System.Drawing.Color.Chartreuse;
            this.pointCB.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.pointCB.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.pointCB.FormattingEnabled = true;
            this.pointCB.Location = new System.Drawing.Point(49, 170);
            this.pointCB.Name = "pointCB";
            this.pointCB.Size = new System.Drawing.Size(550, 29);
            this.pointCB.TabIndex = 44;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.label3.Location = new System.Drawing.Point(49, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(159, 19);
            this.label3.TabIndex = 43;
            this.label3.Text = "Пункт выдачи";
            // 
            // tovarCB
            // 
            this.tovarCB.BackColor = System.Drawing.Color.Chartreuse;
            this.tovarCB.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.tovarCB.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.tovarCB.FormattingEnabled = true;
            this.tovarCB.Location = new System.Drawing.Point(616, 34);
            this.tovarCB.Name = "tovarCB";
            this.tovarCB.Size = new System.Drawing.Size(173, 29);
            this.tovarCB.TabIndex = 42;
            // 
            // lable
            // 
            this.lable.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.lable.Location = new System.Drawing.Point(616, 12);
            this.lable.Name = "lable";
            this.lable.Size = new System.Drawing.Size(159, 19);
            this.lable.TabIndex = 41;
            this.lable.Text = "Товар";
            // 
            // statusCB
            // 
            this.statusCB.BackColor = System.Drawing.Color.Chartreuse;
            this.statusCB.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.statusCB.Font = new System.Drawing.Font("Times New Roman", 14.25F);
            this.statusCB.FormattingEnabled = true;
            this.statusCB.Location = new System.Drawing.Point(49, 93);
            this.statusCB.Name = "statusCB";
            this.statusCB.Size = new System.Drawing.Size(329, 29);
            this.statusCB.TabIndex = 39;
            // 
            // backBtn
            // 
            this.backBtn.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.backBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.backBtn.Font = new System.Drawing.Font("Times New Roman", 18.25F);
            this.backBtn.Location = new System.Drawing.Point(49, 225);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(151, 50);
            this.backBtn.TabIndex = 38;
            this.backBtn.Text = "Назад";
            this.backBtn.UseVisualStyleBackColor = false;
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click_1);
            // 
            // saveBtn
            // 
            this.saveBtn.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.saveBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.saveBtn.Font = new System.Drawing.Font("Times New Roman", 18.25F);
            this.saveBtn.Location = new System.Drawing.Point(637, 225);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(151, 50);
            this.saveBtn.TabIndex = 37;
            this.saveBtn.Text = "Сохранить";
            this.saveBtn.UseVisualStyleBackColor = false;
            this.saveBtn.Click += new System.EventHandler(this.saveBtn_Click);
            // 
            // cathegoryLbl
            // 
            this.cathegoryLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.cathegoryLbl.Location = new System.Drawing.Point(49, 71);
            this.cathegoryLbl.Name = "cathegoryLbl";
            this.cathegoryLbl.Size = new System.Drawing.Size(272, 19);
            this.cathegoryLbl.TabIndex = 36;
            this.cathegoryLbl.Text = "Статус";
            // 
            // dateOrderPicker
            // 
            this.dateOrderPicker.CalendarForeColor = System.Drawing.Color.Chartreuse;
            this.dateOrderPicker.CalendarMonthBackground = System.Drawing.Color.Chartreuse;
            this.dateOrderPicker.CalendarTitleForeColor = System.Drawing.Color.Chartreuse;
            this.dateOrderPicker.Location = new System.Drawing.Point(399, 37);
            this.dateOrderPicker.Name = "dateOrderPicker";
            this.dateOrderPicker.Size = new System.Drawing.Size(200, 20);
            this.dateOrderPicker.TabIndex = 55;
            // 
            // dateDeliveryPicker
            // 
            this.dateDeliveryPicker.CalendarForeColor = System.Drawing.Color.Chartreuse;
            this.dateDeliveryPicker.CalendarMonthBackground = System.Drawing.Color.Chartreuse;
            this.dateDeliveryPicker.CalendarTitleForeColor = System.Drawing.Color.Chartreuse;
            this.dateDeliveryPicker.Location = new System.Drawing.Point(399, 102);
            this.dateDeliveryPicker.Name = "dateDeliveryPicker";
            this.dateDeliveryPicker.Size = new System.Drawing.Size(200, 20);
            this.dateDeliveryPicker.TabIndex = 57;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.label1.Location = new System.Drawing.Point(395, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 19);
            this.label1.TabIndex = 56;
            this.label1.Text = "Дата доставки";
            // 
            // AddOrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(836, 305);
            this.Controls.Add(this.dateDeliveryPicker);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dateOrderPicker);
            this.Controls.Add(this.quantityTB);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.codeTB);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.userCB);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pointCB);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tovarCB);
            this.Controls.Add(this.lable);
            this.Controls.Add(this.statusCB);
            this.Controls.Add(this.backBtn);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.cathegoryLbl);
            this.Name = "AddOrderForm";
            this.Text = "Добавление заказа";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox quantityTB;
        public System.Windows.Forms.Label label8;
        public System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox codeTB;
        public System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox userCB;
        public System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox pointCB;
        public System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox tovarCB;
        public System.Windows.Forms.Label lable;
        private System.Windows.Forms.ComboBox statusCB;
        private System.Windows.Forms.Button backBtn;
        private System.Windows.Forms.Button saveBtn;
        public System.Windows.Forms.Label cathegoryLbl;
        private System.Windows.Forms.DateTimePicker dateOrderPicker;
        private System.Windows.Forms.DateTimePicker dateDeliveryPicker;
        public System.Windows.Forms.Label label1;
    }
}