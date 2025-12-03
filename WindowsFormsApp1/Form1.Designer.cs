namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblCenterLetter;
        private System.Windows.Forms.Label lblLetters;
        private System.Windows.Forms.TextBox txtWord;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Button btnShuffle;
        private System.Windows.Forms.ListBox lstUsedWords;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCenterLetter = new System.Windows.Forms.Label();
            this.lblLetters = new System.Windows.Forms.Label();
            this.txtWord = new System.Windows.Forms.TextBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.btnShuffle = new System.Windows.Forms.Button();
            this.lstUsedWords = new System.Windows.Forms.ListBox();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblCenterLetter
            this.lblCenterLetter.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.lblCenterLetter.Location = new System.Drawing.Point(150, 20);
            this.lblCenterLetter.Size = new System.Drawing.Size(50, 50);
            this.lblCenterLetter.Text = "A";
            this.lblCenterLetter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblLetters
            this.lblLetters.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.lblLetters.Location = new System.Drawing.Point(50, 80);
            this.lblLetters.Size = new System.Drawing.Size(300, 50);
            this.lblLetters.Text = "A B C D E F G";
            this.lblLetters.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // txtWord
            this.txtWord.Location = new System.Drawing.Point(50, 150);
            this.txtWord.Size = new System.Drawing.Size(200, 22);

            // btnCheck
            this.btnCheck.Location = new System.Drawing.Point(260, 150);
            this.btnCheck.Size = new System.Drawing.Size(75, 25);
            this.btnCheck.Text = "Kontrol";
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);

            // btnShuffle
            this.btnShuffle.Location = new System.Drawing.Point(150, 200);
            this.btnShuffle.Size = new System.Drawing.Size(100, 30);
            this.btnShuffle.Text = "Karıştır";
            this.btnShuffle.Click += new System.EventHandler(this.btnShuffle_Click);

            // lstUsedWords
            this.lstUsedWords.Location = new System.Drawing.Point(50, 250);
            this.lstUsedWords.Size = new System.Drawing.Size(200, 150);

            // lblScore
            this.lblScore.Location = new System.Drawing.Point(260, 250);
            this.lblScore.Size = new System.Drawing.Size(100, 25);
            this.lblScore.Text = "Puan: 0";

            // lblResult
            this.lblResult.Location = new System.Drawing.Point(50, 420);
            this.lblResult.Size = new System.Drawing.Size(300, 25);
            this.lblResult.Text = "";

            // Form1
            this.ClientSize = new System.Drawing.Size(400, 460);
            this.Controls.Add(this.lblCenterLetter);
            this.Controls.Add(this.lblLetters);
            this.Controls.Add(this.txtWord);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.btnShuffle);
            this.Controls.Add(this.lstUsedWords);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.lblResult);
            this.Name = "Form1";
            this.Text = "Spelling Bee";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
