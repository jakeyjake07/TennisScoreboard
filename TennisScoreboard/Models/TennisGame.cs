namespace TennisScoreboard.Models
{
    public class TennisGame
    {
        private int _playerAScore = 0;
        private int _playerBScore = 0;
        private const int PointsToWin = 4;
        private const int MinLead = 2;

        private static readonly string[] pointNames = { "Love", "Fifteen", "Thirty", "Forty" };

        private static string GetPointNames(int score)
        {
            if (score <= 3)
            {
                return pointNames[score];
            }

            return pointNames[3];
        }
        public void PlayerScores(char player)
        {

            if (IsGameOver())
            {
                throw new InvalidOperationException("Game is already over.");
            }

            if (player == 'A')
            {
                _playerAScore++;
            }
            else if (player == 'B')
            {
                _playerBScore++;
            }

            else throw new ArgumentException("Player must be 'A' or 'B'");
        }

        public string GetStatusMessage()
        {

            if (_playerAScore >= 3 && _playerBScore >= 3)
            {

                if (_playerAScore == _playerBScore)
                {
                    return "Deuce";
                }

                if (_playerAScore - _playerBScore == 1)
                {
                    return "Advantage Player A";
                }

                if (_playerBScore - _playerAScore == 1)
                {
                    return "Advantage Player B";
                }
            }

            if (_playerAScore == _playerBScore)
            {
                return $"{GetPointNames(_playerAScore)}-All";
            }

            return "";
        }

        public (string PlayerAScore, string PlayerBScore) GetDisplayScores()
        {
            if (_playerAScore >= 3 && _playerBScore >= 3)
            {

                if (_playerAScore - _playerBScore == 1)
                {
                    return ("AD", GetPointNames(_playerBScore));
                }

                if (_playerBScore - _playerAScore == 1)
                {
                    return (GetPointNames(_playerAScore), "AD");
                }
            }

            return (GetPointNames(_playerAScore), GetPointNames(_playerBScore));
        }

        public void ResetGame()
        {
            _playerAScore = 0;
            _playerBScore = 0;
        }

        public bool IsGameOver()
        {
            return (_playerAScore >= PointsToWin && _playerAScore - _playerBScore >= MinLead) ||
                   (_playerBScore >= PointsToWin && _playerBScore - _playerAScore >= MinLead);
        }

    }

}
