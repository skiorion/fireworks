using System;
using System.Numerics;
using System.Drawing;

namespace fireworks

{
    internal class Particle
    {
        public int time_to_death = 50;
        public Vector2 particlePosition;
        public Vector2 particleVector;
        public Vector2 environment = new Vector2(0f, 0f);
        public int size;

        public Particle(Vector2 startPoint, Vector2 vector, int size)
        {
            particlePosition = startPoint;
            particleVector = vector;
            this.size = size;
        }

        public void Update()
        {
            particlePosition = particlePosition + particleVector;
            particleVector = particleVector + environment;
            time_to_death--;
        }

        public void DrawParticle(Graphics g, Brush brush)
        {
            g.FillEllipse(brush, particlePosition.X, particlePosition.Y, size, size);
        }
    }
}
