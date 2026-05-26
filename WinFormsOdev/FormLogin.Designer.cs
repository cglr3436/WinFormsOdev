namespace WinFormsAppOdev
{
    partial class FormLogin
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
            button1 = new Button();
            checkBoxUyeol = new CheckBox();
            this.textBoxSifre = new TextBox();
            label2 = new Label();
            textBoxKullaniciAdi = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(checkBoxUyeol);
            groupBox1.Controls.Add(this.textBoxSifre);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBoxKullaniciAdi);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(37, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(336, 349);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kullanıcı Giriş";
            // 
            // button1
            // 
            button1.Location = new Point(200, 190);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "Giris";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // checkBoxUyeol
            // 
            checkBoxUyeol.AutoSize = true;
            checkBoxUyeol.Location = new Point(147, 145);
            checkBoxUyeol.Name = "checkBoxUyeol";
            checkBoxUyeol.Size = new Size(73, 24);
            checkBoxUyeol.TabIndex = 4;
            checkBoxUyeol.Text = "Üye ol";
            checkBoxUyeol.UseVisualStyleBackColor = true;
            checkBoxUyeol.CheckedChanged += checkBoxUyeol_CheckedChanged;
            // 
            // textBoxSifre
            // 
            this.textBoxSifre.Location = new Point(139, 95);
            this.textBoxSifre.Name = "textBoxSifre";
            this.textBoxSifre.Size = new Size(173, 27);
            this.textBoxSifre.TabIndex = 3;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(6, 97);
            label2.Name = "label2";
            label2.Size = new Size(127, 25);
            label2.TabIndex = 2;
            label2.Text = "Şifre";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBoxKullaniciAdi
            // 
            textBoxKullaniciAdi.Location = new Point(139, 40);
            textBoxKullaniciAdi.Name = "textBoxKullaniciAdi";
            textBoxKullaniciAdi.Size = new Size(173, 27);
            textBoxKullaniciAdi.TabIndex = 1;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(6, 38);
            label1.Name = "label1";
            label1.Size = new Size(127, 29);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "FormLogin";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBoxKullaniciAdi;
        private CheckBox checkBoxUyeol;
        private TextBox textBoxSifre;
        private Button button1;
    }
}
