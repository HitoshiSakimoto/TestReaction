using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp16
{
    public partial class Form1 : Form
    {
        Button btnStart = new Button();
        Button btnReaction = new Button();
        Random rnd = new Random();
        DateTime startTime;
        bool waitingForClick = false;

        public Form1()
        {
            InitializeComponent();

            this.Controls.Add(btnStart);
            this.btnStart.Size = new Size(400, 400);
            this.btnStart.Location = new Point(10, 10);
            this.btnStart.Text = "Start";

            this.Controls.Add(btnReaction);
            this.btnReaction.Size = new Size(400, 400);
            this.btnReaction.Location = new Point(10, 10);
            this.btnReaction.Visible = false;

            settingWindows();
            this.btnStart.Click += btnStart_Click;
            this.btnReaction.Click += btnReaction_Click;

            timer1.Tick += Timer1_Tick;
        }
        private void settingWindows()
        {
            this.CenterToScreen();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Visible = false;
            btnReaction.Visible = true;
            timer1.Start();
            waitingForClick = false;
        }

        public void SetRandomInterval()
        {
            int delay = rnd.Next(2000, 5001);
            timer1.Interval = delay;
        }
        private void btnReaction_Click(object sender, EventArgs e)
        {
            if (waitingForClick)
            {
                TimeSpan reaction = DateTime.Now - startTime;
                MessageBox.Show($"{reaction.TotalMilliseconds:F0} ms");
            }
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            btnReaction.BackColor = Color.LightGreen;
            startTime = DateTime.Now;
            waitingForClick = true;
        }
    }
}
