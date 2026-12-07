using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleSlayer
{
    public partial class Form1 : Form
    {
        private Game game = new Game();

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;

            this.Width = 1000 + 17;
            this.Height = 1000 + 40;

            game.Run(this);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            game.HandleKey(e.KeyCode);
            if (game.Exited)
            {
                Close();
            }
        }
    }
}
