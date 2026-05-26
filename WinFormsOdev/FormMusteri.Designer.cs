namespace WinFormsAppOdev
{
    partial class FormMusteri 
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
            groupBoxMusteri = new GroupBox();
            buttonMusteri = new Button();
            textBoxAdres = new TextBox();
            textBoxSehir = new TextBox();
            textBoxUlke = new TextBox();
            textBoxMusteriAdı = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridViewMusteri = new DataGridView();
            buttonList = new Button();
            buttonFind = new Button();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            groupBoxMusteri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMusteri).BeginInit();
            SuspendLayout();
            // 
            // groupBoxMusteri
            // 
            groupBoxMusteri.Controls.Add(buttonMusteri);
            groupBoxMusteri.Controls.Add(textBoxAdres);
            groupBoxMusteri.Controls.Add(textBoxSehir);
            groupBoxMusteri.Controls.Add(textBoxUlke);
            groupBoxMusteri.Controls.Add(textBoxMusteriAdı);
            groupBoxMusteri.Controls.Add(label4);
            groupBoxMusteri.Controls.Add(label3);
            groupBoxMusteri.Controls.Add(label2);
            groupBoxMusteri.Controls.Add(label1);
            groupBoxMusteri.Location = new Point(47, 42);
            groupBoxMusteri.Name = "groupBoxMusteri";
            groupBoxMusteri.Size = new Size(281, 396);
            groupBoxMusteri.TabIndex = 0;
            groupBoxMusteri.TabStop = false;
            groupBoxMusteri.Text = "Müşteri";
            // 
            // buttonMusteri
            // 
            buttonMusteri.Location = new Point(83, 328);
            buttonMusteri.Name = "buttonMusteri";
            buttonMusteri.Size = new Size(151, 29);
            buttonMusteri.TabIndex = 8;
            buttonMusteri.Text = "Müşteri Ekle";
            buttonMusteri.UseVisualStyleBackColor = true;
            buttonMusteri.Click += buttonMusteri_Click;
            // 
            // textBoxAdres
            // 
            textBoxAdres.Location = new Point(22, 281);
            textBoxAdres.Name = "textBoxAdres";
            textBoxAdres.Size = new Size(225, 27);
            textBoxAdres.TabIndex = 7;
            // 
            // textBoxSehir
            // 
            textBoxSehir.Location = new Point(22, 210);
            textBoxSehir.Name = "textBoxSehir";
            textBoxSehir.Size = new Size(225, 27);
            textBoxSehir.TabIndex = 6;
            // 
            // textBoxUlke
            // 
            textBoxUlke.Location = new Point(22, 135);
            textBoxUlke.Name = "textBoxUlke";
            textBoxUlke.Size = new Size(225, 27);
            textBoxUlke.TabIndex = 5;
            // 
            // textBoxMusteriAdı
            // 
            textBoxMusteriAdı.Location = new Point(22, 68);
            textBoxMusteriAdı.Name = "textBoxMusteriAdı";
            textBoxMusteriAdı.Size = new Size(225, 27);
            textBoxMusteriAdı.TabIndex = 4;
            // 
            // label4
            // 
            label4.Location = new Point(6, 253);
            label4.Name = "label4";
            label4.Size = new Size(228, 25);
            label4.TabIndex = 3;
            label4.Text = "ADRES";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Location = new Point(6, 182);
            label3.Name = "label3";
            label3.Size = new Size(228, 25);
            label3.TabIndex = 2;
            label3.Text = "SEHİR";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Location = new Point(6, 107);
            label2.Name = "label2";
            label2.Size = new Size(228, 25);
            label2.TabIndex = 1;
            label2.Text = "ÜLKE";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Location = new Point(6, 40);
            label1.Name = "label1";
            label1.Size = new Size(228, 25);
            label1.TabIndex = 0;
            label1.Text = " ADI";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dataGridViewMusteri
            // 
            dataGridViewMusteri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMusteri.Location = new Point(403, 74);
            dataGridViewMusteri.Name = "dataGridViewMusteri";
            dataGridViewMusteri.RowHeadersWidth = 51;
            dataGridViewMusteri.Size = new Size(300, 188);
            dataGridViewMusteri.TabIndex = 1;
            dataGridViewMusteri.CellClick += dataGridViewMusteri_CellClick;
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
            buttonFind.Location = new Point(584, 382);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(94, 29);
            buttonFind.TabIndex = 8;
            buttonFind.Text = "Arama";
            buttonFind.UseVisualStyleBackColor = true;
            buttonFind.Click += buttonFind_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(460, 379);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 29);
            buttonDelete.TabIndex = 7;
            buttonDelete.Text = "Silme";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(341, 378);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 29);
            buttonUpdate.TabIndex = 6;
            buttonUpdate.Text = "Güncelle";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // FormMusteri
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonFind);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonList);
            Controls.Add(dataGridViewMusteri);
            Controls.Add(groupBoxMusteri);
            Name = "FormMusteri";
            Text = "FormMusteri";
            groupBoxMusteri.ResumeLayout(false);
            groupBoxMusteri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMusteri).EndInit();
            ResumeLayout(false);
        }





        #endregion

        private GroupBox groupBoxMusteri;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBoxAdres;
        private TextBox textBoxSehir;
        private TextBox textBoxUlke;
        private TextBox textBoxMusteriAdı;
        private Label label4;
        private Button buttonMusteri;
        private DataGridView dataGridViewMusteri;
        private Button buttonList;
        private Button button3;
        private Button buttonFind;
        private Button buttonDelete;
        private Button buttonUpdate;
    }
}