using System;
using System.Drawing;
using System.Numerics;
using System.Threading;
using System.Windows.Forms;

namespace fireworks

{
    internal class Firework
    {
        public Particle[] particleCollection;
        public System.Threading.Timer timer;

        private Random rnd = new Random();
        private Color randomColor;
        private readonly Form1 form;

        public Firework(Form1 form1, int startX, int startY, int size)
        {
            Vector2 start = new Vector2(startX, startY);
            particleCollection = new Particle[size];

            KnownColor[] allcolors = (KnownColor[])Enum.GetValues(typeof(KnownColor));
            KnownColor randomColorName = allcolors[rnd.Next(0, allcolors.Length)];
            randomColor = Color.FromKnownColor(randomColorName);

            this.form = form1;

            for (int i = 0; i < size; i++)
            {
                Random rand = new Random(Guid.NewGuid().GetHashCode());
                Vector2 vector = RandomCirclePoint.GenerateRandomPoint(5, rand);
                particleCollection[i] = new Particle(start, vector, 3);
            }

            timer = new System.Threading.Timer(OnTimerTick, null, 0, 100);
        }

        private void OnTimerTick(object o)
        {
            foreach (Particle p in particleCollection)
            {
                p.Update();

                if (p.time_to_death < 10)
                {
                    form.fireworks.Remove(this);
                    break;
                }
            }

            form.Invalidate();
        }

        public void DrawFirework(Graphics g)
        {
            foreach (Particle p in particleCollection)
            {
                if (p.time_to_death > 5)
                {
                    SolidBrush brush = new SolidBrush(
                        Color.FromArgb(p.time_to_death * 5, randomColor)
                    );

                    p.DrawParticle(g, brush);
                }
            }
        }
    }
}
