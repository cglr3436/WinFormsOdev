using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsAppOdev
{
    public partial class FormAnaEkran : Form
    {
        public FormAnaEkran()
        {
            InitializeComponent();
        }



        private void müşteriKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMusteri formMusteri = new FormMusteri();
            formMusteri.Show();
        }

        private void ürünKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUrun formUrun = new FormUrun();
            formUrun.Show();
        }

        private void siparişKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSiparis formSiparis = new FormSiparis();
            formSiparis.Show();
        }

        private void kullanıcılarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormUyeOl formUYEOL = new FormUyeOl();
            formUYEOL.Goster();
            formUYEOL.Listele("Select * From Kullanicilar");
            formUYEOL.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
            this.Close();
        }

        private void raporEkranıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRapor formRapor = new FormRapor();
            formRapor.Show();

        }
    }
}
