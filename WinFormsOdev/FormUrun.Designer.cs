namespace WinFormsAppOdev
{
    partial class FormUrun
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
            groupBoxUrun = new GroupBox();
            buttonUrun = new Button();
            textBoxUrunAdı = new TextBox();
            textBoxBirimFiyatı = new TextBox();
            textBoxAdet = new TextBox();
            textBoxUretimYılı = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridViewUrun = new DataGridView();
            buttonList = new Button();
            buttonFind = new Button();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            groupBoxUrun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUrun).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUrun
            // 
            groupBoxUrun.Controls.Add(buttonUrun);
            groupBoxUrun.Controls.Add(textBoxUrunAdı);
            groupBoxUrun.Controls.Add(textBoxBirimFiyatı);
            groupBoxUrun.Controls.Add(textBoxAdet);
            groupBoxUrun.Controls.Add(textBoxUretimYılı);
            groupBoxUrun.Controls.Add(label4);
            groupBoxUrun.Controls.Add(label3);
            groupBoxUrun.Controls.Add(label2);
            groupBoxUrun.Controls.Add(label1);
            groupBoxUrun.Location = new Point(47, 42);
            groupBoxUrun.Name = "groupBoxUrun";
            groupBoxUrun.Size = new Size(281, 396);
            groupBoxUrun.TabIndex = 0;
            groupBoxUrun.TabStop = false;
            groupBoxUrun.Text = "Ürün";
            // 
            // buttonUrun
            // 
            buttonUrun.Location = new Point(83, 328);
            buttonUrun.Name = "buttonUrun";
            buttonUrun.Size = new Size(151, 29);
            buttonUrun.TabIndex = 8;
            buttonUrun.Text = "Ürün Ekle";
            buttonUrun.UseVisualStyleBackColor = true;
            buttonUrun.Click += buttonUrun_Click;
            // 
            // textBoxUrunAdı
            // 
            textBoxUrunAdı.Location = new Point(22, 68);
            textBoxUrunAdı.Name = "textBoxUrunAdı";
            textBoxUrunAdı.Size = new Size(225, 27);
            textBoxUrunAdı.TabIndex = 7;
            // 
            // textBoxBirimFiyatı
            // 
            textBoxBirimFiyatı.Location = new Point(22, 152);
            textBoxBirimFiyatı.Name = "textBoxBirimFiyatı";
            textBoxBirimFiyatı.Size = new Size(225, 27);
            textBoxBirimFiyatı.TabIndex = 6;
            // 
            // textBoxAdet
            // 
            textBoxAdet.Location = new Point(22, 210);
            textBoxAdet.Name = "textBoxAdet";
            textBoxAdet.Size = new Size(225, 27);
            textBoxAdet.TabIndex = 5;
            // 
            // textBoxUretimYılı
            // 
            textBoxUretimYılı.Location = new Point(22, 281);
            textBoxUretimYılı.Name = "textBoxUretimYılı";
            textBoxUretimYılı.Size = new Size(225, 27);
            textBoxUretimYılı.TabIndex = 4;
            // 
            // label4
            // 
            label4.Location = new Point(6, 253);
            label4.Name = "label4";
            label4.Size = new Size(228, 25);
            label4.TabIndex = 3;
            label4.Text = "ÜRETİM YILI";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Location = new Point(6, 182);
            label3.Name = "label3";
            label3.Size = new Size(228, 25);
            label3.TabIndex = 2;
            label3.Text = "ADET";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Location = new Point(6, 107);
            label2.Name = "label2";
            label2.Size = new Size(228, 25);
            label2.TabIndex = 1;
            label2.Text = "BİRİM FİYAT";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Location = new Point(6, 40);
            label1.Name = "label1";
            label1.Size = new Size(228, 25);
            label1.TabIndex = 0;
            label1.Text = " ÜRÜN ADI";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dataGridViewUrun
            // 
            dataGridViewUrun.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUrun.Location = new Point(403, 74);
            dataGridViewUrun.Name = "dataGridViewUrun";
            dataGridViewUrun.RowHeadersWidth = 51;
            dataGridViewUrun.Size = new Size(300, 188);
            dataGridViewUrun.TabIndex = 1;
            dataGridViewUrun.CellClick += dataGridViewUrun_CellClick;
            // 
            // buttonList
            // 
            buttonList.Location = new Point(480, 300);
            buttonList.Name = "buttonList";
            buttonList.Size = new Size(94, 29);
            buttonList.TabIndex = 2;
            buttonList.Text = "Listele";
            buttonList.UseVisualStyleBackColor = true;
            buttonList.Click += buttonList_Click;
            // 
            // buttonFind
            // 
            buttonFind.Location = new Point(588, 384);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(94, 29);
            buttonFind.TabIndex = 8;
            buttonFind.Text = "Arama";
            buttonFind.UseVisualStyleBackColor = true;
            buttonFind.Click += buttonFind_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(464, 381);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 29);
            buttonDelete.TabIndex = 7;
            buttonDelete.Text = "Silme";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(345, 380);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 29);
            buttonUpdate.TabIndex = 6;
            buttonUpdate.Text = "Güncelle";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // FormUrun
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonFind);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonList);
            Controls.Add(dataGridViewUrun);
            Controls.Add(groupBoxUrun);
            Name = "FormUrun";
            Text = "FormMusteri";
            groupBoxUrun.ResumeLayout(false);
            groupBoxUrun.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUrun).EndInit();
            ResumeLayout(false);
        }





        #endregion

        private GroupBox groupBoxUrun;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBoxUrunAdı;
        private TextBox textBoxBirimFiyatı;
        private TextBox textBoxAdet;
        private TextBox textBoxUretimYılı;
        private Label label4;
        private Button buttonUrun;
        private DataGridView dataGridViewUrun;
        private Button buttonList;
        private Button button3;
        private Button buttonFind;
        private Button buttonDelete;
        private Button buttonUpdate;
    }
}