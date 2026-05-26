using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WinFormsAppOdev
{
    public partial class FormUrun : Form
    {
        public FormUrun()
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
            dataGridViewUrun.DataSource = ds.Tables[0];
        }


        private void buttonUrun_Click(object sender, EventArgs e)
        {

            con.Open();
            SqlCommand komut = new SqlCommand("insert into Urunler(UrunAdı,BirimFiyatı,Adet,UretimYılı)values(@UrunAdı,@BirimFiyatı,@Adet,@UretimYılı)", con);

            komut.Parameters.AddWithValue("@UrunAdı", textBoxUrunAdı.Text);
            komut.Parameters.AddWithValue("@BirimFiyatı", textBoxBirimFiyatı.Text);
            komut.Parameters.AddWithValue("@Adet", textBoxAdet.Text);
            komut.Parameters.AddWithValue("@UretimYılı", textBoxUretimYılı.Text);



            komut.ExecuteNonQuery();
            Listele("Select * from Urunler");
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
            Listele("Select * from Urunler");
            con.Close();
        }

        private void dataGridViewUrun_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridViewUrun.SelectedCells[0].RowIndex;
            textBoxUrunAdı.Text = dataGridViewUrun.Rows[satir].Cells[1].Value.ToString();
            textBoxBirimFiyatı.Text = dataGridViewUrun.Rows[satir].Cells[2].Value.ToString();
            textBoxAdet.Text = dataGridViewUrun.Rows[satir].Cells[3].Value.ToString();
            textBoxUretimYılı.Text = dataGridViewUrun.Rows[satir].Cells[4].Value.ToString();


        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("update Urunler set UrunAdı=@UrunAdı, BirimFiyatı=@BirimFiyatı, Adet=@Adet, UretimYılı=@UretimYılı where UrunNo=@UrunNo", con);
            komut.Parameters.AddWithValue("@UrunNo", dataGridViewUrun.Rows[dataGridViewUrun.SelectedCells[0].RowIndex].Cells[0].Value);
            komut.Parameters.AddWithValue("@UrunAdı", textBoxUrunAdı.Text);
            komut.Parameters.AddWithValue("@BirimFiyatı", textBoxBirimFiyatı.Text);
            komut.Parameters.AddWithValue("@Adet", textBoxAdet.Text);
            komut.Parameters.AddWithValue("@UretimYılı", textBoxUretimYılı.Text);
            komut.ExecuteNonQuery();

            Listele("Select * from Urunler");
            con.Close();
           
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("delete from Urunler where UrunNo=@UrunNo", con);
            komut.Parameters.AddWithValue("@UrunNo", dataGridViewUrun.Rows[dataGridViewUrun.SelectedCells[0].RowIndex].Cells[0].Value);
            komut.ExecuteNonQuery();
           
            textBoxUrunAdı.Clear();
            textBoxBirimFiyatı.Clear();
            textBoxAdet.Clear();
            textBoxUretimYılı.Clear();
            Listele("Select * from Urunler");
            con.Close();
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("Select * from Urunler where UrunAdı like '%" + textBoxUrunAdı.Text + "%'", con);
            Listele(komut.CommandText);
            con.Close();
        }
    }
}
