using UnityEngine;

namespace MiniGames.MG_DinoRun
{
    /// 자식의 RepeatingScroller.speedMultiplier를 이름 규칙으로 자동 세팅
    public class ParallaxGroup : MonoBehaviour
    {
        [Range(0f, 2f)] public float far = 0.4f;
        [Range(0f, 2f)] public float mid = 0.7f;
        [Range(0f, 2f)] public float near = 1.0f;
        [Range(0f, 2f)] public float ground = 1.0f;

        void Start()
        {
            foreach (Transform child in transform)
            {
                var sc = child.GetComponent<RepeatingScroller>();
                if (!sc) continue;

                string n = child.name.ToLower();
                if (n.Contains("far")) sc.speedMultiplier = far;
                else if (n.Contains("mid")) sc.speedMultiplier = mid;
                else if (n.Contains("near")) sc.speedMultiplier = near;
                else if (n.Contains("ground")) sc.speedMultiplier = ground;
            }
        }
    }
}
