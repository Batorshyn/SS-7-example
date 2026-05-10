namespace SS_7_2
{
    partial class fTown
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            tbSquare = new TextBox();
            tbYearIncome = new TextBox();
            tbPopulation = new TextBox();
            tbRegion = new TextBox();
            tbCountry = new TextBox();
            tbName = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            label3 = new Label();
            label1 = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            groupBox2 = new GroupBox();
            chbHasAirport = new CheckBox();
            chbHasPort = new CheckBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tbSquare);
            groupBox1.Controls.Add(tbYearIncome);
            groupBox1.Controls.Add(tbPopulation);
            groupBox1.Controls.Add(tbRegion);
            groupBox1.Controls.Add(tbCountry);
            groupBox1.Controls.Add(tbName);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(23, 13);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(321, 266);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Загальні данні";
            // 
            // tbSquare
            // 
            tbSquare.Location = new Point(215, 214);
            tbSquare.Name = "tbSquare";
            tbSquare.Size = new Size(100, 23);
            tbSquare.TabIndex = 11;
            // 
            // tbYearIncome
            // 
            tbYearIncome.Location = new Point(215, 170);
            tbYearIncome.Name = "tbYearIncome";
            tbYearIncome.Size = new Size(100, 23);
            tbYearIncome.TabIndex = 10;
            // 
            // tbPopulation
            // 
            tbPopulation.Location = new Point(215, 127);
            tbPopulation.Name = "tbPopulation";
            tbPopulation.Size = new Size(100, 23);
            tbPopulation.TabIndex = 9;
            // 
            // tbRegion
            // 
            tbRegion.Location = new Point(215, 92);
            tbRegion.Name = "tbRegion";
            tbRegion.Size = new Size(100, 23);
            tbRegion.TabIndex = 8;
            // 
            // tbCountry
            // 
            tbCountry.Location = new Point(215, 58);
            tbCountry.Name = "tbCountry";
            tbCountry.Size = new Size(100, 23);
            tbCountry.TabIndex = 7;
            // 
            // tbName
            // 
            tbName.Location = new Point(215, 20);
            tbName.Name = "tbName";
            tbName.Size = new Size(100, 23);
            tbName.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 222);
            label6.Name = "label6";
            label6.Size = new Size(86, 15);
            label6.TabIndex = 5;
            label6.Text = "Площа, кв. км";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 178);
            label5.Name = "label5";
            label5.Size = new Size(100, 15);
            label5.TabIndex = 4;
            label5.Text = "Річний дохід, грн";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 135);
            label4.Name = "label4";
            label4.Size = new Size(120, 15);
            label4.TabIndex = 3;
            label4.Text = "Кількість мешканців";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 100);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 2;
            label2.Text = "Регіон";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 61);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 1;
            label3.Text = "Країна";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 28);
            label1.Name = "label1";
            label1.Size = new Size(71, 15);
            label1.TabIndex = 0;
            label1.Text = "Назва міста";
            // 
            // btnOk
            // 
            btnOk.Location = new Point(395, 41);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(75, 23);
            btnOk.TabIndex = 6;
            btnOk.Text = "Ok";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += this.btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(395, 90);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chbHasAirport);
            groupBox2.Controls.Add(chbHasPort);
            groupBox2.Location = new Point(23, 298);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(223, 130);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Транспорт";
            // 
            // chbHasAirport
            // 
            chbHasAirport.AutoSize = true;
            chbHasAirport.Location = new Point(25, 78);
            chbHasAirport.Name = "chbHasAirport";
            chbHasAirport.Size = new Size(137, 19);
            chbHasAirport.TabIndex = 1;
            chbHasAirport.Text = "Місто має аєропорт";
            chbHasAirport.UseVisualStyleBackColor = true;
            // 
            // chbHasPort
            // 
            chbHasPort.AutoSize = true;
            chbHasPort.Location = new Point(25, 32);
            chbHasPort.Name = "chbHasPort";
            chbHasPort.Size = new Size(111, 19);
            chbHasPort.TabIndex = 0;
            chbHasPort.Text = "Місто має порт";
            chbHasPort.UseVisualStyleBackColor = true;
            // 
            // fTown
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(groupBox1);
            Name = "fTown";
            Text = "Дані про нове місто";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label2;
        private Label label3;
        private Label label1;
        private Button btnOk;
        private Button btnCancel;
        private GroupBox groupBox2;
        private CheckBox chbHasAirport;
        private CheckBox chbHasPort;
        private TextBox tbSquare;
        private TextBox tbYearIncome;
        private TextBox tbPopulation;
        private TextBox tbRegion;
        private TextBox tbCountry;
        private TextBox tbName;
    }
}
