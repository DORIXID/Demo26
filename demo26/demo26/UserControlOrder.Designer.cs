namespace demo26
{
    partial class UserControlOrder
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
            this.orderLbl = new System.Windows.Forms.Label();
            this.orderDateLbl = new System.Windows.Forms.Label();
            this.deliveryDateLbl = new System.Windows.Forms.Label();
            this.pointLbl = new System.Windows.Forms.Label();
            this.userLbl = new System.Windows.Forms.Label();
            this.statusLbl = new System.Windows.Forms.Label();
            this.tovarsLbl = new System.Windows.Forms.Label();
            this.deleteB = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // orderLbl
            // 
            this.orderLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.orderLbl.Location = new System.Drawing.Point(16, 10);
            this.orderLbl.Name = "orderLbl";
            this.orderLbl.Size = new System.Drawing.Size(245, 19);
            this.orderLbl.TabIndex = 5;
            // 
            // orderDateLbl
            // 
            this.orderDateLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.orderDateLbl.Location = new System.Drawing.Point(16, 46);
            this.orderDateLbl.Name = "orderDateLbl";
            this.orderDateLbl.Size = new System.Drawing.Size(245, 19);
            this.orderDateLbl.TabIndex = 6;
            // 
            // deliveryDateLbl
            // 
            this.deliveryDateLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.deliveryDateLbl.Location = new System.Drawing.Point(16, 80);
            this.deliveryDateLbl.Name = "deliveryDateLbl";
            this.deliveryDateLbl.Size = new System.Drawing.Size(245, 19);
            this.deliveryDateLbl.TabIndex = 7;
            // 
            // pointLbl
            // 
            this.pointLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.pointLbl.Location = new System.Drawing.Point(16, 110);
            this.pointLbl.Name = "pointLbl";
            this.pointLbl.Size = new System.Drawing.Size(245, 19);
            this.pointLbl.TabIndex = 8;
            this.pointLbl.Click += new System.EventHandler(this.pointLbl_Click);
            // 
            // userLbl
            // 
            this.userLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.userLbl.Location = new System.Drawing.Point(267, 10);
            this.userLbl.Name = "userLbl";
            this.userLbl.Size = new System.Drawing.Size(245, 19);
            this.userLbl.TabIndex = 9;
            this.userLbl.Click += new System.EventHandler(this.label1_Click);
            // 
            // statusLbl
            // 
            this.statusLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.statusLbl.Location = new System.Drawing.Point(267, 46);
            this.statusLbl.Name = "statusLbl";
            this.statusLbl.Size = new System.Drawing.Size(245, 19);
            this.statusLbl.TabIndex = 10;
            // 
            // tovarsLbl
            // 
            this.tovarsLbl.Font = new System.Drawing.Font("Times New Roman", 12.25F);
            this.tovarsLbl.Location = new System.Drawing.Point(267, 80);
            this.tovarsLbl.Name = "tovarsLbl";
            this.tovarsLbl.Size = new System.Drawing.Size(458, 56);
            this.tovarsLbl.TabIndex = 11;
            // 
            // deleteB
            // 
            this.deleteB.BackColor = System.Drawing.Color.MediumSpringGreen;
            this.deleteB.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.deleteB.Font = new System.Drawing.Font("Times New Roman", 18.25F);
            this.deleteB.Location = new System.Drawing.Point(528, 15);
            this.deleteB.Name = "deleteB";
            this.deleteB.Size = new System.Drawing.Size(197, 50);
            this.deleteB.TabIndex = 24;
            this.deleteB.Text = "Удалить";
            this.deleteB.UseVisualStyleBackColor = false;
            this.deleteB.Click += new System.EventHandler(this.deleteB_Click);
            // 
            // UserControlOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.deleteB);
            this.Controls.Add(this.tovarsLbl);
            this.Controls.Add(this.statusLbl);
            this.Controls.Add(this.userLbl);
            this.Controls.Add(this.pointLbl);
            this.Controls.Add(this.deliveryDateLbl);
            this.Controls.Add(this.orderDateLbl);
            this.Controls.Add(this.orderLbl);
            this.Name = "UserControlOrder";
            this.Size = new System.Drawing.Size(738, 148);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label orderLbl;
        public System.Windows.Forms.Label orderDateLbl;
        public System.Windows.Forms.Label deliveryDateLbl;
        public System.Windows.Forms.Label pointLbl;
        public System.Windows.Forms.Label userLbl;
        public System.Windows.Forms.Label statusLbl;
        public System.Windows.Forms.Label tovarsLbl;
        private System.Windows.Forms.Button deleteB;
    }
}
