using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsAppOdev
{
    public partial class FormRapor : Form
    {
        public FormRapor()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=CAGLAR;Database=SoftStore;Integrated Security=true;TrustServerCertificate=True;");
        private string secilenTab = "";
        public void Listele(string komut)
        {
            //  SqlConnection con = new SqlConnection("Data Source=DESKTOP-EBHAI41\SA;Database=SoftMagaza;Integrated Security=true");
            SqlDataAdapter adapter = new SqlDataAdapter(komut, con);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            dataGridViewRapor.DataSource = ds.Tables[0];
        }
        private void buttonKullaniciListele_Click(object sender, EventArgs e)
        {
            groupBoxCombo.Visible = false;
            con.Open();
            Listele("Select KullanıcıAdı, Telefon from Kullanicilar order by KullanıcıAdı");
            con.Close();
        }

        private void buttonUrunListesi_Click(object sender, EventArgs e)
        {
            groupBoxCombo.Visible = false;
            con.Open();
            Listele("Select UrunAdı, BirimFiyatı from Urunler order by UrunAdı");
            con.Close();
        }

        private void buttonMusteriListesi_Click(object sender, EventArgs e)
        {
            groupBoxCombo.Visible = false;
            con.Open();
            Listele("Select MusteriAdı,Adres from Musteriler order by MusteriAdı");
            con.Close();
        }

        private void buttonSiparisListesi_Click(object sender, EventArgs e)
        {
            groupBoxCombo.Visible = true;
            con.Open();
            Listele("Select * from Siparisler");
            secilenTab = "Siparisler";

            // 1. Kitapları ComboBox1'e dolduruyoruz (Sadece kütüphanede mevcut olanları getirelim: Status = 'Available')
            SqlCommand cmdUrun = new SqlCommand("SELECT UrunNo, UrunAdı FROM Urunler ", con);
            SqlDataAdapter daUrun = new SqlDataAdapter(cmdUrun);
            DataTable dtUrun = new DataTable();
            daUrun.Fill(dtUrun);

            comboBox1.DisplayMember = "UrunAdı"; // Ekranda kitap adı görünecek
            comboBox1.ValueMember = "UrunNo";     // Arka planda ID'si tutulur
            comboBox1.DataSource = dtUrun;
            label1.Text = "Ürün Adı";

            // 2. Kullanıcıları ComboBox2'ye dolduruyoruz (Ad ve Soyadı birleştirerek)
            SqlCommand cmdMusteri = new SqlCommand("SELECT MusteriNo, MusteriAdı FROM Musteriler", con);
            SqlDataAdapter daMusteri = new SqlDataAdapter(cmdMusteri);
            DataTable dtMusteri = new DataTable();
            daMusteri.Fill(dtMusteri);

            comboBox2.DisplayMember = "MusteriAdı";  // Ekranda Ad Soyad görünecek
            comboBox2.ValueMember = "MusteriNo";     // Arka planda ID'si tutulur
            comboBox2.DataSource = dtMusteri;
            label2.Text = "Müşteri Adı";


            con.Close();
        }



        private void dataGridViewRapor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridViewRapor.SelectedCells[0].RowIndex;
            if (secilenTab == "Siparisler")
            {
                comboBox1.SelectedValue = dataGridViewRapor.Rows[e.RowIndex].Cells[1].Value.ToString();
                comboBox2.SelectedValue = dataGridViewRapor.Rows[e.RowIndex].Cells[2].Value.ToString();
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (con.State != ConnectionState.Open)
            {
                con.Open(); // Veya hata almamak için doğrudan tekrar açma işlemine girmeyin
            }
            if (secilenTab == "Siparisler")
            {
                SqlCommand komut = new SqlCommand("Select * from Siparisler where UrunNo like '%" + comboBox1.SelectedValue.ToString() + "%'", con);
                Listele(komut.CommandText);
            }

            if (con.State == ConnectionState.Open)
            {
                con.Close(); // Veya hata almamak için doğrudan tekrar açma işlemine girmeyin
            }

           
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (con.State != ConnectionState.Open)
            {
                con.Open(); // Veya hata almamak için doğrudan tekrar açma işlemine girmeyin
            }
            if (secilenTab == "Siparisler")
            {
                SqlCommand komut = new SqlCommand("Select * from Siparisler where MusteriNo like '%" + comboBox2.SelectedValue.ToString() + "%'", con);
                Listele(komut.CommandText);
            }
            if (con.State == ConnectionState.Open)
            {
                con.Close(); // Veya hata almamak için doğrudan tekrar açma işlemine girmeyin
            }
           
        }
    }
}
