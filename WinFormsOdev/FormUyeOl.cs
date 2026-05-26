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
    public partial class FormUyeOl : Form
    {
        public FormUyeOl()
        {
            InitializeComponent();
            dataGridViewUyeler.Visible = false;
            buttonList.Visible = false;
        }
        SqlConnection con = new SqlConnection("Data Source=CAGLAR;Database=SoftStore;Integrated Security=true;TrustServerCertificate=True;");


        public void Listele(string komut)
        {
            //  SqlConnection con = new SqlConnection("Data Source=DESKTOP-EBHAI41\SA;Database=SoftMagaza;Integrated Security=true");
            SqlDataAdapter adapter = new SqlDataAdapter(komut, con);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
            dataGridViewUyeler.DataSource = ds.Tables[0];
        }


        private void buttonUyeOl_Click(object sender, EventArgs e)
        {

            con.Open();
            SqlCommand komut = new SqlCommand("insert into Kullanicilar(KullanıcıAdı,Şifre,Mail,Telefon)values(@KullanıcıAdı,@Şifre,@Mail,@Telefon)", con);

            komut.Parameters.AddWithValue("@KullanıcıAdı", textBoxKullanıcıAdı.Text);
            komut.Parameters.AddWithValue("@Şifre", textBoxSifre.Text);
            komut.Parameters.AddWithValue("@Mail", textBoxMail.Text);
            komut.Parameters.AddWithValue("@Telefon", textBoxTelefon.Text);



            komut.ExecuteNonQuery();
            con.Close();
            // Listele("Select * from Kullanicilar");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
            this.Close();
        }

        public void Goster()
        {
            dataGridViewUyeler.Visible = true;
            buttonList.Visible = true;
        }

        private void FormUyeOl_Load(object sender, EventArgs e)
        {


        }

        private void dataGridViewUyeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int satir = dataGridViewUyeler.SelectedCells[0].RowIndex;
            //int satir = e.RowIndex;
            textBoxKullanıcıAdı.Text = dataGridViewUyeler.Rows[e.RowIndex].Cells[1].Value.ToString();
            textBoxSifre.Text = dataGridViewUyeler.Rows[e.RowIndex].Cells[2].Value.ToString();
            textBoxMail.Text = dataGridViewUyeler.Rows[e.RowIndex].Cells[3].Value.ToString();
            textBoxTelefon.Text = dataGridViewUyeler.Rows[e.RowIndex].Cells[4].Value.ToString();

        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("update Kullanicilar set KullanıcıAdı=@KullanıcıAdı, Şifre=@Şifre, Mail=@Mail, Telefon=@Telefon where KullanıcıNo=@KullanıcıNo", con);
            komut.Parameters.AddWithValue("@KullanıcıNo", dataGridViewUyeler.Rows[dataGridViewUyeler.SelectedCells[0].RowIndex].Cells[0].Value);
            komut.Parameters.AddWithValue("@KullanıcıAdı", textBoxKullanıcıAdı.Text);
            komut.Parameters.AddWithValue("@Şifre", textBoxSifre.Text);
            komut.Parameters.AddWithValue("@Mail", textBoxMail.Text);
            komut.Parameters.AddWithValue("@Telefon", textBoxTelefon.Text);
            komut.ExecuteNonQuery();
            Listele("Select * from Kullanicilar");
            con.Close();
            
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("delete from Kullanicilar where KullanıcıNo=@KullanıcıNo", con);
            komut.Parameters.AddWithValue("@KullanıcıNo", dataGridViewUyeler.Rows[dataGridViewUyeler.SelectedCells[0].RowIndex].Cells[0].Value);
            komut.ExecuteNonQuery();
            
            textBoxKullanıcıAdı.Clear();
            textBoxSifre.Clear();
            textBoxMail.Clear();
            textBoxTelefon.Clear();
            Listele("Select * from Kullanicilar");

            con.Close();
        }

        private void buttonFind_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand komut = new SqlCommand("Select * from Kullanicilar where KullanıcıAdı like '%" + textBoxKullanıcıAdı.Text + "%'", con);
            Listele(komut.CommandText);
            con.Close();
        }

        private void buttonList_Click(object sender, EventArgs e)
        {
            con.Open();
            Listele("Select * from Kullanicilar");
            con.Close();
        }
    }
}
