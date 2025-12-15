using fireworks;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace fireworks

{
    public partial class Form1 : Form
    {
        internal List<Firework> fireworks = new List<Firework>();
        int curX = 0;
        int curY = 0;

        public Form1()
        {
            InitializeComponent();

            this.BackColor = Color.Black;
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;

            this.Click += Form1_Click;
            this.MouseMove += Form1_MouseMove;
            this.Paint += Form1_Paint;
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            Firework tempFirework = new Firework(this, curX, curY, 50);
            fireworks.Add(tempFirework);
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            curX = e.X;
            curY = e.Y;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (Firework f in fireworks)
                f.DrawFirework(e.Graphics);
        }
    }
}
