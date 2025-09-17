using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication24
{
    public partial class Form1 : Form
    {
        
        Bitmap frame;
        hero h;
        coin [] c;
        PictureBox[]  pictureBox;
        public Form1()
        {
            InitializeComponent();
            Cursor.Hide();
            frame = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            c = new coin[10];

            pictureBox3.BackColor = Color.Transparent;
            Random R;
            R = new Random();
            h = new hero(pictureBox4.Width, pictureBox4.Height, R);
            for (int i = 0; i < 10; i++)
            {
                c[i] = new coin(pictureBox4.Width, pictureBox4.Height,R);
            }
            
            
            
  
        }
        int left;
        private void timer1_Tick(object sender, EventArgs e)
        {
           
            left--;
            if (left < -pictureBox1.Width) left = 0;
            Graphics g1 = Graphics.FromImage(frame);
            g1.DrawImage(pictureBox1.BackgroundImage, left, 0, pictureBox1.Width, pictureBox1.Height);
            g1.DrawImage(pictureBox1.BackgroundImage, left+ pictureBox1.Width, 0, pictureBox1.Width, pictureBox1.Height);

            for (int i = 0; i < 10; i++)
            {
                frame=c[i].draw(pictureBox3, frame);
                if (c[i].y > h.y && c[i].y < h.y + 200 && c[i].x<200)
                {
                    c[i].x = pictureBox4.Width;
                    play ();
                }
            }
            h.draw(pictureBox2, frame);
            pictureBox4.Image = frame;
            
            


        }

        private void pictureBox4_MouseMove(object sender, MouseEventArgs e)
        {
            h.y = e.Y;
            
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
           

           
        }
        void play()
        {
            System.Media.SoundPlayer player = new System.Media.SoundPlayer();

            player.SoundLocation = "coin-sound.wav";
            player.Play();
        }


    }
    class coin
    {
       public  int x, y,trottle=0;
        int frame_n = 0;
        public Random R;
       public coin(int w,int h,Random r)
        {
            R = r;
            frame_n= R.Next(0,6);
            x = R.Next(0,w-240)+200;
            y = R.Next(0, h-80)+40;
        }
        public Bitmap draw(PictureBox coin, Bitmap frame)
        {
            Bitmap b;
            b = new Bitmap(40,40);
            Graphics g=Graphics.FromImage(b);
            Graphics g1 = Graphics.FromImage(frame);
            g.DrawImage(coin.BackgroundImage, -frame_n*40, 0,240,40);
            g1.DrawImage(b,x,y,40,40);
            x--;
            trottle++;
             if (trottle == 4)
            { trottle = 0;
                frame_n++;
            }
            
            
            if (frame_n == 6)
                {
                frame_n = 0;
                }
            return frame;
        }
    }
    class hero
    {
       public  int x, y, trottle = 0;
        int frame_n = 0;
        public Random R;
        public hero(int w, int h, Random r)
        {
            R = r;
            frame_n = R.Next(0, 6);
            x =0;
            y = 100;
        }
        public Bitmap draw(PictureBox coin, Bitmap frame)
        {
            Bitmap b;
            b = new Bitmap( 2079/7, 203);
            Graphics g = Graphics.FromImage(b);
            Graphics g1 = Graphics.FromImage(frame);
            g.DrawImage(coin.BackgroundImage, -frame_n * (2079 / 7-3), 0, 2079, 203);
            g1.DrawImage(b, x, y, 200, 200);

            trottle++;
            if (trottle == 16)
            {
                trottle = 0;
                frame_n++;
            }


            if (frame_n == 7)
            {
                frame_n = 0;
            }
            return frame;
        }
    }
}
