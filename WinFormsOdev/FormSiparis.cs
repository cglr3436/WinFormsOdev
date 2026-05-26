using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace WinFormsAppOdev
{
    public partial class FormSiparis : Form
    {
        public FormSiparis()
        {
            InitializeComponent();

        }

        SqlConnection con = new SqlConnection("Data Source=CAGLAR;Database=SoftStore;Integrated Security=true;TrustServerCertificate=True;");


        public void Listele(string komut)
        {
            //  SqlConnection con = new SqlConnection("Data Source=DESKTOP-EBHAI41\SA;Database=SoftMagaza;Integrated Security=true");
            SqlDataAdapter adapter = new SqlDataAdapter(komut, con);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            dataGridViewSiparis.DataSource = ds.Tables[0];
        }

        

        


        private void buttonSiparis_Click(object sender, EventArgs e)
        {

            con.Open();
            SqlCommand komut = new SqlCommand("insert into Siparisler(UrunNo,MusteriNo,SatisTarihi, Adet,BirimFiyatı,Adres,Tutar)values(@UrunNo,@MusteriNo,@SatisTarihi,@Adet,@BirimFiyatı,@Adres,@Tutar)", con);

            komut.Parameters.AddWithValue("@UrunNo", textBoxUrunNo.Text);
            komut.Parameters.AddWithValue("@MusteriNo", textBoxMusteriNo.Text);
            komut.Parameters.AddWithValue("@SatisTarihi", dateTimePicker1.Value);
            komut.Parameters.AddWithValue("@Adet", textBoxAdet.Text);
            komut.Parameters.AddWithValue("@BirimFiyatı", textBoxBirimFiyatı.Text);
            komut.Parameters.AddWithValue("@Adres", textBoxAdres.Text);
            komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(textBoxAdet.Text) * Convert.ToDecimal(textBoxBirimFiyatı.Text));


            komut.ExecuteNonQuery();

            Listele("Select * from Siparisler");
            con.Close();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
            this.Close();
        }

        private void buttonList_Click(object sender, EventArgs e)
        {
            con.Open();
            Listele("Select * from Siparisler");
            con.Close();
        }

        

        

        private void dataGridViewSiparis_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridViewSiparis.SelectedCells[0].RowIndex;
            textBoxUrunNo.Text = dataGridViewSiparis.Rows[e.RowIndex].Cells[1].Value.ToString();
            textBoxMusteriNo.Text = dataGridViewSiparis.Rows[e.RowIndex].Cells[2].Value.ToString();

            comboBox1.SelectedValue = dataGridViewSiparis.Rows[e.RowIndex].Cells[1].Value.ToString();
            comboBox2.SelectedValue = dataGridViewSiparis.Rows[e.RowIndex].Cells[2].Value.ToString();

            dateTimePicker1.Value = Convert.ToDateTime(dataGridViewSiparis.Rows[e.RowIndex].Cells[3].Value);
            textBoxAdet.Text = dataGridViewSiparis.Rows[e.RowIndex].Cells[4].Value.ToString();
            textBoxBirimFiyatı.Text = dataGridViewSiparis.Rows[e.RowIndex].Cells[5].Value.ToString();
            textBoxAdres.Text = dataGridViewSiparis.Rows[e.RowIndex].Cells[6].Value.ToString();
            textBoxTutar.Text = dataGridViewSiparis.Rows[e.RowIndex].Cells[7].Value.ToString();

        }
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("update Siparisler set UrunNo=@UrunNo, MusteriNo=@MusteriNo, SatisTarihi=@SatisTarihi, Adet=@Adet, BirimFiyatı=@BirimFiyatı, Adres=@Adres, Tutar=@Tutar where SiparisNo=@SiparisNo", con);
            komut.Parameters.AddWithValue("@SiparisNo", dataGridViewSiparis.Rows[dataGridViewSiparis.SelectedCells[0].RowIndex].Cells[0].Value);
            komut.Parameters.AddWithValue("@UrunNo", textBoxUrunNo.Text);
            komut.Parameters.AddWithValue("@MusteriNo", textBoxMusteriNo.Text);
            komut.Parameters.AddWithValue("@SatisTarihi", dateTimePicker1.Value);
            komut.Parameters.AddWithValue("@Adet", textBoxAdet.Text);
            komut.Parameters.AddWithValue("@BirimFiyatı", textBoxBirimFiyatı.Text);
            komut.Parameters.AddWithValue("@Adres", textBoxAdres.Text);
            komut.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(textBoxTutar.Text));


            komut.ExecuteNonQuery();

            Listele("Select * from Siparisler");
            con.Close();
          
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("delete from Siparisler where SiparisNo=@SiparisNo", con);
            komut.Parameters.AddWithValue("@SiparisNo", dataGridViewSiparis.Rows[dataGridViewSiparis.SelectedCells[0].RowIndex].Cells[0].Value);
            komut.ExecuteNonQuery();
           
            textBoxUrunNo.Clear();
            textBoxMusteriNo.Clear();
            dateTimePicker1.Value = DateTime.Now;
            textBoxAdet.Clear();
            textBoxBirimFiyatı.Clear();
            textBoxAdres.Clear();
            Listele("Select * from Siparisler");

            con.Close();
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("Select * from Siparisler where MusteriNo like '%" + textBoxMusteriNo.Text + "%'", con);
            Listele(komut.CommandText);
            con.Close();
        }

        private void findBirimFiyat()
        {
            if (con.State != ConnectionState.Open)
            {
                con.Open(); // Veya hata almamak için doğrudan tekrar açma işlemine girmeyin
            }
           
            SqlCommand komut = new SqlCommand("Select BirimFiyatı from Urunler where UrunNo like '%" + textBoxUrunNo.Text + "%'", con);

            int count = Convert.ToInt32(komut.ExecuteScalar());
            textBoxBirimFiyatı.Text = count.ToString();

            if (con.State == ConnectionState.Open)
            {
                con.Close(); // Veya hata almamak için doğrudan tekrar açma işlemine girmeyin
            }

        }

        private void textBoxAdet_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(textBoxAdet.Text, out decimal adet) && decimal.TryParse(textBoxBirimFiyatı.Text, out decimal birimFiyat))
            {
                textBoxTutar.Text = (adet * birimFiyat).ToString();
            }

        }

        private void FormSiparis_Load(object sender, EventArgs e)
        {
            con.Open();
            // 1. Kitapları ComboBox1'e dolduruyoruz (Sadece kütüphanede mevcut olanları getirelim: Status = 'Available')
            SqlCommand cmdUrun = new SqlCommand("SELECT UrunNo, UrunAdı FROM Urunler ", con);
            SqlDataAdapter daUrun = new SqlDataAdapter(cmdUrun);
            DataTable dtUrun = new DataTable();
            daUrun.Fill(dtUrun);

            comboBox1.DisplayMember = "UrunAdı"; // Ekranda kitap adı görünecek
            comboBox1.ValueMember = "UrunNo";     // Arka planda ID'si tutulur
            comboBox1.DataSource = dtUrun;

            // 2. Kullanıcıları ComboBox2'ye dolduruyoruz (Ad ve Soyadı birleştirerek)
            SqlCommand cmdMusteri = new SqlCommand("SELECT MusteriNo, MusteriAdı FROM Musteriler", con);
            SqlDataAdapter daMusteri = new SqlDataAdapter(cmdMusteri);
            DataTable dtMusteri = new DataTable();
            daMusteri.Fill(dtMusteri);

            comboBox2.DisplayMember = "MusteriAdı";  // Ekranda Ad Soyad görünecek
            comboBox2.ValueMember = "MusteriNo";     // Arka planda ID'si tutulur
            comboBox2.DataSource = dtMusteri;

            con.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            textBoxUrunNo.Text = comboBox1.SelectedValue.ToString();
            findBirimFiyat();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBoxMusteriNo.Text = comboBox2.SelectedValue.ToString();

        }
    }
}
