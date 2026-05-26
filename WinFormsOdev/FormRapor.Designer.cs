namespace WinFormsAppOdev
{
    partial class FormRapor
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
            buttonKullaniciListele = new Button();
            dataGridViewRapor = new DataGridView();
            groupBoxCombo = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            comboBox2 = new ComboBox();
            comboBox1 = new ComboBox();
            buttonUrunListesi = new Button();
            buttonMusteriListesi = new Button();
            buttonSiparisListesi = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRapor).BeginInit();
            groupBoxCombo.SuspendLayout();
            SuspendLayout();
            // 
            // buttonKullaniciListele
            // 
            buttonKullaniciListele.Location = new Point(279, 335);
            buttonKullaniciListele.Name = "buttonKullaniciListele";
            buttonKullaniciListele.Size = new Size(176, 29);
            buttonKullaniciListele.TabIndex = 0;
            buttonKullaniciListele.Text = "Kullanıcı Telefonları";
            buttonKullaniciListele.UseVisualStyleBackColor = true;
            buttonKullaniciListele.Click += buttonKullaniciListele_Click;
            // 
            // dataGridViewRapor
            // 
            dataGridViewRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRapor.Location = new Point(269, 37);
            dataGridViewRapor.Name = "dataGridViewRapor";
            dataGridViewRapor.RowHeadersWidth = 51;
            dataGridViewRapor.Size = new Size(475, 252);
            dataGridViewRapor.TabIndex = 1;
            dataGridViewRapor.CellClick += dataGridViewRapor_CellClick;
            // 
            // groupBoxCombo
            // 
            groupBoxCombo.Controls.Add(label2);
            groupBoxCombo.Controls.Add(label1);
            groupBoxCombo.Controls.Add(comboBox2);
            groupBoxCombo.Controls.Add(comboBox1);
            groupBoxCombo.Location = new Point(25, 35);
            groupBoxCombo.Name = "groupBoxCombo";
            groupBoxCombo.Size = new Size(238, 329);
            groupBoxCombo.TabIndex = 2;
            groupBoxCombo.TabStop = false;
            // 
            // label2
            // 
            label2.Location = new Point(42, 109);
            label2.Name = "label2";
            label2.Size = new Size(150, 25);
            label2.TabIndex = 3;
            // 
            // label1
            // 
            label1.Location = new Point(41, 32);
            label1.Name = "label1";
            label1.Size = new Size(151, 25);
            label1.TabIndex = 2;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(41, 146);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 1;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(41, 69);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // buttonUrunListesi
            // 
            buttonUrunListesi.Location = new Point(279, 300);
            buttonUrunListesi.Name = "buttonUrunListesi";
            buttonUrunListesi.Size = new Size(176, 29);
            buttonUrunListesi.TabIndex = 3;
            buttonUrunListesi.Text = "Ürünlerin Fiyatları";
            buttonUrunListesi.UseVisualStyleBackColor = true;
            buttonUrunListesi.Click += buttonUrunListesi_Click;
            // 
            // buttonMusteriListesi
            // 
            buttonMusteriListesi.Location = new Point(479, 300);
            buttonMusteriListesi.Name = "buttonMusteriListesi";
            buttonMusteriListesi.Size = new Size(168, 29);
            buttonMusteriListesi.TabIndex = 4;
            buttonMusteriListesi.Text = "Müsteri Adresleri ";
            buttonMusteriListesi.UseVisualStyleBackColor = true;
            buttonMusteriListesi.Click += buttonMusteriListesi_Click;
            // 
            // buttonSiparisListesi
            // 
            buttonSiparisListesi.Location = new Point(479, 335);
            buttonSiparisListesi.Name = "buttonSiparisListesi";
            buttonSiparisListesi.Size = new Size(168, 29);
            buttonSiparisListesi.TabIndex = 5;
            buttonSiparisListesi.Text = "Siparişler Listesi";
            buttonSiparisListesi.UseVisualStyleBackColor = true;
            buttonSiparisListesi.Click += buttonSiparisListesi_Click;
            // 
            // FormRapor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonSiparisListesi);
            Controls.Add(buttonMusteriListesi);
            Controls.Add(buttonUrunListesi);
            Controls.Add(groupBoxCombo);
            Controls.Add(dataGridViewRapor);
            Controls.Add(buttonKullaniciListele);
            Name = "FormRapor";
            Text = "FormRapor";
            ((System.ComponentModel.ISupportInitialize)dataGridViewRapor).EndInit();
            groupBoxCombo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button buttonKullaniciListele;
        private DataGridView dataGridViewRapor;
        private GroupBox groupBoxCombo;
        private Button buttonUrunListesi;
        private Button buttonMusteriListesi;
        private Button buttonSiparisListesi;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Label label2;
        private Label label1;
    }
}