namespace KR_3
{
    partial class FormWay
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
            this.Cancel = new System.Windows.Forms.Button();
            this.OK = new System.Windows.Forms.Button();
            this.StartWay = new System.Windows.Forms.Label();
            this.EndWay = new System.Windows.Forms.Label();
            this.NumberWay = new System.Windows.Forms.Label();
            this.StartW = new System.Windows.Forms.TextBox();
            this.EndW = new System.Windows.Forms.TextBox();
            this.NumberW = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Cancel
            // 
            this.Cancel.Location = new System.Drawing.Point(137, 123);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(75, 23);
            this.Cancel.TabIndex = 0;
            this.Cancel.Text = "Отмена";
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // OK
            // 
            this.OK.Location = new System.Drawing.Point(19, 123);
            this.OK.Name = "OK";
            this.OK.Size = new System.Drawing.Size(75, 23);
            this.OK.TabIndex = 1;
            this.OK.Text = "OK";
            this.OK.UseVisualStyleBackColor = true;
            this.OK.Click += new System.EventHandler(this.OK_Click);
            // 
            // StartWay
            // 
            this.StartWay.AutoSize = true;
            this.StartWay.Location = new System.Drawing.Point(16, 13);
            this.StartWay.Name = "StartWay";
            this.StartWay.Size = new System.Drawing.Size(95, 13);
            this.StartWay.TabIndex = 2;
            this.StartWay.Text = "Начальный пункт";
            this.StartWay.Click += new System.EventHandler(this.label1_Click);
            // 
            // EndWay
            // 
            this.EndWay.AutoSize = true;
            this.EndWay.Location = new System.Drawing.Point(16, 46);
            this.EndWay.Name = "EndWay";
            this.EndWay.Size = new System.Drawing.Size(88, 13);
            this.EndWay.TabIndex = 3;
            this.EndWay.Text = "Конечный пункт";
            // 
            // NumberWay
            // 
            this.NumberWay.AutoSize = true;
            this.NumberWay.Location = new System.Drawing.Point(16, 83);
            this.NumberWay.Name = "NumberWay";
            this.NumberWay.Size = new System.Drawing.Size(94, 13);
            this.NumberWay.TabIndex = 4;
            this.NumberWay.Text = "Номер маршрута";
            // 
            // StartW
            // 
            this.StartW.Location = new System.Drawing.Point(128, 13);
            this.StartW.Name = "StartW";
            this.StartW.Size = new System.Drawing.Size(100, 20);
            this.StartW.TabIndex = 5;
            this.StartW.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // EndW
            // 
            this.EndW.Location = new System.Drawing.Point(128, 46);
            this.EndW.Name = "EndW";
            this.EndW.Size = new System.Drawing.Size(100, 20);
            this.EndW.TabIndex = 6;
            // 
            // NumberW
            // 
            this.NumberW.Location = new System.Drawing.Point(128, 83);
            this.NumberW.Name = "NumberW";
            this.NumberW.Size = new System.Drawing.Size(100, 20);
            this.NumberW.TabIndex = 7;
            // 
            // FormWay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(245, 159);
            this.Controls.Add(this.NumberW);
            this.Controls.Add(this.EndW);
            this.Controls.Add(this.StartW);
            this.Controls.Add(this.NumberWay);
            this.Controls.Add(this.EndWay);
            this.Controls.Add(this.StartWay);
            this.Controls.Add(this.OK);
            this.Controls.Add(this.Cancel);
            this.Name = "FormWay";
            this.Text = "Форма заполнения";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.Button OK;
        private System.Windows.Forms.Label StartWay;
        private System.Windows.Forms.Label EndWay;
        private System.Windows.Forms.Label NumberWay;
        private System.Windows.Forms.TextBox StartW;
        private System.Windows.Forms.TextBox EndW;
        private System.Windows.Forms.TextBox NumberW;
    }
}