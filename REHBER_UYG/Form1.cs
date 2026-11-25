using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace REHBER_UYG
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection bgl = new SqlConnection(@"Data Source=.\SQL2025;Initial Catalog=REHBER;Integrated Security=True");
      
        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter("Select * From KISILER", bgl);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        void Temizle()
        {
           txtAD.Text = "";
              txtSOYAD.Text = "";
                mskTEL.Text = "";
                txtMAIL.Text = "";
                txtAD.Focus();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bgl.Open();
            SqlCommand kmt = new SqlCommand("insert into KISILER (AD,SOYAD,TELEFON,MAIL) values (@p1,@p2,@p3,@p4)", bgl);
            kmt.Parameters.AddWithValue("@p1", txtAD.Text);
            kmt.Parameters.AddWithValue("@p2", txtSOYAD.Text);
            kmt.Parameters.AddWithValue("@p3", mskTEL.Text);
            kmt.Parameters.AddWithValue("@p4", txtMAIL.Text);
            kmt.ExecuteNonQuery();
            bgl.Close();
           
            MessageBox.Show("Kişi Eklendi",txtAD.Text +"" + txtSOYAD.Text);

            Listele();
            Temizle();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            bgl.Open();
            SqlCommand kmt = new SqlCommand("Delete From KISILER where ID=@p1", bgl);
            kmt.Parameters.AddWithValue("@p1", txtID.Text);
            kmt.ExecuteNonQuery();
            bgl.Close();
            Listele();
            MessageBox.Show("Kişi Silindi", txtAD.Text + "" + txtSOYAD.Text);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {      
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtID.Text = dataGridView1.Rows[secilen].Cells[0].Value.ToString();
            txtAD.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtSOYAD.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            mskTEL.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            txtMAIL.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();



        }

        private void button4_Click(object sender, EventArgs e)
        {
            bgl.Open();
            SqlCommand kmt = new SqlCommand("Update KISILER set AD=@p1,SOYAD=@p2,TELEFON=@p3,MAIL=@p4 where ID=@p5", bgl);
            kmt.Parameters.AddWithValue("@p1", txtAD.Text);
            kmt.Parameters.AddWithValue("@p2", txtSOYAD.Text);
            kmt.Parameters.AddWithValue("@p3", mskTEL.Text);
            kmt.Parameters.AddWithValue("@p4", txtMAIL.Text);
            kmt.Parameters.AddWithValue("@p5", txtID.Text);
            kmt.ExecuteNonQuery();
            MessageBox.Show("Kişi Güncellendi", txtAD.Text + "" + txtSOYAD.Text);
            Temizle();
            Listele();
            bgl.Close();


        }
    }
}
