namespace WinFormsAppOdev
{
    partial class FormSiparis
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
            groupBoxSiparis = new GroupBox();
            textBoxTutar = new TextBox();
            label10 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label6 = new Label();
            textBoxMusteriNo = new TextBox();
            label5 = new Label();
            buttonSiparis = new Button();
            textBoxUrunNo = new TextBox();
            textBoxBirimFiyatı = new TextBox();
            textBoxAdet = new TextBox();
            textBoxAdres = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridViewSiparis = new DataGridView();
            buttonList = new Button();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            buttonFind = new Button();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            groupBoxSiparis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSiparis).BeginInit();
            SuspendLayout();
            // 
            // groupBoxSiparis
            // 
            groupBoxSiparis.Controls.Add(textBoxTutar);
            groupBoxSiparis.Controls.Add(label10);
            groupBoxSiparis.Controls.Add(dateTimePicker1);
            groupBoxSiparis.Controls.Add(label6);
            groupBoxSiparis.Controls.Add(textBoxMusteriNo);
            groupBoxSiparis.Controls.Add(label5);
            groupBoxSiparis.Controls.Add(buttonSiparis);
            groupBoxSiparis.Controls.Add(textBoxUrunNo);
            groupBoxSiparis.Controls.Add(textBoxBirimFiyatı);
            groupBoxSiparis.Controls.Add(textBoxAdet);
            groupBoxSiparis.Controls.Add(textBoxAdres);
            groupBoxSiparis.Controls.Add(label4);
            groupBoxSiparis.Controls.Add(label3);
            groupBoxSiparis.Controls.Add(label2);
            groupBoxSiparis.Controls.Add(label1);
            groupBoxSiparis.Location = new Point(33, 12);
            groupBoxSiparis.Name = "groupBoxSiparis";
            groupBoxSiparis.Size = new Size(334, 509);
            groupBoxSiparis.TabIndex = 0;
            groupBoxSiparis.TabStop = false;
            groupBoxSiparis.Text = "Sipariş";
            // 
            // textBoxTutar
            // 
            textBoxTutar.Location = new Point(136, 392);
            textBoxTutar.Name = "textBoxTutar";
            textBoxTutar.ReadOnly = true;
            textBoxTutar.Size = new Size(153, 27);
            textBoxTutar.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 395);
            label10.Name = "label10";
            label10.Size = new Size(124, 20);
            label10.TabIndex = 13;
            label10.Text = "TOPLAM TUTAR : ";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(54, 190);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(235, 27);
            dateTimePicker1.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 167);
            label6.Name = "label6";
            label6.Size = new Size(95, 20);
            label6.TabIndex = 11;
            label6.Text = "SATIS TARİHİ";
            // 
            // textBoxMusteriNo
            // 
            textBoxMusteriNo.Location = new Point(117, 115);
            textBoxMusteriNo.Name = "textBoxMusteriNo";
            textBoxMusteriNo.ReadOnly = true;
            textBoxMusteriNo.Size = new Size(146, 27);
            textBoxMusteriNo.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 118);
            label5.Name = "label5";
            label5.Size = new Size(95, 20);
            label5.TabIndex = 9;
            label5.Text = "MÜŞTERİ NO";
            // 
            // buttonSiparis
            // 
            buttonSiparis.Location = new Point(138, 442);
            buttonSiparis.Name = "buttonSiparis";
            buttonSiparis.Size = new Size(151, 29);
            buttonSiparis.TabIndex = 8;
            buttonSiparis.Text = "Sipariş Ekle";
            buttonSiparis.UseVisualStyleBackColor = true;
            buttonSiparis.Click += buttonSiparis_Click;
            // 
            // textBoxUrunNo
            // 
            textBoxUrunNo.Location = new Point(117, 77);
            textBoxUrunNo.Name = "textBoxUrunNo";
            textBoxUrunNo.ReadOnly = true;
            textBoxUrunNo.Size = new Size(146, 27);
            textBoxUrunNo.TabIndex = 7;
            // 
            // textBoxBirimFiyatı
            // 
            textBoxBirimFiyatı.Location = new Point(113, 287);
            textBoxBirimFiyatı.Name = "textBoxBirimFiyatı";
            textBoxBirimFiyatı.ReadOnly = true;
            textBoxBirimFiyatı.Size = new Size(176, 27);
            textBoxBirimFiyatı.TabIndex = 6;
            // 
            // textBoxAdet
            // 
            textBoxAdet.Location = new Point(113, 248);
            textBoxAdet.Name = "textBoxAdet";
            textBoxAdet.Size = new Size(176, 27);
            textBoxAdet.TabIndex = 5;
            textBoxAdet.TextChanged += textBoxAdet_TextChanged;
            // 
            // textBoxAdres
            // 
            textBoxAdres.Location = new Point(100, 343);
            textBoxAdres.Name = "textBoxAdres";
            textBoxAdres.Size = new Size(193, 27);
            textBoxAdres.TabIndex = 4;
            // 
            // label4
            // 
            label4.Location = new Point(17, 345);
            label4.Name = "label4";
            label4.Size = new Size(228, 25);
            label4.TabIndex = 3;
            label4.Text = "ADRES";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Location = new Point(23, 248);
            label3.Name = "label3";
            label3.Size = new Size(80, 25);
            label3.TabIndex = 2;
            label3.Text = "ADET";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Location = new Point(17, 287);
            label2.Name = "label2";
            label2.Size = new Size(95, 25);
            label2.TabIndex = 1;
            label2.Text = "BİRİM FİYAT";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Location = new Point(15, 81);
            label1.Name = "label1";
            label1.Size = new Size(88, 25);
            label1.TabIndex = 0;
            label1.Text = " ÜRÜN NO";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dataGridViewSiparis
            // 
            dataGridViewSiparis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSiparis.Location = new Point(407, 179);
            dataGridViewSiparis.Name = "dataGridViewSiparis";
            dataGridViewSiparis.RowHeadersWidth = 51;
            dataGridViewSiparis.Size = new Size(602, 213);
            dataGridViewSiparis.TabIndex = 1;
            dataGridViewSiparis.CellClick += dataGridViewSiparis_CellClick;
            // 
            // buttonList
            // 
            buttonList.Location = new Point(436, 417);
            buttonList.Name = "buttonList";
            buttonList.Size = new Size(94, 29);
            buttonList.TabIndex = 2;
            buttonList.Text = "Listele";
            buttonList.UseVisualStyleBackColor = true;
            buttonList.Click += buttonList_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label7.Location = new Point(430, 36);
            label7.Name = "label7";
            label7.Size = new Size(77, 28);
            label7.TabIndex = 6;
            label7.Text = "Ürünler";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label8.Location = new Point(430, 88);
            label8.Name = "label8";
            label8.Size = new Size(100, 28);
            label8.TabIndex = 7;
            label8.Text = "Müşteriler";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label9.Location = new Point(623, 130);
            label9.Name = "label9";
            label9.Size = new Size(92, 28);
            label9.TabIndex = 8;
            label9.Text = "Siparişler";
            // 
            // buttonFind
            // 
            buttonFind.Location = new Point(794, 417);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(94, 29);
            buttonFind.TabIndex = 11;
            buttonFind.Text = "Arama";
            buttonFind.UseVisualStyleBackColor = true;
            buttonFind.Click += buttonFind_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(670, 417);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 29);
            buttonDelete.TabIndex = 10;
            buttonDelete.Text = "Silme";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(551, 417);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 29);
            buttonUpdate.TabIndex = 9;
            buttonUpdate.Text = "Güncelle";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(536, 40);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 12;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(536, 88);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 13;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // FormSiparis
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1051, 524);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(buttonFind);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(buttonList);
            Controls.Add(dataGridViewSiparis);
            Controls.Add(groupBoxSiparis);
            Name = "FormSiparis";
            Text = "FormSiparis";
            Load += FormSiparis_Load;
            groupBoxSiparis.ResumeLayout(false);
            groupBoxSiparis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSiparis).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }





        #endregion

        private GroupBox groupBoxSiparis;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBoxUrunNo;
        private TextBox textBoxBirimFiyatı;
        private TextBox textBoxAdet;
        private TextBox textBoxAdres;
        private Label label4;
        private Button buttonSiparis;
        private DataGridView dataGridViewSiparis;
        private Button buttonList;
        private Button button3;
        private Label label5;
        private DateTimePicker dateTimePicker1;
        private Label label6;
        private TextBox textBoxMusteriNo;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button buttonFind;
        private Button buttonDelete;
        private Button buttonUpdate;
        private TextBox textBoxTutar;
        private Label label10;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
    }
}