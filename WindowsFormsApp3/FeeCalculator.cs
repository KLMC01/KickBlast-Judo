using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace WindowsFormsApp3
{
    public partial class FeeCalculator : Form
    
    {
        bool drag = false;
        Point start_point = new Point(0, 0);
        private readonly string connectionString;
        public FeeCalculator()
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

        private void label7_Click(object sender, EventArgs e)
        {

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
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Hide();
        }

        private void AthletesUpdate_Load(object sender, EventArgs e)
        {
            
        }

        private void gradientPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void button6_Click(object sender, EventArgs e)
        {
            

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            decimal trainingFee = 0, coachingFee = 0, competitionFee = 0;

            // Try parsing each label value
            string selectedMonth = dateTimePicker1.Value.ToString("MMMM");
            decimal.TryParse(lblTrainFee.Text.Trim(), out trainingFee);
            decimal.TryParse(lblCoachFee.Text.Trim(), out coachingFee);
            decimal.TryParse(lblCompet.Text.Trim(), out competitionFee);

            decimal total = trainingFee + coachingFee + competitionFee;

            lblTotal.Text = $" {total:F2}";

            if (string.IsNullOrWhiteSpace(txtKBJ.Text))
            {
                MessageBox.Show("Please enter KBJ ID before saving.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Athletes_Details1
                     SET Month = @Month,
                         MonthlyTrainingFee = @MonthlyTrainingFee,
                         PrivateCoachingFee = @PrivateCoachingFee,
                         CompetitionFee = @CompetitionFee,
                         TotalMonthlyFee = @TotalMonthlyFee
                     WHERE KBJ_ID = @KBJ_ID";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@KBJ_ID", txtKBJ.Text.Trim());
                cmd.Parameters.AddWithValue("@Month", selectedMonth);
                cmd.Parameters.AddWithValue("@MonthlyTrainingFee", trainingFee);
                cmd.Parameters.AddWithValue("@PrivateCoachingFee", coachingFee);
                cmd.Parameters.AddWithValue("@CompetitionFee", competitionFee);
                cmd.Parameters.AddWithValue("@TotalMonthlyFee", total);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Monthly fee details saved successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving monthly fee: " + ex.Message);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void roundedGroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            String KbjId = txtKBJ.Text.Trim();
            if (KbjId == "")
            {
                MessageBox.Show("Please enter a KBJ ID.");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT FirstName, LastName,DoB, Gender,BodyWeight, TrainingPlan, WeightCategory,CoachingHours, AttendedCompetition FROM Athletes_Details1 WHERE KBJ_ID = @KBJ_ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@KBJ_ID", KbjId);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        lblAthleteName.Text = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();
                        lblTrainPlan.Text = reader["TrainingPlan"].ToString();
                        lblWCategory.Text = reader["WeightCategory"].ToString();
                        lblGender.Text = reader["Gender"].ToString();
                        lblAge.Text = ((DateTime.Now.Year) - Convert.ToDateTime(reader["DoB"]).Year).ToString();
                        lblWeight.Text = reader["BodyWeight"].ToString() + " kg";
                        lblCoaching.Text = reader["CoachingHours"].ToString();
                        lblCompetition.Text = reader["AttendedCompetition"].ToString();



                        decimal monthlyTrainingFee = 0;
                        switch (lblTrainPlan.Text.ToLower())
                        {
                            case "beginner":
                                monthlyTrainingFee = 250.00m * 4;
                                break;
                            case "intermediate":
                                monthlyTrainingFee = 300.00m * 4;
                                break;
                            case "elite":
                                monthlyTrainingFee = 350.00m * 4;
                                break;
                            default:
                                monthlyTrainingFee = 0.00m;
                                break;
                        }
                        lblTrainFee.Text = $" {monthlyTrainingFee:F2}";


                        decimal hourlyRate = 90.50m;
                        decimal hours = Convert.ToDecimal(reader["CoachingHours"]);
                        decimal coachingFee = hours * hourlyRate;
                        lblCoachFee.Text = $" {coachingFee:F2}";

                        decimal competitionFee = reader["AttendedCompetition"].ToString().ToLower() == "yes" ? 220.00m : 0.00m;
                        lblCompet.Text = $" {competitionFee:F2}";
                    }
                    else
                    {
                        MessageBox.Show("No athlete found with the provided KBJ_ID.");
                    }
                    reader.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void label22_Click(object sender, EventArgs e)
        {


        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if (lblTrainPlan.Text.ToLower() != "beginner")
            //{
            //    decimal competitionFee = checkBox1.Checked ? 220.00m : 0.00m; 
            //    lblCompet.Text = $" {competitionFee:F2}";
            //}
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtKBJ.Clear();
            lblTotal.Text = "0.00";
            lblAthleteName.Text = ".";
            lblTrainPlan.Text = ".";
            lblWCategory.Text = ".";
            lblGender.Text = ".";
            lblAge.Text = ".";
            lblWeight.Text = ".";
            lblCoaching.Text = ".";
            lblCompetition.Text = ".";
            lblCoachFee.Text = "0.00";
            lblCompet.Text = "0.00";
            lblTrainFee.Text = "0.00";
            txtKBJ.Focus();


        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
