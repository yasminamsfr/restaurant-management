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
namespace Restaurant
{  
    public partial class Plats : Form
    {
        SqlConnection cn = new SqlConnection(@"Server=ZAKARIA-PC\SQLEXPRESS; DataBase=Restaurant; Integrated Security=true");
        SqlCommand cmd;
        SqlDataReader dr;
        public Plats()
        {
            InitializeComponent();
            
            cmd = new SqlCommand("Select CodeCat from Categorie",cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                CategorieBox.Items.Add(dr[0].ToString());
                catupitem.Items.Add(dr[0].ToString());
            }
            dr.Close();
            cn.Close();
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void IDAjouttxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (IDAjttxt.Text == "" || NomAjttxt.Text == "" || PrixAjttxt.Text == "" || CategorieBox.SelectedItem.ToString() == "")
                MessageBox.Show("Remplir tous les champs ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                try
                {
                    cmd = new SqlCommand("insert into plate values (" + IDAjttxt.Text + ",'" + NomAjttxt.Text + "'," + PrixAjttxt.Text + ",'" + CategorieBox.SelectedItem.ToString() + "')", cn);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Le plat a été bien ajouté", "Add State", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error : " + ex.ToString(), "Add State", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (catajtcode.Text == "" || catajtlib.Text == "")
                MessageBox.Show("Remplir tous les champs", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    cmd = new SqlCommand("insert into categorie values ('" + catajtcode.Text + "','" + catajtlib.Text + "')", cn);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cette Categorie a été bien ajouté", "Add Categorie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error : " + ex.ToString(), "Add State", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("select * from plate where codeplat = " + CodeUptxt.Text, cn);
                cn.Open();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Codeuptxt2.Text = dr[0].ToString();
                    nomuptx.Text = dr[1].ToString();
                    prixuptxt.Text = dr[2].ToString();
                    catupitem.SelectedIndex = catupitem.Items.IndexOf(dr[3].ToString());
                }
                dr.Close();
                cn.Close();
            }
            catch { MessageBox.Show("Entrer un code valide !!","Error",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand("Select * from categorie where Codecat = '" + codecatuptx.Text + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                codecatuptxt2.Text = dr[0].ToString();
                libcatuptxt.Text = dr[1].ToString();
            }
            dr.Close();
            cn.Close();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("update plate set Codeplat = " + Codeuptxt2.Text + ",Nomplate = '" + nomuptx.Text + "',Prixplate = " + prixuptxt.Text + ",Codecat = '" + catupitem.SelectedItem.ToString() + "' where codeplat = " + CodeUptxt.Text, cn);
                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Mis à jour reussit !!", "Update State", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Remplir tous les champs ou vérifier les données entrez", "Update State", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("update categorie set codecat = '" + codecatuptxt2.Text + "',Libellecat = '" + libcatuptxt.Text + "' where codecat = '" + codecatuptx.Text + "'", cn);
                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Mis à jour reussit !!", "update State", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error : " + ex.Message, "update State", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (supcodplattxt.Text == "")
                MessageBox.Show("Remplir tous les champs !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    cmd = new SqlCommand("Delete from plate where codeplat = " + supcodplattxt.Text, cn);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Le plat a été bien Supprimer !!", "Delete State", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error : " + ex.Message, "Delete State", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            SqlDataAdapter Da;
            DataTable Dt = new DataTable();
            Da = new SqlDataAdapter("Select * from plate", cn);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            AdminMain AM = new AdminMain();
            this.Hide();
            AM.ShowDialog();
            this.Close();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            Form1 F1 = new Form1();
            this.Hide();
            F1.ShowDialog();
            this.Close();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            LoginAdmin LA = new LoginAdmin();
            this.Hide();
            LA.ShowDialog();
            this.Close();
        }
    }
}
