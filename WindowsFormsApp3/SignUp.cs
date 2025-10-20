using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class SignUp : Form
    {
        bool drag = false;
        Point start_point = new Point(0, 0);
        private readonly string connectionString;
        public SignUp()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MyDBConnection"].ConnectionString;
        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            drag = true; //drag is your variable flag.
            start_point = new Point(e.X, e.Y);
        }

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {
            if (drag)
            {
                Point p = PointToScreen(e.Location);
                this.Location = new Point(p.X - start_point.X, p.Y - start_point.Y);
            }
        }

        private void panel2_MouseUp(object sender, MouseEventArgs e)
        {
            drag = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm tt");
            lblDate.Text = DateTime.Now.ToString("MMMM dd, yyyy");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            
            txtNIC.Clear();
            txtAdmin.Clear();
            txtPw.Clear();
            txtCon.Clear();
            txtEmail.Clear();
            rbtnMale.Checked = false;
            rbtnFemale.Checked = false;
            txtAdminisPw.Clear();
            txtNIC.Focus();
        }

        private void checkboxShowPw_CheckedChanged(object sender, EventArgs e)
        {
            if (checkboxShowPw.Checked)
            {
                txtAdminisPw.PasswordChar = '\0';
            }
            else
            {
                txtAdminisPw.PasswordChar = '•';
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           LOGIN lOgin = new LOGIN();
            lOgin.Show();
            this.Hide();
        }

        private void MinBtn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void gradientButton1_Click(object sender, EventArgs e)
        {
            // Collect values from textboxes
            
            string NIC = txtNIC.Text;
            string AdminName = txtAdmin.Text;
            string Password = txtPw.Text;
            string Contact = txtCon.Text;
            string Email = txtEmail.Text;
            string gender = rbtnMale.Checked ? "Male" : "Female";
            string AdminPw = txtAdminisPw.Text;
            // Your connection string (update with your DB details)
            //string connString = @"Server=.;Database=YourDBName;Trusted_Connection=True;";

            // Insert SQL query
            string query = "INSERT INTO Admins (NIC, AdminNAme, Password, ContactNo, Email,Gender) " +
                           "VALUES (@NIC,@AdminName, @Password, @ContactNo,@Email, @Gender)";

            using (SqlConnection conn = new SqlConnection(connectionString))

            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Assign parameters
                    //cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@NIC", NIC);
                    cmd.Parameters.AddWithValue("@AdminName", AdminName);
                    cmd.Parameters.AddWithValue("@Password", Password);
                    cmd.Parameters.AddWithValue("@ContactNo", Contact);
                    cmd.Parameters.AddWithValue("@Email", Email);
                    cmd.Parameters.AddWithValue("@Gender", gender);



                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            if (AdminPw == "KBJ2025")

                                MessageBox.Show("SignUP Successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to SignUP.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
    }
}
