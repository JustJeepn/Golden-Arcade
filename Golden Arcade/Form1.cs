
using System.Media;
namespace Golden_Arcade
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // "Thread.Sleep()" changes the refresh rate in milliseconds (i.e Thread.Sleep(1000) is equal to 1 whole second)
            // "outputLabel.Text = "" " changes the text label with every refresh rate
            SoundPlayer startGame = new SoundPlayer("Resources/gamestart.wav");
            startGame.Play();

            startButton.Visible = false;
            outputLabel.Visible = true;
            outputLabel.Text = "Game will start in: 3...";
            Refresh();
            Thread.Sleep(1000);

            outputLabel.Text = "Game will start in: 2...";
            Refresh();
            Thread.Sleep(1000);

            outputLabel.Text = "Game will start in: 1...";
            Refresh();
            Thread.Sleep(1000);

            outputLabel.Text = "GO!!";
            this.BackColor = Color.Green;
            Refresh();
            Thread.Sleep(1000);
            outputLabel.Visible = false;

            Refresh();
            Thread.Sleep(2500);
            startButton.Visible = true;
            this.BackColor = Color.Black;
            outputLabel.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}