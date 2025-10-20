namespace WindowsFormsApp3
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.MinBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.gradientPanel1 = new GradientPanel();
            this.label14 = new System.Windows.Forms.Label();
            this.gradientButton25 = new Assignment_Programming.GradientButton2();
            this.gradientButton24 = new Assignment_Programming.GradientButton2();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.gradientButton23 = new Assignment_Programming.GradientButton2();
            this.button5 = new System.Windows.Forms.Button();
            this.gradientButton21 = new Assignment_Programming.GradientButton2();
            this.label2 = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.gradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DarkKhaki;
            this.panel2.Controls.Add(this.lblDate);
            this.panel2.Controls.Add(this.lblTime);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.MinBtn);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(629, 41);
            this.panel2.TabIndex = 4;
            this.panel2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel2_MouseDown);
            this.panel2.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel2_MouseMove);
            this.panel2.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel2_MouseUp);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Adobe Fangsong Std R", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(354, 11);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(41, 19);
            this.lblDate.TabIndex = 6;
            this.lblDate.Text = "Date";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Adobe Caslon Pro Bold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.Location = new System.Drawing.Point(272, 11);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(46, 26);
            this.lblTime.TabIndex = 5;
            this.lblTime.Text = "Time";
            // 
            // button2
            // 
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Image = global::WindowsFormsApp3.Properties.Resources.Close_d;
            this.button2.Location = new System.Drawing.Point(576, 0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(48, 39);
            this.button2.TabIndex = 4;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // MinBtn
            // 
            this.MinBtn.Cursor = System.Windows.Forms.Cursors.PanSW;
            this.MinBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Yellow;
            this.MinBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.MinBtn.Font = new System.Drawing.Font("Molot", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinBtn.Location = new System.Drawing.Point(522, 0);
            this.MinBtn.Name = "MinBtn";
            this.MinBtn.Size = new System.Drawing.Size(48, 39);
            this.MinBtn.TabIndex = 3;
            this.MinBtn.Text = "_";
            this.MinBtn.UseVisualStyleBackColor = true;
            this.MinBtn.Click += new System.EventHandler(this.MinBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Stencil", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "KICKBLAST JUDO - DASHBOARD\r\n";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // gradientPanel1
            // 
            this.gradientPanel1.Angle = 0F;
            this.gradientPanel1.BottomColor = System.Drawing.Color.DarkSeaGreen;
            this.gradientPanel1.Controls.Add(this.label14);
            this.gradientPanel1.Controls.Add(this.gradientButton25);
            this.gradientPanel1.Controls.Add(this.gradientButton24);
            this.gradientPanel1.Controls.Add(this.pictureBox1);
            this.gradientPanel1.Controls.Add(this.gradientButton23);
            this.gradientPanel1.Controls.Add(this.button5);
            this.gradientPanel1.Controls.Add(this.gradientButton21);
            this.gradientPanel1.Controls.Add(this.label2);
            this.gradientPanel1.Controls.Add(this.lblWelcome);
            this.gradientPanel1.Controls.Add(this.btnExit);
            this.gradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.gradientPanel1.Name = "gradientPanel1";
            this.gradientPanel1.Size = new System.Drawing.Size(629, 572);
            this.gradientPanel1.TabIndex = 5;
            this.gradientPanel1.TopColor = System.Drawing.Color.RosyBrown;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Location = new System.Drawing.Point(12, 547);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(172, 16);
            this.label14.TabIndex = 44;
            this.label14.Text = "Developed by - CUBE GEN";
            // 
            // gradientButton25
            // 
            this.gradientButton25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.gradientButton25.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gradientButton25.FlatAppearance.BorderSize = 0;
            this.gradientButton25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gradientButton25.Font = new System.Drawing.Font("Popo Font", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gradientButton25.ForeColor = System.Drawing.Color.White;
            this.gradientButton25.Location = new System.Drawing.Point(358, 356);
            this.gradientButton25.Name = "gradientButton25";
            this.gradientButton25.Size = new System.Drawing.Size(174, 123);
            this.gradientButton25.TabIndex = 43;
            this.gradientButton25.Text = "Genarate\r\n\r\nReport";
            this.gradientButton25.UseVisualStyleBackColor = false;
            this.gradientButton25.Click += new System.EventHandler(this.gradientButton25_Click);
            // 
            // gradientButton24
            // 
            this.gradientButton24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.gradientButton24.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gradientButton24.FlatAppearance.BorderSize = 0;
            this.gradientButton24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gradientButton24.Font = new System.Drawing.Font("Popo Font", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gradientButton24.ForeColor = System.Drawing.Color.White;
            this.gradientButton24.Location = new System.Drawing.Point(350, 190);
            this.gradientButton24.Name = "gradientButton24";
            this.gradientButton24.Size = new System.Drawing.Size(182, 136);
            this.gradientButton24.TabIndex = 42;
            this.gradientButton24.Text = "View \r\n\r\nAthlete";
            this.gradientButton24.UseVisualStyleBackColor = false;
            this.gradientButton24.Click += new System.EventHandler(this.gradientButton24_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.ErrorImage = null;
            this.pictureBox1.Image = global::WindowsFormsApp3.Properties.Resources.KickBlast_Judo_LOGO;
            this.pictureBox1.Location = new System.Drawing.Point(12, 47);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(92, 95);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 41;
            this.pictureBox1.TabStop = false;
            // 
            // gradientButton23
            // 
            this.gradientButton23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.gradientButton23.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gradientButton23.FlatAppearance.BorderSize = 0;
            this.gradientButton23.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gradientButton23.Font = new System.Drawing.Font("Popo Font", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gradientButton23.ForeColor = System.Drawing.Color.White;
            this.gradientButton23.Location = new System.Drawing.Point(91, 366);
            this.gradientButton23.Name = "gradientButton23";
            this.gradientButton23.Size = new System.Drawing.Size(229, 113);
            this.gradientButton23.TabIndex = 40;
            this.gradientButton23.Text = "\r\nMonthly    Fee\r\n\r\nCalculator\r\n";
            this.gradientButton23.UseVisualStyleBackColor = false;
            this.gradientButton23.Click += new System.EventHandler(this.gradientButton23_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Transparent;
            this.button5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.button5.Image = global::WindowsFormsApp3.Properties.Resources.Home;
            this.button5.Location = new System.Drawing.Point(3, 491);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(49, 53);
            this.button5.TabIndex = 38;
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // gradientButton21
            // 
            this.gradientButton21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.gradientButton21.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gradientButton21.FlatAppearance.BorderSize = 0;
            this.gradientButton21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gradientButton21.Font = new System.Drawing.Font("Popo Font", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gradientButton21.ForeColor = System.Drawing.Color.White;
            this.gradientButton21.Location = new System.Drawing.Point(122, 200);
            this.gradientButton21.Name = "gradientButton21";
            this.gradientButton21.Size = new System.Drawing.Size(179, 136);
            this.gradientButton21.TabIndex = 37;
            this.gradientButton21.Text = "Register\r\n\r\nAthlete";
            this.gradientButton21.UseVisualStyleBackColor = false;
            this.gradientButton21.Click += new System.EventHandler(this.gradientButton21_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(22, 651);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 16);
            this.label2.TabIndex = 36;
            this.label2.Text = "Developed by - CUBE GEN";
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Orbitron", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.Yellow;
            this.lblWelcome.Location = new System.Drawing.Point(170, 69);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(315, 57);
            this.lblWelcome.TabIndex = 31;
            this.lblWelcome.Text = "DashBoard";
            // 
            // btnExit
            // 
            this.btnExit.AutoSize = true;
            this.btnExit.BackColor = System.Drawing.Color.Red;
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.DarkGreen;
            this.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.OrangeRed;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Mikado Bold DEMO", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.btnExit.Location = new System.Drawing.Point(507, 513);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 35);
            this.btnExit.TabIndex = 30;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(629, 572);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.gradientPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.gradientPanel1.ResumeLayout(false);
            this.gradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button MinBtn;
        private System.Windows.Forms.Label label1;
        private GradientPanel gradientPanel1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label label2;
        private Assignment_Programming.GradientButton2 gradientButton21;
        private System.Windows.Forms.Button button5;
        private Assignment_Programming.GradientButton2 gradientButton23;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Assignment_Programming.GradientButton2 gradientButton24;
        private Assignment_Programming.GradientButton2 gradientButton25;
        private System.Windows.Forms.Label label14;
    }
}