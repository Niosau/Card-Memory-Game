namespace Card_Memory_Game
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cardButton1 = new System.Windows.Forms.Button();
            this.cardButton2 = new System.Windows.Forms.Button();
            this.cardButton3 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Play = new System.Windows.Forms.Button();
            this.card3 = new System.Windows.Forms.PictureBox();
            this.card2 = new System.Windows.Forms.PictureBox();
            this.card1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.End = new System.Windows.Forms.Button();
            this.PlayAgain = new System.Windows.Forms.Label();
            this.YouWin = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.card3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.card2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.card1)).BeginInit();
            this.SuspendLayout();
            // 
            // cardButton1
            // 
            this.cardButton1.Location = new System.Drawing.Point(67, 338);
            this.cardButton1.Name = "cardButton1";
            this.cardButton1.Size = new System.Drawing.Size(75, 23);
            this.cardButton1.TabIndex = 3;
            this.cardButton1.Text = "Card 1";
            this.cardButton1.UseVisualStyleBackColor = true;
            this.cardButton1.Visible = false;
            this.cardButton1.Click += new System.EventHandler(this.cardButton1_Click);
            // 
            // cardButton2
            // 
            this.cardButton2.Location = new System.Drawing.Point(235, 338);
            this.cardButton2.Name = "cardButton2";
            this.cardButton2.Size = new System.Drawing.Size(75, 23);
            this.cardButton2.TabIndex = 4;
            this.cardButton2.Text = "Card 2";
            this.cardButton2.UseVisualStyleBackColor = true;
            this.cardButton2.Visible = false;
            this.cardButton2.Click += new System.EventHandler(this.cardButton2_Click);
            // 
            // cardButton3
            // 
            this.cardButton3.Location = new System.Drawing.Point(411, 338);
            this.cardButton3.Name = "cardButton3";
            this.cardButton3.Size = new System.Drawing.Size(75, 23);
            this.cardButton3.TabIndex = 5;
            this.cardButton3.Text = "Card 3";
            this.cardButton3.UseVisualStyleBackColor = true;
            this.cardButton3.Visible = false;
            this.cardButton3.Click += new System.EventHandler(this.cardButton3_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label1.Location = new System.Drawing.Point(31, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(492, 50);
            this.label1.TabIndex = 6;
            this.label1.Text = "CARD GUESSING GAME GUESS WHICH ONE IS THE ACE";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Play
            // 
            this.Play.Location = new System.Drawing.Point(235, 398);
            this.Play.Name = "Play";
            this.Play.Size = new System.Drawing.Size(75, 23);
            this.Play.TabIndex = 7;
            this.Play.Text = "Play";
            this.Play.UseVisualStyleBackColor = true;
            this.Play.Click += new System.EventHandler(this.Play_Click);
            // 
            // card3
            // 
            this.card3.Image = global::Card_Memory_Game.Properties.Resources.Joker;
            this.card3.Location = new System.Drawing.Point(363, 124);
            this.card3.Name = "card3";
            this.card3.Size = new System.Drawing.Size(160, 198);
            this.card3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.card3.TabIndex = 2;
            this.card3.TabStop = false;
            this.card3.Click += new System.EventHandler(this.card3_Click);
            // 
            // card2
            // 
            this.card2.Image = global::Card_Memory_Game.Properties.Resources.Ace;
            this.card2.Location = new System.Drawing.Point(197, 124);
            this.card2.Name = "card2";
            this.card2.Size = new System.Drawing.Size(160, 198);
            this.card2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.card2.TabIndex = 1;
            this.card2.TabStop = false;
            this.card2.Click += new System.EventHandler(this.card2_Click);
            // 
            // card1
            // 
            this.card1.Image = global::Card_Memory_Game.Properties.Resources.Joker;
            this.card1.Location = new System.Drawing.Point(31, 124);
            this.card1.Name = "card1";
            this.card1.Size = new System.Drawing.Size(160, 198);
            this.card1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.card1.TabIndex = 0;
            this.card1.TabStop = false;
            this.card1.Click += new System.EventHandler(this.card1_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label2.Location = new System.Drawing.Point(193, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 50);
            this.label2.TabIndex = 8;
            this.label2.Text = "(they will be shuffled)";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // End
            // 
            this.End.Location = new System.Drawing.Point(235, 427);
            this.End.Name = "End";
            this.End.Size = new System.Drawing.Size(75, 23);
            this.End.TabIndex = 9;
            this.End.Text = "End";
            this.End.UseVisualStyleBackColor = true;
            this.End.Click += new System.EventHandler(this.End_Click);
            // 
            // PlayAgain
            // 
            this.PlayAgain.BackColor = System.Drawing.Color.Transparent;
            this.PlayAgain.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayAgain.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.PlayAgain.Location = new System.Drawing.Point(189, 338);
            this.PlayAgain.Name = "PlayAgain";
            this.PlayAgain.Size = new System.Drawing.Size(168, 50);
            this.PlayAgain.TabIndex = 10;
            this.PlayAgain.Text = "Play Again?";
            this.PlayAgain.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.PlayAgain.Visible = false;
            // 
            // YouWin
            // 
            this.YouWin.BackColor = System.Drawing.Color.Transparent;
            this.YouWin.Font = new System.Drawing.Font("Comic Sans MS", 40F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.YouWin.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.YouWin.Location = new System.Drawing.Point(67, 9);
            this.YouWin.Name = "YouWin";
            this.YouWin.Size = new System.Drawing.Size(439, 112);
            this.YouWin.TabIndex = 11;
            this.YouWin.Text = "YOU WIN!!!!";
            this.YouWin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.YouWin.Visible = false;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Comic Sans MS", 40F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label3.Location = new System.Drawing.Point(67, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(439, 112);
            this.label3.TabIndex = 12;
            this.label3.Text = "you lose...";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(549, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.YouWin);
            this.Controls.Add(this.PlayAgain);
            this.Controls.Add(this.End);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Play);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cardButton3);
            this.Controls.Add(this.cardButton2);
            this.Controls.Add(this.cardButton1);
            this.Controls.Add(this.card3);
            this.Controls.Add(this.card2);
            this.Controls.Add(this.card1);
            this.Name = "Form1";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.card3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.card2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.card1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox card1;
        private System.Windows.Forms.PictureBox card2;
        private System.Windows.Forms.PictureBox card3;
        private System.Windows.Forms.Button cardButton1;
        private System.Windows.Forms.Button cardButton2;
        private System.Windows.Forms.Button cardButton3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Play;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button End;
        private System.Windows.Forms.Label PlayAgain;
        private System.Windows.Forms.Label YouWin;
        private System.Windows.Forms.Label label3;
    }
}

