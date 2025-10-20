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
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;


namespace WindowsFormsApp3
{
    public partial class Report : Form

    {
        bool drag = false;
        Point start_point = new Point(0, 0);
        private readonly string connectionString;
        public Report()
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

        }

        private void button3_Click(object sender, EventArgs e)
        {
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Hide();
        }

        private void ViewAthlete_Load(object sender, EventArgs e)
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ShowTable()
        {
            ShowTable();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string kbjId = txtKBJ.Text.Trim();
            if (string.IsNullOrEmpty(kbjId))
            {
                MessageBox.Show("Please enter a KBJ ID.");
                return;
            }

            string query = "SELECT * FROM Athletes_Details1 WHERE KBJ_ID = @KBJ_ID";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {

                    cmd.Parameters.AddWithValue("@KBJ_ID", kbjId);


                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;
                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No record found for the given KBJ ID.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string kbjId = txtKBJ.Text.Trim();
            if (string.IsNullOrEmpty(kbjId))
            {
                MessageBox.Show("Please enter a KBJ ID.");
                return;
            }
                //if (dataGridView1.Rows.Count == 0)
                //{
                //    MessageBox.Show("No data to generate PDF.");
                //    return;
                //}

                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "PDF files|*.pdf", FileName = "MonthlyAthleteReport.pdf" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            using (SqlConnection con = new SqlConnection(connectionString))
                            {
                                string query = @"SELECT FirstName, LastName, BodyWeight,TrainingPlan, WeightCategory, 
                                     MonthlyTrainingFee, PrivateCoachingFee, CompetitionFee, TotalMonthlyFee 
                                     FROM Athletes_Details1 
                                     WHERE KBJ_ID = @KBJ_ID";

                                SqlCommand cmd = new SqlCommand(query, con);
                                cmd.Parameters.AddWithValue("@KBJ_ID", kbjId);

                                con.Open();
                                SqlDataReader reader = cmd.ExecuteReader();

                                if (!reader.HasRows)
                                {
                                    MessageBox.Show("No record found for the given KBJ ID.");
                                    return;
                                }

                                reader.Read(); // Fetch the single athlete

                                // Get athlete details
                                string fullName = reader["FirstName"].ToString() + " " + reader["LastName"].ToString();
                                string weight = reader["BodyWeight"].ToString();
                                string category = reader["WeightCategory"].ToString();
                                string trainingPlan = reader["TrainingPlan"].ToString();
                                string trainingFee = reader["MonthlyTrainingFee"].ToString();
                                string coachingFee = reader["PrivateCoachingFee"].ToString();
                                string competitionFee = reader["CompetitionFee"].ToString();
                                string totalFee = reader["TotalMonthlyFee"].ToString(); // Already in DB

                                reader.Close();

                                // Create PDF
                                Document pdfDoc = new Document(PageSize.A5, 25, 25, 30, 30);
                                PdfWriter.GetInstance(pdfDoc, new FileStream(sfd.FileName, FileMode.Create));
                                pdfDoc.Open();

                                // Add Logo
                                string logoPath = @"D:\SE\Programming\Assignment\Assets\KickBlast Judo LOGO.png"; // Update with your logo path
                                if (File.Exists(logoPath))
                                {
                                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(logoPath);
                                    logo.ScaleToFit(100f, 100f);
                                    logo.Alignment = Element.ALIGN_CENTER;
                                    logo.SpacingAfter = 20f;
                                    pdfDoc.Add(logo);
                                }

                                // Title
                                iTextSharp.text.Font titleFont = FontFactory.GetFont("Helvetica", 18, iTextSharp.text.Font.BOLD);
                                Paragraph title = new Paragraph("Monthly Athlete Report", titleFont)
                                {
                                    Alignment = Element.ALIGN_CENTER,
                                    SpacingAfter = 20f
                                };
                                pdfDoc.Add(title);

                                // Fonts for labels and values
                                iTextSharp.text.Font labelFont = FontFactory.GetFont("Helvetica", 12, iTextSharp.text.Font.BOLD);
                                iTextSharp.text.Font valueFont = FontFactory.GetFont("Helvetica", 12);

                                // Add athlete details
                                pdfDoc.Add(new Paragraph("Athlete Name: " + fullName, labelFont));
                                pdfDoc.Add(new Paragraph("Weight: " + weight, valueFont));
                                pdfDoc.Add(new Paragraph("Weight Category: " + category, valueFont));
                                pdfDoc.Add(new Paragraph("Training Plan: " + trainingPlan, valueFont));
                                pdfDoc.Add(new Paragraph("Monthly Training Fee: Rs" + trainingFee, valueFont));
                                pdfDoc.Add(new Paragraph("Monthly Coaching Fee: Rs" + coachingFee, valueFont));
                                pdfDoc.Add(new Paragraph("Competition Fee: Rs" + competitionFee, valueFont));
                                pdfDoc.Add(new Paragraph("Total Monthly Fee: Rs" + totalFee, labelFont));

                                // Footer
                                Paragraph footer = new Paragraph("Report generated on: " + DateTime.Now.ToString("MMMM dd, yyyy HH:mm"),
                                    FontFactory.GetFont("Helvetica", 10, iTextSharp.text.Font.ITALIC));
                                footer.Alignment = Element.ALIGN_RIGHT;
                                footer.SpacingBefore = 30f;
                                pdfDoc.Add(footer);

                                pdfDoc.Close();

                                MessageBox.Show("Monthly report generated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error generating PDF: " + ex.Message);
                        }
                    }
                }
            
        }
    }
}


