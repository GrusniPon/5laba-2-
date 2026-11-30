using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _5laba_2_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
       
        public MainWindow()
        {
            InitializeComponent();

        }

        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            List<BoardGame> gamesList = new List<BoardGame>()
            {
                new CardGame { game = "Покер" },
                new GameWithBoard { game = "Монополия в Особняке\"X\"" },
                new GameWichFigure { game = "Шашки" },
                new Chess { game = "Шахматы" }
            };

            string game = GameBox.Text;
            string gamers = Gamers.Text;

            if (gamers == string.Empty && game != string.Empty)
            {
                ResultTextBlock.Text = gamesList[0].TrueGame(game);
            }

            if (game == string.Empty && gamers != string.Empty)
            {
                int.Parse(gamers);
                ResultTextBlock.Text = gamesList[0].TrueGame(gamers);
            }

            if (gamers != string.Empty && game != string.Empty)
            {
                int a = int.Parse(gamers); 
                bool check = gamesList[0].TrueGame(a, game);

                if (check == true)
                {
                    switch (game)
                    {
                        case "Покер":
                            ResultTextBlock.Text = gamesList[0].GameMaster() + gamesList[0].GetInfo();
                            break;
                        case "Монополия в Особняке\"X\"":
                            ResultTextBlock.Text = gamesList[1].GameMaster() + gamesList[1].GetInfo();
                            break;
                        case "Шашки":
                            ResultTextBlock.Text = gamesList[2].GameMaster() + gamesList[2].GetInfo();
                            break;
                        case "Шахматы":
                            ResultTextBlock.Text = gamesList[3].GameMaster() + gamesList[3].GetInfo();
                            break;
                        


                    }
                }
                else if (check == false)
                {
                    ResultTextBlock.Text = "Колличество играков не соответствует игре";
                }
                
            }

        }
    }
}