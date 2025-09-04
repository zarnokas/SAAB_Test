namespace SAAB_Developer_Test
{
    partial class Form1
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
            this.btnBook = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.txtBookingNr = new System.Windows.Forms.TextBox();
            this.dateCusDoB = new System.Windows.Forms.DateTimePicker();
            this.dateBooking = new System.Windows.Forms.DateTimePicker();
            this.numMileage = new System.Windows.Forms.NumericUpDown();
            this.listCars = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.listBookings = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.numMileage)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBook
            // 
            this.btnBook.Location = new System.Drawing.Point(296, 140);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(122, 28);
            this.btnBook.TabIndex = 0;
            this.btnBook.Text = "Book";
            this.btnBook.UseVisualStyleBackColor = true;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // btnReturn
            // 
            this.btnReturn.Location = new System.Drawing.Point(424, 140);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(122, 27);
            this.btnReturn.TabIndex = 1;
            this.btnReturn.Text = "Return";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
            // 
            // txtBookingNr
            // 
            this.txtBookingNr.Location = new System.Drawing.Point(296, 33);
            this.txtBookingNr.Name = "txtBookingNr";
            this.txtBookingNr.Size = new System.Drawing.Size(122, 20);
            this.txtBookingNr.TabIndex = 4;
            // 
            // dateCusDoB
            // 
            this.dateCusDoB.Location = new System.Drawing.Point(424, 33);
            this.dateCusDoB.Name = "dateCusDoB";
            this.dateCusDoB.Size = new System.Drawing.Size(122, 20);
            this.dateCusDoB.TabIndex = 5;
            // 
            // dateBooking
            // 
            this.dateBooking.Location = new System.Drawing.Point(678, 33);
            this.dateBooking.Name = "dateBooking";
            this.dateBooking.Size = new System.Drawing.Size(122, 20);
            this.dateBooking.TabIndex = 6;
            // 
            // numMileage
            // 
            this.numMileage.Location = new System.Drawing.Point(806, 33);
            this.numMileage.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.numMileage.Name = "numMileage";
            this.numMileage.Size = new System.Drawing.Size(120, 20);
            this.numMileage.TabIndex = 7;
            // 
            // listCars
            // 
            this.listCars.FormattingEnabled = true;
            this.listCars.Location = new System.Drawing.Point(552, 33);
            this.listCars.Name = "listCars";
            this.listCars.Size = new System.Drawing.Size(120, 69);
            this.listCars.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(293, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Booking Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(421, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Customers DoB";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(549, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Car Type";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(673, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "Time of Booking / Return";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(806, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Car mileage";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(701, 109);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(230, 48);
            this.textBox1.TabIndex = 14;
            this.textBox1.Text = "To book you need to fill in all of the fields. ";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(701, 163);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new System.Drawing.Size(230, 48);
            this.textBox2.TabIndex = 15;
            this.textBox2.Text = "To return you only need to fill in booking number , Time of Return and car mileag" +
    "e";
            // 
            // listBookings
            // 
            this.listBookings.FormattingEnabled = true;
            this.listBookings.Location = new System.Drawing.Point(15, 12);
            this.listBookings.Name = "listBookings";
            this.listBookings.Size = new System.Drawing.Size(251, 342);
            this.listBookings.TabIndex = 16;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(953, 392);
            this.Controls.Add(this.listBookings);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listCars);
            this.Controls.Add(this.numMileage);
            this.Controls.Add(this.dateBooking);
            this.Controls.Add(this.dateCusDoB);
            this.Controls.Add(this.txtBookingNr);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.btnBook);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.numMileage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.TextBox txtBookingNr;
        private System.Windows.Forms.DateTimePicker dateCusDoB;
        private System.Windows.Forms.DateTimePicker dateBooking;
        private System.Windows.Forms.NumericUpDown numMileage;
        private System.Windows.Forms.ListBox listCars;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.ListBox listBookings;
    }
}

