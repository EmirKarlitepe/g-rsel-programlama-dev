using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private char[] letters;
        private char centerLetter;
        private List<string> usedWords = new List<string>();
        private int score = 0;
        private List<string> dictionary = new List<string>(); // Sözlüğünüz buraya yüklenecek

        public Form1()
        {
            InitializeComponent();
            LoadDictionary();
            NewLetters();
        }

        private void LoadDictionary()
        {
            // Örnek: sözlüğü buraya ekle veya dosyadan oku
            dictionary = System.IO.File.ReadAllLines("sozluk.txt").ToList();
        }

        private void NewLetters()
        {
            Random rnd = new Random();
            // 7 harfi rastgele seçelim
            letters = dictionary
                .OrderBy(x => rnd.Next())
                .First()
                .ToCharArray()
                .Distinct()
                .Take(7)
                .ToArray();

            if (letters.Length < 7)
                NewLetters(); // eksikse tekrar seç

            centerLetter = letters[0]; // merkez harf
            lblCenterLetter.Text = centerLetter.ToString();
            lblLetters.Text = string.Join(" ", letters);
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string word = txtWord.Text.Trim().ToLower();
            if (!IsValidWord(word))
            {
                lblResult.Text = "Geçersiz kelime!";
                return;
            }

            if (usedWords.Contains(word))
            {
                lblResult.Text = "Zaten kullanıldı!";
                return;
            }

            usedWords.Add(word);
            lstUsedWords.Items.Add(word);
            int puan = CalculateScore(word);
            score += puan;
            lblScore.Text = $"Puan: {score}";
            lblResult.Text = $"Kelime kabul edildi! +{puan} puan";
            txtWord.Clear();
        }

        private bool IsValidWord(string word)
        {
            if (word.Length < 4) return false;
            if (!word.Contains(centerLetter)) return false;
            if (!word.All(c => letters.Contains(c))) return false;
            if (!dictionary.Contains(word)) return false;
            return true;
        }

        private int CalculateScore(string word)
        {
            int points = 0;
            switch (word.Length)
            {
                case 4:
                    points = 1;
                    break;
                case 5:
                    points = 2;
                    break;
                case 6:
                    points = 3;
                    break;
                default:
                    points = 4;
                    break;
            }

            if (word.Distinct().Count() == letters.Length)
                points += 7; // pangram

            return points;
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            letters = letters.OrderBy(x => rnd.Next()).ToArray();
            lblLetters.Text = string.Join(" ", letters);
        }
    }
}
