using System.Data;
using System.Data;
using System.Data.SqlClient;

using Microsoft.Data.SqlClient;
namespace WinFormsAppOdev
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection("Data Source=CAGLAR;Database=SoftStore;Integrated Security=true;TrustServerCertificate=True;");

        /*
        SqlConnection con = new SqlConnection("Data Source=CAGLAR;Database=SoftStore;Integrated Security=true");
        public void Listele(string komut)
        {
            //  SqlConnection con = new SqlConnection("Data Source=DESKTOP-EBHAI41\SA;Database=SoftMagaza;Integrated Security=true");
            SqlDataAdapter adapter = new SqlDataAdapter(komut, con);
            DataSet ds = new DataSet();
            adapter.Fill(ds);
          //  dataGridView1.DataSource = ds.Tables[0];
        }*/
        private void checkBoxUyeol_CheckedChanged(object sender, EventArgs e)
        {
            FormUyeOl formUyeOl = new FormUyeOl();
            formUyeOl.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBoxKullaniciAdi.Text.Trim();
            string password = textBoxSifre.Text.Trim();

           
                try
                {
                    con.Open();
                    // Use COUNT(*) to check if a record matches the credentials
                    string query = "SELECT COUNT(*) FROM Kullanicilar WHERE KullanıcıAdı = @KullanıcıAdı AND Şifre = @Şifre";

                        SqlCommand cmd = new SqlCommand(query, con);
                    
                        // Add parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@KullanıcıAdı", username);
                        cmd.Parameters.AddWithValue("@Şifre", password);
                
                /*
                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    MessageBox.Show("Giriş Başarılı!");
                }
                */

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count == 1)
                        {
                            MessageBox.Show("Giriş Başarılı!");
                         FormAnaEkran formAnaEkran = new FormAnaEkran();
                        formAnaEkran.Show();

                //    FormMusteri formMusteri = new FormMusteri();
                 //                formMusteri.Show();
                            this.Hide();
                    // Proceed to main application window
                }
                        else
                        {
                            
                            MessageBox.Show("Geçersiz Kullanıcı Adı veya Şifre.");
                        }

                con.Close();
            }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            

        }
    }
}
