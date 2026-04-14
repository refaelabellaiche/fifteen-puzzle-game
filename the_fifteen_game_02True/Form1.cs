using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace the_fifteen_game_02True
{
    public partial class Form1 : Form
    {
        Button movingBtn = null;
        Point btn16Loc;
        public Form1()
        {
            InitializeComponent();

            Random rand = new Random();
            button17.Text = "New Game";
            button17.Font = new Font("Arial ", 8);

            button16.Text = "16";
            button16.Visible = false;
            int numColor = rand.Next(1, 5);



            foreach (Control c in this.Controls)
            {
                if (c is Button && c != button17 && c != button16)
                {
                    c.Font = new Font("Arial Black", 14, FontStyle.Bold);

                }
            }
            foreach (Control c in this.Controls)
            {
                if (c is Button btn && btn.Name.StartsWith("button") && btn != button17 && btn != button16)
                {
                  btn.Text = btn.Name.Replace("button", "");
                }
            }

            switch (numColor)
            {
                case 1:
                    button1.BackColor = Color.Red;
                    button2.BackColor = Color.Green;
                    button3.BackColor = Color.Blue;
                    button4.BackColor = Color.Pink;
                    button5.BackColor = Color.Violet;
                    button6.BackColor = Color.Orange;
                    button7.BackColor = Color.Yellow;
                    button8.BackColor = Color.Cyan;
                    button9.BackColor = Color.Purple;
                    button10.BackColor = Color.Turquoise;
                    button11.BackColor = Color.Coral;
                    button12.BackColor = Color.SeaGreen;
                    button13.BackColor = Color.MediumAquamarine;
                    button14.BackColor = Color.SkyBlue;
                    button15.BackColor = Color.Chocolate;
                    break;
                case 2:
                    button2.BackColor = Color.Red;
                    button3.BackColor = Color.Green;
                    button4.BackColor = Color.Blue;
                    button5.BackColor = Color.Pink;
                    button6.BackColor = Color.Violet;
                    button7.BackColor = Color.Orange;
                    button8.BackColor = Color.Yellow;
                    button9.BackColor = Color.Cyan;
                    button10.BackColor = Color.Purple;
                    button11.BackColor = Color.Turquoise;
                    button12.BackColor = Color.Coral;
                    button13.BackColor = Color.SeaGreen;
                    button14.BackColor = Color.MediumAquamarine;
                    button15.BackColor = Color.SkyBlue;
                    button1.BackColor = Color.Chocolate;
                    break;
                case 3:
                    button3.BackColor = Color.Red;
                    button4.BackColor = Color.Green;
                    button5.BackColor = Color.Blue;
                    button6.BackColor = Color.Pink;
                    button7.BackColor = Color.Violet;
                    button8.BackColor = Color.Orange;
                    button9.BackColor = Color.Yellow;
                    button10.BackColor = Color.Cyan;
                    button11.BackColor = Color.Purple;
                    button12.BackColor = Color.Turquoise;
                    button13.BackColor = Color.Coral;
                    button14.BackColor = Color.SeaGreen;
                    button15.BackColor = Color.MediumAquamarine;
                    button1.BackColor = Color.SkyBlue;
                    button2.BackColor = Color.Chocolate;
                    break;
                case 4:
                    button2.BackColor = Color.Red;
                    button4.BackColor = Color.Green;
                    button6.BackColor = Color.Blue;
                    button8.BackColor = Color.Pink;
                    button10.BackColor = Color.Violet;
                    button12.BackColor = Color.Orange;
                    button14.BackColor = Color.Yellow;
                    button1.BackColor = Color.Cyan;
                    button3.BackColor = Color.Purple;
                    button5.BackColor = Color.Turquoise;
                    button7.BackColor = Color.Coral;
                    button9.BackColor = Color.SeaGreen;
                    button11.BackColor = Color.MediumAquamarine;
                    button13.BackColor = Color.SkyBlue;
                    button15.BackColor = Color.Chocolate;
                    break;
            }




            swish();
            startGame();

        }
        public void startGame()
        {
            foreach (Control c in this.Controls)
            {
                if (c is Button btn && c != button17)
                {
                    btn.Click -= Button_Click;
                    btn.Click += Button_Click;
                }
            }

        }
        public bool check()
        {
            Point P1 = new Point(23, 70);
            Point P2 = new Point(123, 70);
            bool ans = false;
            if (button1.Location == P1 && button2.Location == P2)
                ans = true;

            return ans;
        }

        private void Button_Click(object sender, EventArgs e)
        {

            if (movingBtn != null)
                return;

            Button btn = (Button)sender;
            //if list has b16 change location
            if (Neighbor(btn).Contains(button16))
            {
                movingBtn = btn;
                btn16Loc = movingBtn.Location;
                timer1.Start();
            }
            if (check())
            {
                DialogResult answerUser = MessageBox.Show("Game over !", "Play Again ?", MessageBoxButtons.YesNo);
                if (answerUser == DialogResult.Yes)
                {
                    swish();
                    startGame();
                }
                else
                    Application.Exit();
            }
        }

        public List<Button> Neighbor(object sender)
        {
            Button btn = (Button)sender;

            List<Button> listNeighbors = new List<Button>();
            Point Pn = new Point();
            Point Po = btn.Location;
            Button bHigh = new Button();
            Button bLow = new Button();
            Button bRight = new Button();
            Button bLeft = new Button();
            //HIGH :
            Pn.X = Po.X;
            Pn.Y = Po.Y - 100;
            bHigh.Location = Pn;
            foreach (Control c in this.Controls)
            {
                if (c is Button b && c != button17)
                {
                    if (b.Location == bHigh.Location)
                        listNeighbors.Add(b);
                }
            }
            //BOTTOM :
            Pn.X = Po.X;
            Pn.Y = Po.Y + 100;
            bLow.Location = Pn;
            foreach (Control c in this.Controls)
            {
                if (c is Button b && c != button17)
                {
                    if (b.Location == bLow.Location)
                        listNeighbors.Add(b);
                }
            }
            //RIGHT :
            Pn.X = Po.X + 100;
            Pn.Y = Po.Y;
            bRight.Location = Pn;
            foreach (Control c in this.Controls)
            {
                if (c is Button b && c != button17)
                {
                    if (b.Location == bRight.Location)
                        listNeighbors.Add(b);
                }
            }
            //LEFT  :
            Pn.X = Po.X - 100;
            Pn.Y = Po.Y;
            bLeft.Location = Pn;
            foreach (Control c in this.Controls)
            {
                if (c is Button b && c != button17)
                {
                    if (b.Location == bLeft.Location)
                        listNeighbors.Add(b);
                }
            }
            return listNeighbors;
        }

        public void swish()
        {
            Random random = new Random();
            int[] x_values = { 23, 123, 223, 323 };
            int[] y_values = { 70, 170, 270, 370 };
            List<Point> locations = new List<Point>();

            Point p16 = new Point(323, 370);

            foreach (int x in x_values)
            {
                foreach (int y in y_values)
                {
                    locations.Add(new Point(x, y));
                }
            }
            locations.Remove(p16);


            foreach (Control c in this.Controls)
            {
                if (c is Button btn && c != button17)
                {
                    if (btn.Text == "16")
                        btn.Location = p16;

                    else
                    {

                        if (locations.Count > 0)
                        {
                            int index = random.Next(0, locations.Count);
                            btn.Location = locations[index];
                            locations.RemoveAt(index);
                        }
                        else
                            break;
                    }
                }

            }


        }

        private void button17_Click(object sender, EventArgs e)
        {
            swish();
            startGame();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (movingBtn == null)
                return;
            int speed = 10;

            int targetX = button16.Left - movingBtn.Left;
            int targetY = button16.Top - movingBtn.Top;

            if (Math.Abs(targetX) > speed)
            {
                if (targetX > 0)
                    movingBtn.Left += speed;
                else
                    movingBtn.Left -= speed;
            }
            else
                movingBtn.Left = button16.Left;

            if (Math.Abs(targetY) > speed)
            {
                if (targetY > 0)
                    movingBtn.Top += speed;
                else
                    movingBtn.Top -= speed;
            }
            else
                movingBtn.Top = button16.Top;

            if (movingBtn.Left == button16.Left && movingBtn.Top == button16.Top)
            {
                timer1.Stop();
                button16.Location = btn16Loc;
                movingBtn = null;
            }

        }

    }
}
