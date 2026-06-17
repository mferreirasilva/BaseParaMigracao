using System.Collections.Generic;
using System.Drawing;

namespace F_Aplicacao.Classes
{
    public static class ThemeColor
    {
        public static Color PrimaryColor { get; set; }
        public static Color SecondaryColor { get; set; }

        public static List<string> ColorList = new List<string>()
        {
            "#3F51B5",
            "#009688",
            "#FF5722",
            "#607D8B",
            "#FF9800",
            "#9C27B2",
            "#2196F3",
            "#EA676C",
            "#EA1A4A",
            "#5978BB",
            "#018790",
            "#0E3441",
            "#00B0AD",
            "#721D47",
            "#EA4833",
            "#EF937E",
            "#F37521",
            "#A12059",
            "#126881",
            "#8BC240",
            "#364D5B",
            "#C7DC5B",
            "#0094BC",
            "#E4126B",
            "#43B76E",
            "#7BCFE9",
            "#B71C46"
        };
        public static Color ChangeColorBrightness(Color color, double correctionFactor)
        {
            double red = color.R;
            double green = color.G;
            double blue = color.B;

            // If correction factor is less than 0, darken color.
            if (correctionFactor < 0)
            {
                correctionFactor = 1 + correctionFactor;
                red *= correctionFactor;
                green *= correctionFactor;
                blue *= correctionFactor;
            }
            // If correction factor is greater than 0, lighte color.
            else
            {
                red = (255-red) * correctionFactor + red;
                green = (255-green) * correctionFactor + green;
                blue  = (255-blue) * correctionFactor + blue;      
            }
            return Color.FromArgb(color.A,(byte)red, (byte)green, (byte)blue);
        }

        public static Color ColorTheme()
        {
            //return Color.FromArgb(126, 158, 108);
            //return Color.FromArgb(98, 102, 244);
            // return Color.FromArgb(105, 105, 105);
            return Color.FromArgb(102, 204, 153);
            // return Color.FromArgb(153,204,153); Verde
            //return Color.WhiteSmoke;
        }

        public static Color ColorThemeSegundario()
        {
            return Color.WhiteSmoke;
            //return Color.FromArgb(102, 204, 153);
        }

        public static Color ColorBorderFocus()
        {
            //return Color.FromArgb(126, 158, 108);
            return Color.LightGreen;
        }

        public static Color ColorFont()
        {
            //return Color.FromArgb(126, 158, 108);
            return Color.Black;
        }
    }
}
