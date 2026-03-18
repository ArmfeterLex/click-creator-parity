using System;
using System.Drawing;
using System.Windows.Forms;

namespace proj6
{
    public partial class Form1 : Form
    {
        private int elementCounter = 0;

        public Form1()
        {
            InitializeForm();
            this.MouseClick += Form1_MouseClick;
        }

        private void InitializeForm()
        {
            ClientSize = new Size(800, 600);
            Name = "Form1";
            Text = "Четные - кнопки, нечетные - поля ввода";
            BackColor = Color.White;
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            elementCounter++;

            if (elementCounter % 2 == 0) 
            {
                CreateButton(e.Location);
            }
            else 
            {
                CreateTextBox(e.Location);
            }
        }

        private void CreateButton(Point clickLocation)
        {
            Button button = new Button();
            button.Text = $"Кнопка {elementCounter / 2}";
            button.Size = new Size(100, 30);

            button.Location = clickLocation;

            button.Parent = this;
        }

        private void CreateTextBox(Point clickLocation)
        {
            TextBox textBox = new TextBox();
            textBox.Text = $"Текст {(elementCounter + 1) / 2}";
            textBox.Size = new Size(150, 20);

            textBox.Location = new Point(
                clickLocation.X - textBox.Width,
                clickLocation.Y - textBox.Height
            );

            textBox.Parent = this;
        }
    }
}