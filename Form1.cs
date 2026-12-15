using System;
using System.Drawing;
using System.Windows.Forms;

namespace ulduztoplama
{
    public partial class Form1 : Form
    {
        int score = 0;
        int time = 30;
        Random r = new Random();

        public Form1()
        {
            InitializeComponent();

            timer1.Interval = 1000;
            timer1.Enabled = false;
            timer2.Enabled = false;

            pictureBox1.Visible = false;
            pictureBox1.Enabled = true;

            button1.Click -= button1_Click;
            button1.Click += button1_Click;

            pictureBox1.Click -= pictureBox1_Click;
            pictureBox1.Click += pictureBox1_Click;

            timer1.Tick -= timer1_Tick;
            timer1.Tick += timer1_Tick;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            score = 0;
            time = 30;

            label2.Text = score.ToString();
            label3.Text = time.ToString();

            button1.Enabled = false;
            pictureBox1.Visible = true;
            pictureBox1.BringToFront();

            MoveStar();

            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time--;
            label3.Text = time.ToString();

            if (time <= 0)
            {
                timer1.Stop();

                pictureBox1.Visible = false;
                button1.Enabled = true;

                MessageBox.Show(
                    "Oyunun sonu!\nYekun xal: " + score,
                    "Ulduz toplama",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            score++;
            label2.Text = score.ToString();
            MoveStar();
        }

        private void MoveStar()
        {
            int maxX = Math.Max(0, panel1.ClientSize.Width - pictureBox1.Width);
            int maxY = Math.Max(0, panel1.ClientSize.Height - pictureBox1.Height);

            int x = r.Next(0, maxX + 1);
            int y = r.Next(0, maxY + 1);

            pictureBox1.Location = new Point(x, y);
            pictureBox1.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
    }
}
