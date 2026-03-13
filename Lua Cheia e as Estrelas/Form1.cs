using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AnimacaoLunar
{
    public partial class Form1 : Form
    {
        // Usando System.Windows.Forms.Timer explicitamente para evitar conflitos
        private System.Windows.Forms.Timer animationTimer;
        private List<Star> stars;
        private Random rnd = new Random();

        public Form1()
        {
            // Configurações da Janela
            this.Text = "Noite de Lua Cheia";
            this.Size = new Size(800, 600);
            this.BackColor = Color.Black;
            this.DoubleBuffered = true; 
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeStars();

            // Correção do Timer: Garantindo a instância correta
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 50; // Velocidade da animação (ms)
            animationTimer.Tick += new EventHandler(AnimationTimer_Tick);
            animationTimer.Start();
        }

        private void InitializeStars()
        {
            stars = new List<Star>();
            for (int i = 0; i < 150; i++)
            {
                stars.Add(new Star
                {
                    Position = new Point(rnd.Next(0, 1920), rnd.Next(0, 1080)),
                    Size = rnd.Next(1, 4),
                    Brightness = rnd.Next(100, 255),
                    IsIncreasing = rnd.Next(0, 2) == 0
                });
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            foreach (var star in stars)
            {
                if (star.IsIncreasing)
                    star.Brightness += 5;
                else
                    star.Brightness -= 5;

                if (star.Brightness >= 255) { star.Brightness = 255; star.IsIncreasing = false; }
                if (star.Brightness <= 100) { star.Brightness = 100; star.IsIncreasing = true; }
            }

            // Força o formulário a se redesenhar
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Desenhar Estrelas
            foreach (var star in stars)
            {
                using (Brush starBrush = new SolidBrush(Color.FromArgb(star.Brightness, Color.White)))
                {
                    g.FillEllipse(starBrush, star.Position.X, star.Position.Y, star.Size, star.Size);
                }
            }

            // Desenhar Lua Cheia com Brilho
            int moonX = 450;
            int moonY = 80;
            int moonSize = 130;

            // Aura da Lua
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(moonX - 30, moonY - 30, moonSize + 60, moonSize + 60);
                using (PathGradientBrush pgb = new PathGradientBrush(path))
                {
                    pgb.CenterColor = Color.FromArgb(80, Color.LightCyan);
                    pgb.SurroundColors = new Color[] { Color.Transparent };
                    g.FillEllipse(pgb, moonX - 30, moonY - 30, moonSize + 60, moonSize + 60);
                }
            }

            // Corpo da Lua
            using (SolidBrush moonBrush = new SolidBrush(Color.FromArgb(255, 255, 255, 240)))
            {
                g.FillEllipse(moonBrush, moonX, moonY, moonSize, moonSize);
            }
        }
    }

    public class Star
    {
        public Point Position { get; set; }
        public int Size { get; set; }
        public int Brightness { get; set; }
        public bool IsIncreasing { get; set; }
    }
    
}