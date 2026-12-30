using Graphicdll;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Windows.Forms;

namespace GraphicBasicWindows
{
    public partial class LineAdjustWindow : Form
    {
        Size sizeImage;
        Bitmap sourceImage, bitmap1;
        Form1 form1;
        private int numberRectagleX;
        private int numberRectagleY;
        BitmapData b0locked;
        public LineAdjustWindow(Form1 x)
        {
            InitializeComponent();
            form1 = x;

        }

        public LineAdjustWindow(Form1 x, int numberRectagleX, int numberRectagleY) : this(x)
        {
            this.numberRectagleX = numberRectagleX;
            this.numberRectagleY = numberRectagleY;
        }

        private void LineAdjustWindow_Load(object sender, EventArgs e)
        {
            string path = null;
            const string NameSource = "CutedSourceMozaic.png";
            if (File.Exists(NameSource))
            {
                path = NameSource;
            }
            else
            {
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    path = openFileDialog1.FileName;
                }
                else
                {
                    Close();
                    return;
                }
            }

            sourceImage = (Bitmap)Bitmap.FromFile(path);
            sizeImage = sourceImage.Size;
            bitmap1 = new Bitmap(sizeImage.Width, sizeImage.Height);
            b0locked = sourceImage.LockBits(new Rectangle(Point.Empty, sizeImage), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            form1[1] = bitmap1;
            LineTicknes_ValueChanged(this, EventArgs.Empty);
        }
        void LoadParameters(out float minTransapercy, out int size)
        {
            minTransapercy = LineMinTransparency.Value * 0.01f;
            size = LineTicknes.Value;

        }
        private void LineTicknes_ValueChanged(object sender, EventArgs e)
        {
            LoadParameters(out float minTransapercy, out int size);
            var b1locked = bitmap1.LockBits(new Rectangle(Point.Empty, sizeImage), System.Drawing.Imaging.ImageLockMode.ReadWrite, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            GraphicProcesing.DrawFramesGrid(b0locked.Scan0, b1locked.Scan0, b0locked.Stride, sizeImage, numberRectagleX, numberRectagleY, size, minTransapercy);
            bitmap1.UnlockBits(b1locked);
            form1.DrawAllLayer();
            Text = $"ticknes {size} min trasparent :{minTransapercy}";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                using var ImageForSave = (Bitmap)bitmap1.Clone();
                ImageForSave.Save(saveFileDialog1.FileName);
            }
        }
    }
}
