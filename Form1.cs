using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace MediaPlayerApp
{
    public partial class player : Form
    {
        string mediaFilePath = "";
        SoundPlayer sound = new SoundPlayer();

        public player()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        // ===============================
        // OPEN MEDIA (Video / Audio)
        // ===============================
        private void btnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Media Files|*.mp3;*.wav;*.mp4;*.wmv;*.avi";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                mediaFilePath = ofd.FileName;
                mediaPlayer.URL = mediaFilePath;
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            mediaPlayer.Ctlcontrols.play();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            mediaPlayer.Ctlcontrols.pause();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            mediaPlayer.Ctlcontrols.stop();
        }

        // ===============================
        // LOAD IMAGE
        // ===============================
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }

        // ===============================
        // DRAW GRAPHICS
        // ===============================
        private void btnDraw_Click(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            Pen pen = new Pen(Color.DarkBlue, 4);
            g.DrawRectangle(pen, 10, 10, 120, 70);

            Brush brush = new SolidBrush(Color.FromArgb(150, Color.Red));
            g.FillEllipse(brush, 150, 10, 120, 70);

            g.DrawString("Media Player Demo",
                new Font("Arial", 16, FontStyle.Bold),
                Brushes.Black,
                new PointF(10, 100));
        }

        private void player_Load(object sender, EventArgs e)
        {

        }
    }
}
