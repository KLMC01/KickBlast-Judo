using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Dashboard : Form
    {
        bool drag = false;
        Point start_point = new Point(0, 0);
        public Dashboard()
        {
            InitializeComponent();
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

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
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void gradientButton2_Click(object sender, EventArgs e)
        {

        }

        private void gradientButton21_Click(object sender, EventArgs e)
        {
            Athletes_Registration register = new Athletes_Registration();
            register.Show();
            this.Hide();
        }

        private void gradientButton22_Click(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void gradientButton23_Click(object sender, EventArgs e)
        {
            FeeCalculator calculator = new FeeCalculator();
            calculator.Show();
            this.Hide();
        }

        private void gradientButton24_Click(object sender, EventArgs e)
        {
            ViewAthlete viewAthlete = new ViewAthlete();
            viewAthlete.Show();
            this.Hide();
        }

        private void gradientButton25_Click(object sender, EventArgs e)
        {
            Report viewFee = new Report();
            viewFee.Show();
            this.Hide();
        }
    }
}
