using System.Windows.Forms;

namespace GraphicBasicWindows
{
    public partial class Form1 : Form
    {
        Bitmap imageMainView;
        Bitmap[] layer = new Bitmap[2];
        public Form1()
        {
            InitializeComponent();
            //this.DoubleBuffered = true;
        }
        public Size ImagesSize
        {
            set
            {
                float pastX = pictureBox1.Size.Width;
                float scaler = pastX / value.Width;

                pictureBox1.Size = value;
                panel1.VerticalScroll.Value = (int)(panel1.VerticalScroll.Value / scaler);
                panel1.HorizontalScroll.Value = (int)(panel1.HorizontalScroll.Value / scaler);
            }
        }
        public Bitmap this[int index]
        {
            get { return layer[index]; }
            set { layer[index] = value; CheckSize(index); }
        }

        private void CheckSize(int i)
        {
            if (imageMainView.Size != layer[i].Size)
            {
                MessageBox.Show("size images are difrent", "wrong data", MessageBoxButtons.OK, MessageBoxIcon.Error);

                Close();

            }
        }

        public void DrawAllLayer()
        {
            using (Graphics graphics = Graphics.FromImage(imageMainView))
            {
                for (int i = 0; i < layer.Length; i++)
                {
                    if (layer[i] != null)
                    {
                        graphics.DrawImage(layer[i], Point.Empty);
                    }
                }
            }
            pictureBox1.Refresh();
        }

        public Form1(Action<Form1> action, Bitmap source)
        {
            InitializeComponent();
            pictureBox1.Size = source.Size;
            imageMainView = (Bitmap)source.Clone();
            pictureBox1.Image = imageMainView;
            action(this);
        }


        private void panel1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                imageMainView.Save(saveFileDialog1.FileName);
            }
        }
    }
}
