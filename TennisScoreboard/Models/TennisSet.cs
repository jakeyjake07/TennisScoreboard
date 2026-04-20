namespace TennisScoreboard.Models
{
    public class TennisSet
    {
        private int _playerAGames = 0;
        private int _playerBGames = 0;
        private const int GamesToWin = 6;
        private const int MinLead = 2;
        private TennisGame _currentGame = new TennisGame();

        public void PlayerScores(char player)
        {

            if (IsSetOver())
            {
                throw new InvalidOperationException("Set is already over.");
            }

            _currentGame.PlayerScores(player);

            if (_currentGame.IsGameOver())
            {
                if (player == 'A')
                {
                    _playerAGames++;
                }
                else
                {
                    _playerBGames++;
                }

                _currentGame.ResetGame();
            }
        }

        public string GetStatusMessage()
        {
            return _currentGame.GetStatusMessage();
        }

        public (string PlayerAScore, string PlayerBScore) GetDisplayScores()
        {
            return _currentGame.GetDisplayScores();
        }

        public (int PlayerA, int PlayerB) GetGameScores()
        {
            return (_playerAGames, _playerBGames);
        }

        public bool IsSetOver()
        {
            return (_playerAGames >= GamesToWin && _playerAGames - _playerBGames >= MinLead) ||
                   (_playerBGames >= GamesToWin && _playerBGames - _playerAGames >= MinLead);
        }

    }
}
