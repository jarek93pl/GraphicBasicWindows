namespace GraphicBasicWindows
{
    partial class LineAdjustWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LineTicknes = new TrackBar();
            LineMinTransparency = new TrackBar();
            label1 = new Label();
            label2 = new Label();
            openFileDialog1 = new OpenFileDialog();
            button1 = new Button();
            saveFileDialog1 = new SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)LineTicknes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LineMinTransparency).BeginInit();
            SuspendLayout();
            // 
            // LineTicknes
            // 
            LineTicknes.Location = new Point(12, 98);
            LineTicknes.Maximum = 100;
            LineTicknes.Name = "LineTicknes";
            LineTicknes.Size = new Size(776, 69);
            LineTicknes.TabIndex = 0;
            LineTicknes.ValueChanged += LineTicknes_ValueChanged;
            // 
            // LineMinTransparency
            // 
            LineMinTransparency.Location = new Point(12, 223);
            LineMinTransparency.Maximum = 100;
            LineMinTransparency.Name = "LineMinTransparency";
            LineMinTransparency.Size = new Size(776, 69);
            LineMinTransparency.TabIndex = 1;
            LineMinTransparency.ValueChanged += LineTicknes_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 36);
            label1.Name = "label1";
            label1.Size = new Size(123, 25);
            label1.TabIndex = 2;
            label1.Text = "Line Thickness";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 168);
            label2.Name = "label2";
            label2.Size = new Size(184, 25);
            label2.TabIndex = 3;
            label2.Text = "Line min transparency";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Title = "open CutedSourceMozaic.png";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.Location = new Point(12, 391);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 4;
            button1.Text = "save";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.Filter = "PNG files (*.png)|*.png|All files (*.*)|*.*";
            // 
            // LineAdjustWindow
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(LineMinTransparency);
            Controls.Add(LineTicknes);
            Name = "LineAdjustWindow";
            Text = "LineAdjustWindow";
            Load += LineAdjustWindow_Load;
            ((System.ComponentModel.ISupportInitialize)LineTicknes).EndInit();
            ((System.ComponentModel.ISupportInitialize)LineMinTransparency).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TrackBar LineTicknes;
        private TrackBar LineMinTransparency;
        private Label label1;
        private Label label2;
        private OpenFileDialog openFileDialog1;
        private Button button1;
        private SaveFileDialog saveFileDialog1;
    }
}