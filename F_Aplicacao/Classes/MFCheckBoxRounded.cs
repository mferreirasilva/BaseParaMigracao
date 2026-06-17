using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.ComponentModel;
using System.Windows;
using Size = System.Drawing.Size;

namespace F_Aplicacao.Classes
{
    public class MFCheckBoxRounded : CheckBox
    {
        /* Referencia: -https://www.youtube.com/watch?v=m7Iv6xfjnuw&list=PLwG-AtjFaHdMi6wceN1_atblW-B4R-llj&index=5 */
        // Fields
        private Color onBackColor = Color.MediumBlue;
        private Color onToggleColor = Color.WhiteSmoke;
        private Color offBackColor = Color.Gray;
        private Color offToggleColor = Color.Gainsboro;
        private bool solidStyle = false;


        //Properties
        [Category("MF Botton")]
        public Color OnBackColor
        {
            get
            {
                return onBackColor;
            }
            set
            {
                onBackColor = value;
                this.Invalidate();
            }
        }

        [Category("MF Botton")]
        public Color OnToggleColor
        {
            get
            {
                return onToggleColor;
            }
            set
            {
                onToggleColor = value;
                this.Invalidate();
            }
        }

        [Category("MF Botton")]
        public Color OffBackColor
        {
            get
            {
                return offBackColor;
            }
            set
            {
                offBackColor = value;
                this.Invalidate();
            }
        }

        [Category("MF Botton")]
        public Color OffToggleColor
        {
            get
            {
                return offToggleColor;
            }
            set
            {
                offToggleColor = value;
                this.Invalidate();
            }
        }

        [Category("MF Botton")]
        public override string Text
        {
            get
            {
                return base.Text;
            }
            set
            {

            }
        }

        [Category("MF Botton")]
        [DefaultValue(false)]
        public bool SolidStyle
        {
            get
            {
                return solidStyle;
            }
            set
            {
                solidStyle = value;
                this.Invalidate();
            }
        }

        //Constructor
        public MFCheckBoxRounded()
        {
            this.MinimumSize = new Size(45, 22);
        }

        //Methods

        // Define os angulos do retangulo para a arredondar as bordas
        private GraphicsPath GetFigurePath()
        {
            int arcSize = this.Height - 1;
            Rectangle leftArc = new Rectangle(0, 0, arcSize, arcSize);
            Rectangle rigthtArc = new Rectangle(this.Width - arcSize - 2, 0, arcSize, arcSize);

            GraphicsPath path = new GraphicsPath();
            path.StartFigure();
            path.AddArc(leftArc, 90, 180);
            path.AddArc(rigthtArc, 270, 180);
            path.CloseFigure();

            return path;

        }

        //Define o tamanho do circulo que vai identificar se o checkbox está marcado ou desmarcado
        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            Graphics graph = pevent.Graphics;

            int toogleSize = this.Height - 3;
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            pevent.Graphics.Clear(this.Parent.BackColor);

            //Draw border

            if (this.Checked) // On
            {
                //Draw the control surface
                if (solidStyle)
                {
                    pevent.Graphics.FillPath(new SolidBrush(onBackColor), GetFigurePath());
                }
                else
                {
                    pevent.Graphics.DrawPath(new Pen(onBackColor, 2), GetFigurePath());
                }
                //Draw the toggle
                pevent.Graphics.FillEllipse(new SolidBrush(onToggleColor),
                    new Rectangle(this.Width - this.Height + 1, 2, toogleSize, toogleSize));

            }
            else // Off
            {

                //Draw the control surface
                if (solidStyle)
                {
                    pevent.Graphics.FillPath(new SolidBrush(offBackColor), GetFigurePath());
                }
                else
                {
                    pevent.Graphics.DrawPath(new Pen(offBackColor, 2), GetFigurePath());

                }

                //Draw the toggle
                pevent.Graphics.FillEllipse(new SolidBrush(offToggleColor),
                    new Rectangle(2, 2, toogleSize, toogleSize));
            }
        }
    }

}
