namespace TennisScoreboard.Models
{
    public class TennisMatch
    {
        private int _playerASets = 0;
        private int _playerBSets = 0;
        private const int SetsToWin = 2;
        private TennisSet _currentSet = new TennisSet();

        public int PlayerASets => _playerASets;
        public int PlayerBSets => _playerBSets;

        public void PlayerScores(char player)
        {
            if (IsMatchOver())
            {
                throw new InvalidOperationException("Match is already over.");
            }

            _currentSet.PlayerScores(player);

            if (_currentSet.IsSetOver())
            {
                if (player == 'A')
                {
                    _playerASets++;
                }
                else
                {
                    _playerBSets++;
                }

                _currentSet = new TennisSet();
            }
        }

        public bool IsMatchOver()
        {
            return _playerASets == SetsToWin || _playerBSets == SetsToWin;
        }

        public string GetStatusMessage()
        {
            if (_playerASets == SetsToWin)
            {
                return "Match - Player A wins!";
            }

            if (_playerBSets == SetsToWin)
            {
                return "Match - Player B wins!";
            }

            return _currentSet.GetStatusMessage();
        }

        public (string PlayerAScore, string PlayerBScore) GetDisplayScores()
        {
            if (_playerASets == SetsToWin)
            {
                return ("WINNER!", "");
            }

            if (_playerBSets == SetsToWin)
            {
                return ("", "WINNER!");
            }

            return _currentSet.GetDisplayScores();
        }

        public (int PlayerA, int PlayerB) GetGameScores()
        {
            return _currentSet.GetGameScores();
        }
        public void ResetMatch()
        {
            _playerASets = 0;
            _playerBSets = 0;
            _currentSet = new TennisSet();
        }
    }
}