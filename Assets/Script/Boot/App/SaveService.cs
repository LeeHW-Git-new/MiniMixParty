namespace MiniGames.App
{
    public class SaveService
    {
        string KeyBest(string gameId) => $"BEST_{gameId}";

        public int GetBest(string gameId) => UnityEngine.PlayerPrefs.GetInt(KeyBest(gameId), 0);

        public void SetBest(string gameId, int value)
        {
            var cur = GetBest(gameId);
            if (value > cur)
            {
                UnityEngine.PlayerPrefs.SetInt(KeyBest(gameId), value);
                UnityEngine.PlayerPrefs.Save();
            }
        }
    }
}
