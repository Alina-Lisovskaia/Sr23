using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sr23
{
    public partial class MainForm : Form
    {
        bool doDraw = false;
        Point CurrentPoint;
        Graphics g;
        int thicknessLine;
        DashStyle styleLine;
        Font drawFont;
        string ds;
        public MainForm()
        {
            InitializeComponent();
        }
        private DashStyle dashStyle(string ds)
        {
            switch (ds)
            {
                case "Custom":
                    styleLine = DashStyle.Custom; break;
                case "Dash":
                    styleLine = DashStyle.Dash; break;
                case "DashDot":
                    styleLine = DashStyle.DashDot; break;
                case "DashDotDot":
                    styleLine = DashStyle.DashDotDot; break;
                case "Dot":
                    styleLine = DashStyle.Dot; break;
                case "Solid":
                    styleLine = DashStyle.Solid; break;
            }
            return styleLine;
        }

        ColorDialog cd = new ColorDialog();
        FontDialog fd = new FontDialog();
        private void FontButton_Click(object sender, EventArgs e)
        {
            DialogResult result = fd.ShowDialog(); 
            if (result == DialogResult.OK)
            {
                drawFont = fd.Font;
            }

        }

        private void ColorForeButton_Click(object sender, EventArgs e)
        {
            DialogResult result = cd.ShowDialog();
            if (DialogResult.OK == result)
            {
                this.ColorForelabel.BackColor = cd.Color;
            }
        }

        private void ColorPeroButton_Click(object sender, EventArgs e)
        {
            DialogResult result = cd.ShowDialog();
            if (DialogResult.OK == result)
            {
                this.ColorPerolabel.BackColor = cd.Color;
            }
        }

        private void ColorBrushButton_Click(object sender, EventArgs e)
        {
            DialogResult result = cd.ShowDialog();
            if (DialogResult.OK == result)
            {
                this.ColorBrushlabel.BackColor = cd.Color;
            }
        }

        private void PainttabPage_MouseDown(object sender, MouseEventArgs e)
        {
            doDraw = true;
            CurrentPoint = e.Location;
        }

        private void PainttabPage_MouseMove(object sender, MouseEventArgs e)
        {
            if(doDraw)
            {
                g = Graphics.FromHwnd(this.PainttabPage.Handle);
                SolidBrush brush = new SolidBrush(this.ColorBrushlabel.BackColor);
                g.FillRectangle(brush, e.X, e.Y, thicknessLine, thicknessLine);
                this.toolStripStatusLabelX.Text = e.X.ToString();
                this.toolStripStatusLabelY.Text = e.Y.ToString();
            }
        }

        private void PainttabPage_MouseUp(object sender, MouseEventArgs e)
        {
            doDraw = false;
        }

        private void SizecomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            thicknessLine = int.Parse(this.SizecomboBox.Text);
        }
        private void ClearPaintButton_Click(object sender, EventArgs e)
        {
            this.PainttabPage.BackColor = Color.White;
            g.Clear(BackColor);
            this.toolStripStatusLabelX.Text = "0"; 
            this.toolStripStatusLabelY.Text = "0";
            SizecomboBox.SelectedIndex = 0; 
            TipcomboBox.SelectedIndex = 0;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            SizecomboBox.SelectedIndex = 0; 
            TipcomboBox.SelectedIndex = 0;
        }

        private void TexttabPage_Click(object sender, EventArgs e)
        {

        }

        private void LineButton_Click(object sender, EventArgs e)
        {
            Graphics g = Graphics.FromHwnd(this.LinetabPage.Handle);
            Pen nPen = new Pen(this.ColorPerolabel.BackColor, thicknessLine);
            nPen.DashStyle = styleLine; // стиль линии

            int x1 = int.Parse(this.X1textBox.Text);
            int y1 = int.Parse(this.Y1textBox.Text);
            int x2 = int.Parse(this.X2textBox.Text); // добавьте новое поле для X2
            int y2 = int.Parse(this.Y2textBox.Text); // добавьте новое поле для Y2

            g.DrawLine(nPen, x1, y1, x2, y2); // рисуем линию

        }

        private void ClearLinebutton_Click(object sender, EventArgs e)
        {
            this.LinetabPage.BackColor = Color.White;
            g.Clear(BackColor);
        }

        private void RecButton_Click(object sender, EventArgs e)
        {
            Graphics g = Graphics.FromHwnd(this.RectangletabPage.Handle);
            Pen nPen = new Pen(this.ColorPerolabel.BackColor, thicknessLine);
            nPen.DashStyle = styleLine;

            int x = int.Parse(this.X1RectextBox.Text);
            int y = int.Parse(this.Y1RectextBox.Text);
            int width = int.Parse(this.WRectextBox.Text);   // добавьте поле для ширины
            int height = int.Parse(this.HRectextBox.Text); // добавьте поле для высоты

            g.DrawRectangle(nPen, x, y, width, height);

        }

        private void ClearRecButton_Click(object sender, EventArgs e)
        {
            this.RectangletabPage.BackColor = Color.White;
            g.Clear(BackColor);
        }

        private void OvButton_Click(object sender, EventArgs e)
        {
            Graphics g = Graphics.FromHwnd(this.OvaltabPage.Handle);
            Pen nPen = new Pen(this.ColorPerolabel.BackColor, thicknessLine);
            nPen.DashStyle = styleLine;

            int x = int.Parse(this.X1OvtextBox.Text);
            int y = int.Parse(this.Y1OvtextBox.Text);
            int width = int.Parse(this.WOvtextBox.Text);
            int height = int.Parse(this.HOvtextBox.Text);

            g.DrawEllipse(nPen, x, y, width, height);

        }

        private void ClearOvButton_Click(object sender, EventArgs e)
        {
            this.OvaltabPage.BackColor = Color.White;
            g.Clear(BackColor);
        }

        private void SectorButton_Click(object sender, EventArgs e)
        {
            Graphics g = Graphics.FromHwnd(this.SectortabPage.Handle);
            Pen nPen = new Pen(this.ColorPerolabel.BackColor, thicknessLine);
            nPen.DashStyle = styleLine;
            //SolidBrush br = new SolidBrush(brushColor);

            int x = int.Parse(this.X1SectextBox.Text);
            int y = int.Parse(this.Y1SectextBox.Text);
            int width = int.Parse(this.WSectextBox.Text);
            int height = int.Parse(this.HSectextBox.Text);

            float startAngle = float.Parse(this.StAngletextBox.Text);
            float sweepAngle = float.Parse(this.SweepAngletextBox.Text);

            // g.FillPie(br, x, y, width, height, startAngle, sweepAngle);
            g.DrawPie(nPen, x, y, width, height, startAngle, sweepAngle);

        }

        private void ClearSecButton_Click(object sender, EventArgs e)
        {
            this.SectortabPage.BackColor = Color.White;
            g.Clear(BackColor);
        }

        private void ArcButton_Click(object sender, EventArgs e)
        {
            Graphics g = Graphics.FromHwnd(this.ArctabPage.Handle);
            Pen nPen = new Pen(this.ColorPerolabel.BackColor, thicknessLine);
            nPen.DashStyle = styleLine;
            //SolidBrush br = new SolidBrush(brushColor);

            int x = int.Parse(this.X1ArctextBox.Text);
            int y = int.Parse(this.Y1ArctextBox.Text);
            int width = int.Parse(this.WArctextBox.Text);
            int height = int.Parse(this.HArctextBox.Text);

            float startAngleArc = float.Parse(this.StAngleArctextBox.Text);
            float sweepAngleArc = float.Parse(this.SwAngleArctextBox.Text);

            g.DrawArc(nPen, x, y, width, height, startAngleArc, sweepAngleArc);

            //текст
            //Rectangle drawRect = new Rectangle(x1, y1, w, h);
            //SolidBrush drawBrush = new SolidBrush(fontColor);
            //StringFormat drawFormat = new StringFormat();
            //drawFormat.Alignment = StringAlignment.Center; 
            //g.DrawString(drawStringText, drawFont, drawBrush, drawRect, drawFormat);

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            this.ArctabPage.BackColor = Color.White;
            g.Clear(BackColor);
        }

        private void TipcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ds = this.TipcomboBox.Text;
            styleLine = dashStyle(ds);
        }

        private void TextButton_Click(object sender, EventArgs e)
        {
            Graphics g = Graphics.FromHwnd(this.TexttabPage.Handle);
            Pen nPen = new Pen(this.ColorPerolabel.BackColor, thicknessLine);
            nPen.DashStyle = styleLine;

            int x = int.Parse(this.X1TexttextBox.Text);
            int y = int.Parse(this.Y1TexttextBox.Text);
            int width = int.Parse(this.WTexttextBox.Text);   // добавьте поле для ширины
            int height = int.Parse(this.HTexttextBox.Text); // добавьте поле для высоты
            Rectangle drawRec = new Rectangle(x, y, width, height);
            g.DrawRectangle(nPen, x, y, width, height);
            string drawStringText = this.StrtextBox.Text;
            SolidBrush drawBrush = new SolidBrush(this.ColorForelabel.BackColor);
            StringFormat drawFormat = new StringFormat();
            drawFormat.Alignment = StringAlignment.Center;
            g.DrawString(drawStringText, drawFont, drawBrush, drawRec, drawFormat);
        }
    }
}
