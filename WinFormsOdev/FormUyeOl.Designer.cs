namespace WinFormsAppOdev
{
    partial class FormUyeOl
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
            groupBoxUyeol = new GroupBox();
            buttonUyeOl = new Button();
            textBoxTelefon = new TextBox();
            textBoxMail = new TextBox();
            textBoxSifre = new TextBox();
            textBoxKullanıcıAdı = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridViewUyeler = new DataGridView();
            buttonList = new Button();
            buttonUpdate = new Button();
            buttonDelete = new Button();
            buttonFind = new Button();
            groupBoxUyeol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUyeler).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUyeol
            // 
            groupBoxUyeol.Controls.Add(buttonUyeOl);
            groupBoxUyeol.Controls.Add(textBoxTelefon);
            groupBoxUyeol.Controls.Add(textBoxMail);
            groupBoxUyeol.Controls.Add(textBoxSifre);
            groupBoxUyeol.Controls.Add(textBoxKullanıcıAdı);
            groupBoxUyeol.Controls.Add(label4);
            groupBoxUyeol.Controls.Add(label3);
            groupBoxUyeol.Controls.Add(label2);
            groupBoxUyeol.Controls.Add(label1);
            groupBoxUyeol.Location = new Point(47, 42);
            groupBoxUyeol.Name = "groupBoxUyeol";
            groupBoxUyeol.Size = new Size(281, 396);
            groupBoxUyeol.TabIndex = 0;
            groupBoxUyeol.TabStop = false;
            groupBoxUyeol.Text = "Üye ol";
            // 
            // buttonUyeOl
            // 
            buttonUyeOl.Location = new Point(83, 328);
            buttonUyeOl.Name = "buttonUyeOl";
            buttonUyeOl.Size = new Size(94, 29);
            buttonUyeOl.TabIndex = 8;
            buttonUyeOl.Text = "Üye Ol";
            buttonUyeOl.UseVisualStyleBackColor = true;
            buttonUyeOl.Click += buttonUyeOl_Click;
            // 
            // textBoxTelefon
            // 
            textBoxTelefon.Location = new Point(22, 281);
            textBoxTelefon.Name = "textBoxTelefon";
            textBoxTelefon.Size = new Size(225, 27);
            textBoxTelefon.TabIndex = 7;
            // 
            // textBoxMail
            // 
            textBoxMail.Location = new Point(22, 210);
            textBoxMail.Name = "textBoxMail";
            textBoxMail.Size = new Size(225, 27);
            textBoxMail.TabIndex = 6;
            // 
            // textBoxSifre
            // 
            textBoxSifre.Location = new Point(22, 135);
            textBoxSifre.Name = "textBoxSifre";
            textBoxSifre.Size = new Size(225, 27);
            textBoxSifre.TabIndex = 5;
            // 
            // textBoxKullanıcıAdı
            // 
            textBoxKullanıcıAdı.Location = new Point(22, 68);
            textBoxKullanıcıAdı.Name = "textBoxKullanıcıAdı";
            textBoxKullanıcıAdı.Size = new Size(225, 27);
            textBoxKullanıcıAdı.TabIndex = 4;
            // 
            // label4
            // 
            label4.Location = new Point(6, 253);
            label4.Name = "label4";
            label4.Size = new Size(228, 25);
            label4.TabIndex = 3;
            label4.Text = "Telefon";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Location = new Point(6, 182);
            label3.Name = "label3";
            label3.Size = new Size(228, 25);
            label3.TabIndex = 2;
            label3.Text = "MAİL";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Location = new Point(6, 107);
            label2.Name = "label2";
            label2.Size = new Size(228, 25);
            label2.TabIndex = 1;
            label2.Text = "ŞİFRE";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Location = new Point(6, 40);
            label1.Name = "label1";
            label1.Size = new Size(228, 25);
            label1.TabIndex = 0;
            label1.Text = "KULLANICI ADI";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dataGridViewUyeler
            // 
            dataGridViewUyeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUyeler.Location = new Point(403, 74);
            dataGridViewUyeler.Name = "dataGridViewUyeler";
            dataGridViewUyeler.RowHeadersWidth = 51;
            dataGridViewUyeler.Size = new Size(300, 188);
            dataGridViewUyeler.TabIndex = 1;
            dataGridViewUyeler.CellClick += dataGridViewUyeler_CellClick;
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
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(352, 374);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 29);
            buttonUpdate.TabIndex = 3;
            buttonUpdate.Text = "Güncelle";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(471, 375);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 29);
            buttonDelete.TabIndex = 4;
            buttonDelete.Text = "Silme";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonFind
            // 
            buttonFind.Location = new Point(595, 378);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(94, 29);
            buttonFind.TabIndex = 5;
            buttonFind.Text = "Arama";
            buttonFind.UseVisualStyleBackColor = true;
            buttonFind.Click += buttonFind_Click;
            // 
            // FormUyeOl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonFind);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonList);
            Controls.Add(dataGridViewUyeler);
            Controls.Add(groupBoxUyeol);
            Name = "FormUyeOl";
            Text = "FormUyeOl";
            Load += FormUyeOl_Load;
            groupBoxUyeol.ResumeLayout(false);
            groupBoxUyeol.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUyeler).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUyeol;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBoxTelefon;
        private TextBox textBoxMail;
        private TextBox textBoxSifre;
        private TextBox textBoxKullanıcıAdı;
        private Label label4;
        private Button buttonUyeOl;
        private DataGridView dataGridViewUyeler;
        private Button buttonList;
        private Button buttonUpdate;
        private Button buttonDelete;
        private Button buttonFind;
    }
}