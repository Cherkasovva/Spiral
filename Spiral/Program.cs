namespace Spiral
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class SpiralCirclesAnimation : Form
    {
        private Timer timer;
        // таймер для обновления анимации
        private float angle = 0f;
        // текущий угол спирали 

        public SpiralCirclesAnimation()
        {
            this.DoubleBuffered = true;
            this.Width = 800;
            this.Height = 800;
            this.Text = "Анимация спирали";

            timer = new Timer();
            timer.Interval = 16; // срабатывание таймера - 16 мс
            timer.Tick += (s, e) => {
                angle += 0.01f;
                this.Invalidate();
            }; // обновление угла и перерисовка формы - обработка события
            timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); // для базовой отрисовки

            Graphics g = e.Graphics; 
            // объект Graphics, через который будем рисовать на форме
            g.TranslateTransform(this.ClientSize.Width / 2, this.ClientSize.Height / 2);

            int numCircles = 50; // количество окружностей
            float spiralStep = 12f; // шаг спирали
            float radiusStep = 2.2f; // шаг радиуса окружностей
            float spiralAngleStep = (float)(Math.PI / 9);
            // шаг угла спирали - на сколько радиан поворачивается
            // каждая следующая окружность относительно предыдущей

            for (int i = 0; i < numCircles; i++)
            {
                float theta = i * spiralAngleStep + angle;
                // угол, под которым будет расположена текущая окружность на спирали
                float spiralRadius = i * spiralStep;
                // для каждой новой окружности радиус спирали становится больше
                float circleRadius = 8 + i * radiusStep;
                // начальный радиус - 8, затем радиус каждой следующей окружности увеличивается

                float x = (float)(spiralRadius * Math.Cos(theta));
                float y = (float)(spiralRadius * Math.Sin(theta));
                // координаты центра окружности
                // получаем точку на расстоянии spiralRadius от центра

                Color color = Color.FromArgb(255, 100 + i * 3 % 155, 100 + i * 7 % 155, 200);
                using (Brush brush = new SolidBrush(color)) // заливка окружности
                {
                    g.FillEllipse(brush, x - circleRadius, y - circleRadius, circleRadius * 2, circleRadius * 2);
                }

                using (Pen pen = new Pen(Color.Black, 1)) // контур окружности
                {
                    g.DrawEllipse(pen, x - circleRadius, y - circleRadius, circleRadius * 2, circleRadius * 2);
                }
            }
        }

        [STAThread]
        public static void Main()
        {
            Application.Run(new SpiralCirclesAnimation());
        }
    }
}