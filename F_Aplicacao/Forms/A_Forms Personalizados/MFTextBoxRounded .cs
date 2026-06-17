using F_Aplicacao.Classes;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.A_Forms_Personalizados
{
    public partial class MFTextBoxRounded : UserControl
    {
        private Color borderColor = ThemeColor.ColorTheme();
        //private Color borderColor = Color.MediumPurple;
        private int borderSize = 2;
        private bool underlinedStyle = false;
        private Color borderFocusColor = ThemeColor.ColorBorderFocus();
        //private Color borderFocusColor = Color.HotPink;
        private bool isFocused = false;

        private int borderRadius = 0;
        private Color placeholderColor = Color.DarkGray;
        private string placeholderText = "";
        private bool isPlaceholder = false;
        private bool isPasswordChar = false;

        public MFTextBoxRounded()
        {
            InitializeComponent();
        }

        //Default Event
        public event EventHandler _TextChanged;

        //Properties
        [Category("MF Code Advance")]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }
        [Category("MF Code Advance")]
        public int BorderSize
        {
            get { return borderSize; }
            set
            {
                borderSize = value;
                this.Invalidate();
            }
        }

        [Category("MF Code Advance")]
        public bool UnderlinedStyle
        {
            get { return underlinedStyle; }
            set
            {
                underlinedStyle = value;
                this.Invalidate();
            }
        }

        [Category("MF Code Advance")]
        public bool PasswordChar
        {
            get { return isPasswordChar; }
            set
            {
                isPasswordChar = value;
                textBoxRounded.UseSystemPasswordChar = value;
            }
        }

        [Category("MF Code Advance")]
        public bool Multiline
        {
            get { return textBoxRounded.Multiline; }
            set { textBoxRounded.Multiline = value; }
        }

        [Category("MF Code Advance")]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set
            {
                base.BackColor = value;
                textBoxRounded.BackColor = value;
            }
        }

        [Category("MF Code Advance")]
        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set
            {
                base.ForeColor = value;
                textBoxRounded.ForeColor = value;
            }
        }

        [Category("MF Code Advance")]
        public override Font Font
        {
            get { return base.Font; }
            set
            {
                base.Font = value;
                textBoxRounded.Font = value;
                if (this.DesignMode)
                    UpdateControlHeight();
            }
        }

        [Category("MF Code Advance")]
        public string Texts
        {
            get
            {
                if (isPlaceholder) return "";
                else return textBoxRounded.Text;
            }
            set
            {
                textBoxRounded.Text = value;
                SetPlaceholder();
            }
        }

        [Category("MF Code Advance")]
        public Color BorderFocusColor
        {
            get { return borderFocusColor; }
            set { borderFocusColor = value; }
        }


        [Category("MF Code Advance")]
        public int BorderRadius
        {
            get { return borderRadius; }
            set
            {
                if (value >= 0)
                {
                    borderRadius = value;
                    this.Invalidate();//Redraw control
                }
            }
        }
        [Category("MF Code Advance")]
        public Color PlaceholderColor
        {
            get { return placeholderColor; }
            set
            {
                placeholderColor = value;
                if (isPlaceholder)
                    textBoxRounded.ForeColor = value;
            }
        }
        [Category("MF Code Advance")]
        public string PlaceholderText
        {
            get { return placeholderText; }
            set
            {
                placeholderText = value;
                textBoxRounded.Text = "";
                SetPlaceholder();
            }
        }

        //Overridden methods

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graph = e.Graphics;
            if (borderRadius > 1)//Rounded TextBox
            {
                //-Fields
                var rectBorderSmooth = this.ClientRectangle;
                var rectBorder = Rectangle.Inflate(rectBorderSmooth, -borderSize, -borderSize);
                int smoothSize = borderSize > 0 ? borderSize : 1;
                using (GraphicsPath pathBorderSmooth = GetFigurePath(rectBorderSmooth, borderRadius))
                using (GraphicsPath pathBorder = GetFigurePath(rectBorder, borderRadius - borderSize))
                using (Pen penBorderSmooth = new Pen(this.Parent.BackColor, smoothSize))
                using (Pen penBorder = new Pen(borderColor, borderSize))
                {
                    //-Drawing
                    this.Region = new Region(pathBorderSmooth);//Set the rounded region of UserControl
                    if (borderRadius > 15) SetTextBoxRoundedRegion();//Set the rounded region of TextBox component
                    graph.SmoothingMode = SmoothingMode.AntiAlias;
                    penBorder.Alignment = System.Drawing.Drawing2D.PenAlignment.Center;
                    if (isFocused) penBorder.Color = borderFocusColor;
                    if (underlinedStyle) //Line Style
                    {
                        //Draw border smoothing
                        graph.DrawPath(penBorderSmooth, pathBorderSmooth);
                        //Draw border
                        graph.SmoothingMode = SmoothingMode.None;
                        graph.DrawLine(penBorder, 0, this.Height - 1, this.Width, this.Height - 1);
                    }
                    else //Normal Style
                    {
                        //Draw border smoothing
                        graph.DrawPath(penBorderSmooth, pathBorderSmooth);
                        //Draw border
                        graph.DrawPath(penBorder, pathBorder);
                    }
                }
            }
            else //Square/Normal TextBox
            {
                //Draw border
                using (Pen penBorder = new Pen(borderColor, borderSize))
                {
                    this.Region = new Region(this.ClientRectangle);
                    penBorder.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;
                    if (isFocused) penBorder.Color = borderFocusColor;
                    if (underlinedStyle) //Line Style
                        graph.DrawLine(penBorder, 0, this.Height - 1, this.Width, this.Height - 1);
                    else //Normal Style
                        graph.DrawRectangle(penBorder, 0, 0, this.Width - 0.5F, this.Height - 0.5F);
                }
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UpdateControlHeight();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.DesignMode)
                UpdateControlHeight();
        }

        //Private methods
        private void UpdateControlHeight()
        {
            if (textBoxRounded.Multiline == false)
            {
                int txtHeight = TextRenderer.MeasureText("Text", this.Font).Height + 1;
                textBoxRounded.Multiline = true;
                textBoxRounded.MinimumSize = new Size(0, txtHeight);
                textBoxRounded.Multiline = false;

                this.Height = textBoxRounded.Height + this.Padding.Top + this.Padding.Bottom;
            }
        }
        #region -> Private methods
        private void SetPlaceholder()
        {
            if (string.IsNullOrWhiteSpace(textBoxRounded.Text) && placeholderText != "")
            {
                isPlaceholder = true;
                textBoxRounded.Text = placeholderText;
                textBoxRounded.ForeColor = placeholderColor;
                if (isPasswordChar)
                    textBoxRounded.UseSystemPasswordChar = false;
            }
            isFocused = false;
        }
        private void RemovePlaceholder()
        {
            if (isPlaceholder && placeholderText != "")
            {
                isPlaceholder = false;
                textBoxRounded.Text = "";
                textBoxRounded.ForeColor = this.ForeColor;
                if (isPasswordChar)
                    textBoxRounded.UseSystemPasswordChar = true;
            }
            isFocused = true;
        }
        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }
        private void SetTextBoxRoundedRegion()
        {
            GraphicsPath pathTxt;
            if (Multiline)
            {
                pathTxt = GetFigurePath(textBoxRounded.ClientRectangle, borderRadius - borderSize);
                textBoxRounded.Region = new Region(pathTxt);
            }
            else
            {
                pathTxt = GetFigurePath(textBoxRounded.ClientRectangle, borderSize * 2);
                textBoxRounded.Region = new Region(pathTxt);
            }
            pathTxt.Dispose();
        }


        private void textBoxRounded_TextChanged(object sender, EventArgs e)
        {
            if (_TextChanged != null)
                _TextChanged.Invoke(sender, e);
        }

        private void textBoxRounded_Click(object sender, EventArgs e)
        {
            this.OnClick(e);
        }

        private void textBoxRounded_MouseEnter(object sender, EventArgs e)
        {
            this.OnMouseEnter(e);
        }

        private void textBoxRounded_MouseLeave(object sender, EventArgs e)
        {
            this.OnMouseLeave(e);
        }

        private void textBoxRounded_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.OnKeyPress(e);
        }


        #endregion

        private void textBoxRounded_KeyDown(object sender, KeyEventArgs e)
        {
            this.OnKeyDown(e);
        }

        private void textBoxRounded_Enter(object sender, EventArgs e)
        {
            this.Invalidate();
            RemovePlaceholder();
        }

        private void textBoxRounded_Leave(object sender, EventArgs e)
        {
            this.Invalidate();
            SetPlaceholder();
        }
    }
}
