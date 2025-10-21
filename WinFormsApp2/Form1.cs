using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        int score = 0;
        int timeLeft = 10;
        int highScore = 0;
        bool isGameRunning = false;

        Timer gameTimer = new Timer();

        public Form1()
        {
            InitializeComponent();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
            SetupUI();
        }

        private void SetupUI()
        {
            this.BackColor = Color.FromArgb(30, 30, 30);

            btnClickMe.Text = "¡Haz clic!";
            btnClickMe.Font = new Font("Consolas", 18, FontStyle.Bold);
            btnClickMe.BackColor = Color.DeepSkyBlue;
            btnClickMe.ForeColor = Color.White;
            btnClickMe.FlatStyle = FlatStyle.Flat;
            btnClickMe.Enabled = true;

            lblScore.Text = "Puntos: 0";
            lblScore.ForeColor = Color.White;

            lblTimer.Text = "Tiempo: 10";
            lblTimer.ForeColor = Color.White;
        }

        private void btnClickMe_Click(object sender, EventArgs e)
        {
            if (!isGameRunning)
            {
                isGameRunning = true;
                score = 1;
                timeLeft = 10;
                lblScore.Text = "Puntos: 1";
                lblTimer.Text = "Tiempo: 10";
                gameTimer.Start();
            }
            else
            {
                score++;
                lblScore.Text = $"Puntos: {score}";
            }


        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            lblTimer.Text = $"Tiempo: {timeLeft}";

            if (timeLeft <= 0)
            {
                gameTimer.Stop();
                isGameRunning = false;
                btnClickMe.BackColor = Color.Gray;

                string message = $"¡Juego terminado!\nPuntos: {score}";
                if (score > highScore)
                {
                    highScore = score;
                    message += $"\n🎉 ¡Nuevo récord!";
                }
                else
                {
                    message += $"\nRécord actual: {highScore}";
                }

                MessageBox.Show(message, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset
                lblScore.Text = "Puntos: 0";
                lblTimer.Text = "Tiempo: 10";
                score = 0;


            }
        }
    }
}
