using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TennisScoreboard.Models;

namespace TennisScoreboard.Views
{
    public partial class MainWindow : Window
    {
        private TennisMatch _match;

        public MainWindow()
        {
            InitializeComponent();
            _match = new TennisMatch();
            UpdateScoreDisplay();
        }

        private void PlayerButton_Click(object sender, RoutedEventArgs e)
        {
            char player = (char)((Button)sender).Tag.ToString()[0];
            _match.PlayerScores(player);
            UpdateScoreDisplay();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _match.ResetMatch();
            UpdateScoreDisplay();
        }

        private void UpdateScoreDisplay()
        {
            var (scoreA, scoreB) = _match.GetDisplayScores();
            var (gamesA, gamesB) = _match.GetGameScores();

            PlayerAScoreText.Text = scoreA;
            PlayerBScoreText.Text = scoreB;
            StatusText.Text = _match.GetStatusMessage();
            PlayerASets.Text = _match.PlayerASets.ToString();
            PlayerBSets.Text = _match.PlayerBSets.ToString();
            PlayerAGames.Text = gamesA.ToString();
            PlayerBGames.Text = gamesB.ToString();
            StatusText.Foreground = _match.IsMatchOver() ? Brushes.LightGreen : Brushes.White;

            EnableButtons(!_match.IsMatchOver());
        }

        private void EnableButtons(bool enabled)
        {
            PlayerAButton.IsEnabled = enabled;
            PlayerBButton.IsEnabled = enabled;
        }

    }
}