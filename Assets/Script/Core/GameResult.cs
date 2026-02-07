using System.Collections.Generic;

namespace MiniGames.Core
{
    public struct GameResult
    {
        public string GameId;
        public int Score;
        public float PlayTime;
        public bool Success;
        public Dictionary<string, int> Metrics;
    }
}
