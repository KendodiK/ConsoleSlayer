using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleSlayer
{
    internal class MenuForm : Form
    {
        Button newButton, loadButton, saveButton, exitButton;
        private Button[] menuButtons;
        private int selectedIndex;

        public MenuForm()
        {
            InitializeComponent();
            menuButtons = new[] { newButton, loadButton, saveButton, exitButton };
            KeyPreview = true;
            KeyDown += MenuForm_KeyDown;
            //Shown += (sender, e) => UpdateSelection();

            newButton.Click += NewButton_Click;
            loadButton.Click += (sender, e) => MessageBox.Show(this, "Load is not available yet.");
            saveButton.Click += (sender, e) => MessageBox.Show(this, "Save is not available yet.");
            exitButton.Click += (sender, e) => Close();
        }

        public void showMenu()
        {
            this.Show();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(240, 450);
            Cursor.Hide();
            this.BackColor = Color.FromArgb(32, 32, 0);
            this.Name = "Main Menu";
            this.Text = "Main Menu";

            newButton = new Button{
                Top = 50,
                Left = 60,
                Width = 120,
                Height = 60,
                Name = "new_game",
                FlatStyle = FlatStyle.Flat,
                BackgroundImage = Image.FromFile("./imgs/new_game.png"),
                BackgroundImageLayout = ImageLayout.Stretch,
            };
            this.Controls.Add(newButton);
            loadButton = new Button
            {
                Top = 150,
                Left = 60,
                Width = 120,
                Height = 60,
                Name = "load",
                FlatStyle = FlatStyle.Flat,
                BackgroundImage = Image.FromFile("./imgs/load.png"),
                BackgroundImageLayout = ImageLayout.Stretch,
            };
            this.Controls.Add(loadButton);
            saveButton = new Button
            {
                Top = 260,
                Left = 60,
                Width = 120,
                Height = 60,
                Name = "save",
                FlatStyle = FlatStyle.Flat,
                BackgroundImage = Image.FromFile("./imgs/save.png"),
                BackgroundImageLayout = ImageLayout.Stretch,
            };
            this.Controls.Add(saveButton);
            exitButton = new Button
            {
                Top = 350,
                Left = 60,
                Width = 120,
                Height = 60,
                Name = "exit",
                FlatStyle = FlatStyle.Flat,
                BackgroundImage = Image.FromFile("./imgs/exit.png"),
                BackgroundImageLayout = ImageLayout.Stretch,
            };
            this.Controls.Add(exitButton);
            this.ResumeLayout(false);
        }

        private void MenuForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Left)
            {
                selectedIndex = (selectedIndex + menuButtons.Length - 1) % menuButtons.Length;
                //UpdateSelection();
            }
            else if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Right)
            {
                selectedIndex = (selectedIndex + 1) % menuButtons.Length;
                //UpdateSelection();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                menuButtons[selectedIndex].PerformClick();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
            else
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void UpdateSelection()
        {
            for (int i = 0; i < menuButtons.Length; i++)
            {
                menuButtons[i].BackgroundImage = Image.FromFile($"./imgs/{menuButtons[i].Name}.png");
            }

            menuButtons[selectedIndex].BackgroundImage = Image.FromFile($"./imgs/{menuButtons[selectedIndex].Name}_selected.png");
        }

        private void NewButton_Click(object sender, System.EventArgs e)
        {
            Hide();
            using (Form1 game = new Form1())
            {
                game.ShowDialog();
            }

            if (!IsDisposed)
            {
                Show();
                Activate();
                //UpdateSelection();
            }            
        }
    }
}
