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
    public partial class FormMusteri : Form
    {
        public FormMusteri()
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
            dataGridViewMusteri.DataSource = ds.Tables[0];
        }


        private void buttonMusteri_Click(object sender, EventArgs e)
        {

            con.Open();
            SqlCommand komut = new SqlCommand("insert into Musteriler(MusteriAdı,Ulke,Sehir,Adres)values(@MusteriAdı,@Ulke,@Sehir,@Adres)", con);

            komut.Parameters.AddWithValue("@MusteriAdı", textBoxMusteriAdı.Text);
            komut.Parameters.AddWithValue("@Ulke", textBoxUlke.Text);
            komut.Parameters.AddWithValue("@Sehir", textBoxSehir.Text);
            komut.Parameters.AddWithValue("@Adres", textBoxAdres.Text);



            komut.ExecuteNonQuery();

            Listele("Select * from Musteriler");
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
            Listele("Select * from Musteriler");
            con.Close();
        }

        private void dataGridViewMusteri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridViewMusteri.SelectedCells[0].RowIndex;
            textBoxMusteriAdı.Text = dataGridViewMusteri.Rows[satir].Cells[1].Value.ToString();
            textBoxUlke.Text = dataGridViewMusteri.Rows[satir].Cells[2].Value.ToString();
            textBoxSehir.Text = dataGridViewMusteri.Rows[satir].Cells[3].Value.ToString();
            textBoxAdres.Text = dataGridViewMusteri.Rows[satir].Cells[4].Value.ToString();


        }


        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("update Musteriler set MusteriAdı=@MusteriAdı, Ulke=@Ulke, Sehir=@Sehir, Adres=@Adres where MusteriNo=@MusteriNo", con);
            komut.Parameters.AddWithValue("@MusteriNo", dataGridViewMusteri.Rows[dataGridViewMusteri.SelectedCells[0].RowIndex].Cells[0].Value);
            komut.Parameters.AddWithValue("@MusteriAdı", textBoxMusteriAdı.Text);
            komut.Parameters.AddWithValue("@Ulke", textBoxUlke.Text);
            komut.Parameters.AddWithValue("@Sehir", textBoxSehir.Text);
            komut.Parameters.AddWithValue("@Adres", textBoxAdres.Text);
            komut.ExecuteNonQuery();

            Listele("Select * from Musteriler");
            con.Close();
            
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("delete from Musteriler where MusteriNo=@MusteriNo", con);
            komut.Parameters.AddWithValue("@MusteriNo", dataGridViewMusteri.Rows[dataGridViewMusteri.SelectedCells[0].RowIndex].Cells[0].Value);
            komut.ExecuteNonQuery();
          
            textBoxMusteriAdı.Clear();
            textBoxUlke.Clear();
            textBoxSehir.Clear();
            textBoxAdres.Clear();
            Listele("Select * from Musteriler");

            con.Close();
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("Select * from Musteriler where MusteriAdı like '%" + textBoxMusteriAdı.Text + "%'", con);
            Listele(komut.CommandText);
            con.Close();
        }
    }
}
