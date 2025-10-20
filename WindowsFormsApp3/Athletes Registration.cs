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
    public partial class Athletes_Registration : Form
    
    {
        bool drag = false;
        Point start_point = new Point(0, 0);
        private readonly string connectionString;
        public Athletes_Registration()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["MyDBConnection"].ConnectionString;
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            drag = true;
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

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MinBtn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else if (result == DialogResult.Cancel)
            {
                this.Close();
            }
           
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void rbtnFemale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtnMale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblCategory_Click(object sender, EventArgs e)
        { 
        }
        private void txtWeight_TextChanged(object sender, EventArgs e)
        {
            string input = txtWeight.Text;
            if (double.TryParse(input, out double weight))
            {
                string category;
                if (weight > 100)
                {
                    category = "Heavyweight";
                }
                else if (weight > 90 && weight <= 100)
                {
                    category = "LightHeavyweight";
                }
                else if (weight > 81 && weight <= 90)
                {
                    category = "Middleweight";
                }
                else if (weight > 73 && weight <= 81)
                {
                    category = "LightMiddleweight";
                }
                else if (weight > 66 && weight <= 73)
                {
                    category = "Lightweight";
                }
                else if (weight <= 66)
                {
                    category = "Flyweight";
                }
                else
                {
                    category = "Invalid Weight";
                }
                lblCategory.Text = category;
            }
            else
            {
                lblCategory.Text = "CATEGORY";  // Reset to default if input is invalid
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtFname.Clear();
            txtLname.Clear();
            dateTimePicker1.Value = DateTime.Now;
            rbtnMale.Checked = false;
            rbtnFemale.Checked = false;
            txtNIC.Clear();
            txtAddress.Clear();
            txtCon.Clear();
            txtEmail.Clear();
            txtWeight.Clear();
            rbtnBeginner.Checked = false;
            rbtnIntermediate.Checked = false;
            rbtnElite.Checked = false;
            //lblCategory.Text = "CATEGORY";
            //lblCategory.Visible = false;
            txtFname.Focus();
            nUpDownCoaching.Value = 0;

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Collect values from textboxes
           
            string Fname = txtFname.Text;
            string Lname = txtLname.Text;
            DateTime DoB = dateTimePicker1.Value;
            string gender = rbtnMale.Checked ? "Male" : "Female";
            string NIC = txtNIC.Text;
            string address = txtAddress.Text;
            string contact = txtCon.Text;
            string email = txtEmail.Text;
            double weight = double.Parse(txtWeight.Text);
            string plan = rbtnBeginner.Checked ? "Beginner" :
                rbtnIntermediate.Checked ? "Intermediate" :
                rbtnElite.Checked ? "elite" : "" ;

            if (plan == "")
            {
                MessageBox.Show("Please select a plan.");
            }
            string category = lblCategory.Text;
            int coachingHours = (int)nUpDownCoaching.Value;
            string competition = rbtnYes.Checked ? "Yes" : rbtnNo.Checked ? "No" : "";
            


            // Your connection string (update with your DB details)
            //string connString = @"Server=.;Database=YourDBName;Trusted_Connection=True;";

            // Insert SQL query
            string query = "INSERT INTO Athletes_Details1 (FirstName, LastName, DoB, Gender, NIC, Address, ContactNo, Email, BodyWeight, TrainingPlan, WeightCategory,CoachingHours,AttendedCompetition) " +
                           "VALUES (@FirstName, @SecondName, @DoB, @Gender, @NIC, @Address, @ContactNo, @Email, @BodyWeight, @TrainingPlan, @WeightCategory,@CoachingHours,@AttendedCompetition)";

            using (SqlConnection conn = new SqlConnection(connectionString)) 

            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Assign parameters
                    //cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@FirstName", Fname);
                    cmd.Parameters.AddWithValue("@SecondName", Lname);
                    cmd.Parameters.AddWithValue("@DoB", DoB);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@NIC", NIC);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@ContactNo", contact);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@BodyWeight", weight);
                    cmd.Parameters.AddWithValue("@TrainingPlan", plan);
                    cmd.Parameters.AddWithValue("@WeightCategory", category);
                    cmd.Parameters.AddWithValue("@CoachingHours", coachingHours);
                    cmd.Parameters.AddWithValue("@AttendedCompetition", competition);



                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Registered Successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to Register Athlete.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            nUpDownCoaching.Maximum = 20;
            nUpDownCoaching.Minimum = 0; // Optional
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string selectedId = txtKBJ.Text.Trim();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT * FROM Athletes_Details1 WHERE KBJ_ID = @Id", con);
                    cmd.Parameters.AddWithValue("@Id", selectedId);
                    SqlDataReader reader = cmd.ExecuteReader();


                    if (reader.Read())
                    {
                        txtFname.Text = reader["FirstName"].ToString();
                        txtLname.Text = reader["LastName"].ToString();
                        dateTimePicker1.Value = Convert.ToDateTime(reader["DoB"]);

                        String gender = reader["Gender"].ToString();

                        if (gender == "Male")
                        {
                            rbtnMale.Checked = true;
                        }
                        else if (gender == "Female")
                        {
                            rbtnFemale.Checked = true;
                        }

                        txtNIC.Text = reader["NIC"].ToString();
                        txtAddress.Text = reader["Address"].ToString();
                        txtCon.Text = reader["ContactNo"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtWeight.Text = reader["BodyWeight"].ToString();

                        String plan = reader["TrainingPlan"].ToString();

                        if (plan == "Beginner")
                        {
                            rbtnBeginner.Checked = true;
                        }
                        else if (plan == "Intermediate")
                        {
                            rbtnIntermediate.Checked = true;
                        }
                        else if (plan == "Elite")
                        {
                            rbtnElite.Checked = true;
                        }
                        lblCategory.Text = reader["WeightCategory"].ToString();
                        nUpDownCoaching.Value = Convert.ToInt32(reader["CoachingHours"]);
                        string competition = reader["AttendedCompetition"].ToString();
                        if (competition == "Yes")
                        {
                            rbtnYes.Checked = true;
                        }
                        else if (competition == "No")
                        {
                            rbtnNo.Checked = true;
                        }

                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading ComboBox;" + ex.Message);
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            {
                int id = int.Parse(txtKBJ.Text);

                string query = "DELETE FROM Athletes_Details1 WHERE KBJ_ID = @KBJ_ID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@KBJ_ID", id);

                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();
                        MessageBox.Show(rows > 0 ? "Record Deleted Successfully!" : "Delete Failed.");
                    }
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Collect values from textboxes
            int id = int.Parse(txtKBJ.Text);   
            string Fname = txtFname.Text;
            string Lname = txtLname.Text;
            DateTime DoB = dateTimePicker1.Value;
            string gender = rbtnMale.Checked ? "Male" : "Female";
            string NIC = txtNIC.Text;
            string address = txtAddress.Text;
            string contact = txtCon.Text;
            string email = txtEmail.Text;
            double weight = double.Parse(txtWeight.Text);
            string plan = rbtnBeginner.Checked ? "Beginner" :
                rbtnIntermediate.Checked ? "Intermediate" :
                rbtnElite.Checked ? "elite" : "";

            if (plan == "")
            {
                MessageBox.Show("Please select a plan.");
            }
            string category = lblCategory.Text;
            int coachingHours = (int)nUpDownCoaching.Value;
            string competition = rbtnYes.Checked ? "Yes" : rbtnNo.Checked ? "No" : "";


            // Update SQL query
            string query = "UPDATE Athletes_Details1 SET FirstName = @FirstName, LastName = @SecondName, DoB = @DoB, Gender = @Gender, NIC = @NIC, Address = @Address, ContactNo = @ContactNo, Email = @Email, BodyWeight = @BodyWeight, TrainingPlan = @TrainingPlan, WeightCategory = @WeightCategory, CoachingHours = @CoachingHours, AttendedCompetition = @AttendedCompetition " +
                           "WHERE KBJ_ID = @KBJ_ID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Assign parameters

                    cmd.Parameters.AddWithValue("@KBJ_ID", id);
                    cmd.Parameters.AddWithValue("@FirstName", Fname);
                    cmd.Parameters.AddWithValue("@SecondName", Lname);
                    cmd.Parameters.AddWithValue("@DoB", DoB);
                    cmd.Parameters.AddWithValue("@Gender", gender);
                    cmd.Parameters.AddWithValue("@NIC", NIC);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@ContactNo", contact);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@BodyWeight", weight);
                    cmd.Parameters.AddWithValue("@TrainingPlan", plan);
                    cmd.Parameters.AddWithValue("@WeightCategory", category);
                    cmd.Parameters.AddWithValue("@CoachingHours", coachingHours);
                    cmd.Parameters.AddWithValue("@AttendedCompetition", competition);


                    try
                    {
                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Record Updated Successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No record found with that ID.");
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