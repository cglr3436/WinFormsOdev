namespace WinFormsAppOdev
{
    partial class FormAnaEkran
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
            menuStrip1 = new MenuStrip();
            müsteriToolStripMenuItem = new ToolStripMenuItem();
            müşteriKayıtToolStripMenuItem = new ToolStripMenuItem();
            ürünToolStripMenuItem = new ToolStripMenuItem();
            ürünKayıtToolStripMenuItem = new ToolStripMenuItem();
            siparişToolStripMenuItem = new ToolStripMenuItem();
            siparişKayıtToolStripMenuItem = new ToolStripMenuItem();
            kullanıcılarToolStripMenuItem = new ToolStripMenuItem();
            kullanıcılarToolStripMenuItem1 = new ToolStripMenuItem();
            button1 = new Button();
            raporlarToolStripMenuItem = new ToolStripMenuItem();
            raporEkranıToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { müsteriToolStripMenuItem, ürünToolStripMenuItem, siparişToolStripMenuItem, kullanıcılarToolStripMenuItem, raporlarToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // müsteriToolStripMenuItem
            // 
            müsteriToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { müşteriKayıtToolStripMenuItem });
            müsteriToolStripMenuItem.Name = "müsteriToolStripMenuItem";
            müsteriToolStripMenuItem.Size = new Size(72, 24);
            müsteriToolStripMenuItem.Text = "Müsteri";
            // 
            // müşteriKayıtToolStripMenuItem
            // 
            müşteriKayıtToolStripMenuItem.Name = "müşteriKayıtToolStripMenuItem";
            müşteriKayıtToolStripMenuItem.Size = new Size(178, 26);
            müşteriKayıtToolStripMenuItem.Text = "Müşteri Kayıt";
            müşteriKayıtToolStripMenuItem.Click += müşteriKayıtToolStripMenuItem_Click;
            // 
            // ürünToolStripMenuItem
            // 
            ürünToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ürünKayıtToolStripMenuItem });
            ürünToolStripMenuItem.Name = "ürünToolStripMenuItem";
            ürünToolStripMenuItem.Size = new Size(54, 24);
            ürünToolStripMenuItem.Text = "Ürün";
            // 
            // ürünKayıtToolStripMenuItem
            // 
            ürünKayıtToolStripMenuItem.Name = "ürünKayıtToolStripMenuItem";
            ürünKayıtToolStripMenuItem.Size = new Size(160, 26);
            ürünKayıtToolStripMenuItem.Text = "Ürün Kayıt";
            ürünKayıtToolStripMenuItem.Click += ürünKayıtToolStripMenuItem_Click;
            // 
            // siparişToolStripMenuItem
            // 
            siparişToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { siparişKayıtToolStripMenuItem });
            siparişToolStripMenuItem.Name = "siparişToolStripMenuItem";
            siparişToolStripMenuItem.Size = new Size(67, 24);
            siparişToolStripMenuItem.Text = "Sipariş";
            // 
            // siparişKayıtToolStripMenuItem
            // 
            siparişKayıtToolStripMenuItem.Name = "siparişKayıtToolStripMenuItem";
            siparişKayıtToolStripMenuItem.Size = new Size(173, 26);
            siparişKayıtToolStripMenuItem.Text = "Sipariş Kayıt";
            siparişKayıtToolStripMenuItem.Click += siparişKayıtToolStripMenuItem_Click;
            // 
            // kullanıcılarToolStripMenuItem
            // 
            kullanıcılarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { kullanıcılarToolStripMenuItem1 });
            kullanıcılarToolStripMenuItem.Name = "kullanıcılarToolStripMenuItem";
            kullanıcılarToolStripMenuItem.Size = new Size(96, 24);
            kullanıcılarToolStripMenuItem.Text = "Kullanıcılar";
            // 
            // kullanıcılarToolStripMenuItem1
            // 
            kullanıcılarToolStripMenuItem1.Name = "kullanıcılarToolStripMenuItem1";
            kullanıcılarToolStripMenuItem1.Size = new Size(165, 26);
            kullanıcılarToolStripMenuItem1.Text = "Kullanıcılar";
            kullanıcılarToolStripMenuItem1.Click += kullanıcılarToolStripMenuItem1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(359, 47);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "ÇIKIŞ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // raporlarToolStripMenuItem
            // 
            raporlarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { raporEkranıToolStripMenuItem });
            raporlarToolStripMenuItem.Name = "raporlarToolStripMenuItem";
            raporlarToolStripMenuItem.Size = new Size(80, 24);
            raporlarToolStripMenuItem.Text = "Raporlar";
            // 
            // raporEkranıToolStripMenuItem
            // 
            raporEkranıToolStripMenuItem.Name = "raporEkranıToolStripMenuItem";
            raporEkranıToolStripMenuItem.Size = new Size(224, 26);
            raporEkranıToolStripMenuItem.Text = "Rapor Ekranı";
            raporEkranıToolStripMenuItem.Click += raporEkranıToolStripMenuItem_Click;
            // 
            // FormAnaEkran
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormAnaEkran";
            Text = "AnaEkran";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem müsteriToolStripMenuItem;
        private ToolStripMenuItem ürünToolStripMenuItem;
        private ToolStripMenuItem siparişToolStripMenuItem;
        private ToolStripMenuItem müşteriKayıtToolStripMenuItem;
        private ToolStripMenuItem ürünKayıtToolStripMenuItem;
        private ToolStripMenuItem siparişKayıtToolStripMenuItem;
        private ToolStripMenuItem kullanıcılarToolStripMenuItem;
        private ToolStripMenuItem kullanıcılarToolStripMenuItem1;
        private Button button1;
        private ToolStripMenuItem raporlarToolStripMenuItem;
        private ToolStripMenuItem raporEkranıToolStripMenuItem;
    }
}