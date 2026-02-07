using UnityEngine;
using UnityEngine.UI;

namespace MiniGames.App
{
    public class App : MonoBehaviour
    {
        public static App I { get; private set; }
        public SceneService Scenes { get; private set; }
        public SaveService Save { get; private set; }

        public Button Startbtn;

        void Awake()
        {
            if (I != null) { Destroy(gameObject); return; }
            I = this;
            DontDestroyOnLoad(gameObject);

            Scenes = new SceneService();
            Save = new SaveService();
        }

        void Start()
        {
            if (Startbtn) Startbtn.onClick.AddListener(() =>
            {
                Scenes.LoadHub();
            });
        }
    }
}
