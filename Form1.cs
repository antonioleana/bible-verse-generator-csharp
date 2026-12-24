using System.Numerics;

struct Verse
{
    public string book;
    public int chapter;
    public string verse;
    public string parabole;

    public Verse(string v1, int v2, string v3, string v4)
    {
        book = v1;
        chapter = v2;
        verse = v3;
        parabole = v4;
    }
};
namespace Bible_Verse_Generator
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        List<Verse> verses = new List<Verse>();
        private void Form1_Load(object sender, EventArgs e)
        {
            label2.Text = "";
            label4.Text = "";
            label6.Text = "";
            textBox1.Visible = false;

            Verse verse1 = new Verse("Genesis", 5, "27"    , "God created mankind in his image, in the image of God he created them, \nmale and female he created them");
            verses.Add(verse1);
            Verse verse2 = new Verse("Ephesians", 4, "30"  , "And do not grieve the Holy Spirit of God, with whom you were sealed for \nthe day of redemption.");
            verses.Add(verse2);
            Verse verse3 = new Verse("Psalm", 118, "6"     , "The Lord is with me; I will not be afraid. What can mere mortals do to me?");
            verses.Add(verse3);
            Verse verse4 = new Verse("Luke", 2, "6-7"      , "While they were there, the time came for the baby to be born, and she gave \nbirth to her firstborn, a son. She wrapped him in cloths and placed him in a \nmanger, because there was no guest room available for them.");
            verses.Add(verse4);
            Verse verse5 = new Verse("Phillipians", 3, "14", "I press on toward the goal to win the prize for which God has called me \nheavenward in Christ Jesus.");
            verses.Add(verse5);
            Verse verse6 = new Verse("John", 14, "27"      , "Peace I leave with you; my peace I give you. Not as the world gives do I give\n to you. Do not let your hearts be troubled or afraid");
            verses.Add(verse6);
            Verse verse7 = new Verse("Romans", 15, "13"    , "May the God of hope fill you with all joy and peace as you trust in him,\n so that you may overflow with hope by the power of the Holy Spirit");
            verses.Add(verse7);
            Verse verse8 = new Verse("Isaiah", 40, "31"    , "But those who hope in the Lord will renew their strength. They will soar\n on wings like eagles; they will run and not grow weary, they will walk and not\n be faint");
            verses.Add(verse8);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonVerse_Click(object sender, EventArgs e)
        {
            label7.Text = "";
            textBox1.Visible = true;

            Random rand = new Random();

            int index = rand.Next(verses.Count);
            string paraboleText = verses[index].parabole;
            string textBoxText = textBox1.Text;
            while (string.Equals(textBoxText, verses[index].parabole, StringComparison.OrdinalIgnoreCase))
            {
                index = rand.Next(verses.Count);
            }
            label2.Text = verses[index].book;
            label4.Text = verses[index].chapter.ToString();
            label6.Text = verses[index].verse;
            textBox1.Text = "\"" + verses[index].parabole + "\"";
            AutoSizeTextBox(textBox1);
        }

        private void AutoSizeTextBox(TextBox txt)
        {
            // Define margins for padding around the text
            const int x_margin = 0;
            const int y_margin = 2;

            // Measure the size of the text with the current font
            Size size = TextRenderer.MeasureText(txt.Text, txt.Font);

            // Set the client size of the TextBox based on the measured text size and margins
            txt.ClientSize = new Size(size.Width + x_margin, size.Height + y_margin);
        }
    }
}
