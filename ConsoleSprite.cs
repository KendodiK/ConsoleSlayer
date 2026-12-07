using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleSlayer
{
    internal class ConsoleSprite
    {
        //private Color background, foreground;
        public Image Glyph { get; }

        public ConsoleSprite(string panelUrl)
        {
            //this.background = background;
            //this.foreground = foreground;
            Glyph = Image.FromFile(panelUrl);
        }

        //public Color Background { get => background;}
        //public Color Foreground { get => foreground;}
    }
}
