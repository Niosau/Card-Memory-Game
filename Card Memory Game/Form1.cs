using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Card_Memory_Game
{

    public partial class Form1 : Form
    {   
        Random generator = new Random();
        private int randomNumber1;

        public Form1()
        {
            InitializeComponent();
            

        }

        private void randomNumber() {

            

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void card1_Click(object sender, EventArgs e)
        {

        }

        private void card2_Click(object sender, EventArgs e)
        {

        }

        private void card3_Click(object sender, EventArgs e)
        {

        }

        private void Play_Click(object sender, EventArgs e)
        {
            card1.Image = Properties.Resources.CardDown;
            card2.Image = Properties.Resources.CardDown;
            card3.Image = Properties.Resources.CardDown;
            cardButton1.Visible=true;
            cardButton2.Visible = true;
            cardButton3.Visible = true;
            End.Visible = false;
            Play.Visible = false;
            PlayAgain.Visible = false;
            YouWin.Visible = false;
            label3.Visible = false;
        }

        private void cardButton1_Click(object sender, EventArgs e)
        {
          randomNumber1 = generator.Next(1, 4);
            if (randomNumber1 == 1)
            {
                card1.Image = Properties.Resources.Ace;
                cardButton1.Visible = false;
                cardButton2.Visible = false;
                cardButton3.Visible = false;
                End.Visible = true;
                Play.Visible = true;
                PlayAgain.Visible = true;
                YouWin.Visible = true;
            }
            else
            {
                card1.Image = Properties.Resources.Joker;
                cardButton1.Visible = false;
                cardButton2.Visible = false;
                cardButton3.Visible = false;
                End.Visible = true;
                Play.Visible = true;
                PlayAgain.Visible = true;
                label3.Visible = true;
                // Could have made the YOU WIN!!! text change to you lose but im way to lazy
            }



        }

        private void cardButton2_Click(object sender, EventArgs e)
        {
            randomNumber1 = generator.Next(1, 4);
            if (randomNumber1 == 2)
            {
                card2.Image = Properties.Resources.Ace; 
                cardButton1.Visible = false;
                cardButton2.Visible = false;
                cardButton3.Visible = false;
                End.Visible = true;
                Play.Visible = true;
                PlayAgain.Visible = true;
                YouWin.Visible = true;
            }
            else
            {
                card2.Image = Properties.Resources.Joker;
                cardButton1.Visible = false;
                cardButton2.Visible = false;
                cardButton3.Visible = false;
                End.Visible = true;
                Play.Visible = true;
                PlayAgain.Visible = true;
                label3.Visible = true;

            }
        }

        private void cardButton3_Click(object sender, EventArgs e)
        {
            randomNumber1 = generator.Next(1, 4);
            if (randomNumber1 == 3)
            {
                card3.Image = Properties.Resources.Ace;
                cardButton1.Visible = false;
                cardButton2.Visible = false;
                cardButton3.Visible = false;
                End.Visible = true;
                Play.Visible = true;
                PlayAgain.Visible = true;
                YouWin.Visible = true;

            }
            else
            {
                card3.Image = Properties.Resources.Joker;
                cardButton1.Visible = false;
                cardButton2.Visible = false;
                cardButton3.Visible = false;
                End.Visible = true;
                Play.Visible = true;
                PlayAgain.Visible = true;
                label3.Visible = true;
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void End_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
