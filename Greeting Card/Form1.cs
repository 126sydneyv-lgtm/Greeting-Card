//Title: Greeting Card
//Name: Sydney V.
//Date: Dec 15
//Description: A birthday card with animation and sound
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.Windows.Forms;

namespace Greeting_Card
{
    public partial class Form1 : Form
    {
        //global variables
        bool showCover = true;
        SolidBrush blackBrush = new SolidBrush(Color.Black);
        SolidBrush greenBrush = new SolidBrush(Color.LightGreen);
        SolidBrush purpleBrush = new SolidBrush(Color.Purple);
        SolidBrush redBrush = new SolidBrush(Color.Tomato);
        SolidBrush blueBrush = new SolidBrush(Color.LightBlue);
        SolidBrush darkBlueBrush = new SolidBrush(Color.DarkBlue);
        SolidBrush yellowBrush = new SolidBrush(Color.Yellow);
        Pen blackPen = new Pen(Color.Black, 5);

        int balloonY = 400;
        public Form1()
        {
            InitializeComponent();
        }

        //shows what to draw
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (showCover)
            {
                DrawCover(e.Graphics);
            }
            else
            {
                DrawInside(e.Graphics);
            }
        }
        //draw card cover
        void DrawCover(Graphics g)
        {
            g.Clear(Color.LightPink);

            //title text
            Font titleFont = new Font("Comic Sans MS", 36, FontStyle.Bold);
            g.DrawString("Happy Birthday!", titleFont, purpleBrush, 80, 40);

            //balloons
            g.FillEllipse(redBrush, 100, 150, 80, 100);
            g.FillEllipse(blueBrush, 220, 150, 80, 100);
            g.FillEllipse(greenBrush, 340, 150, 80, 100);

            //strings
            g.DrawLine(blackPen, 140, 250, 140, 320);
            g.DrawLine(blackPen, 260, 250, 260, 320);
            g.DrawLine(blackPen, 380, 250, 380, 320);
        }

        //starts timer and song
        private void Form1_Click(object sender, EventArgs e)
        {
            showCover = false;
            animationTimer.Start();

            SoundPlayer player = new SoundPlayer(Properties.Resources.happyBirthday);
            player.Play();
        }

        //creates annimation
        private void animationTimer_Tick(object sender, EventArgs e)
        {
            balloonY -= 4;
            if (balloonY < -120)
                balloonY = 400;

            Invalidate();
        }
        void DrawInside(Graphics g)
        {
            g.Clear(Color.LightSkyBlue);

            Font insideFont = new Font("Comic Sans MS", 28, FontStyle.Bold);
            g.DrawString("Have the BEST Day Ever!", insideFont, darkBlueBrush, 50, 40);

            //animated balloon
            g.FillEllipse(yellowBrush, 200, balloonY, 100, 130);
            g.DrawLine(blackPen, 250, balloonY + 130, 250, balloonY + 190);
        }
    }
}
