using MiniGames.Core;
using UnityEngine;

namespace MiniGames.MG_DinoRun
{
    [RequireComponent(typeof(Collider2D))]
    public class Obstacle : MonoBehaviour
    {
        public float extraSpeedMultiplier = 1f;
        public float deleteMargin = 2f; // 화면 왼쪽 밖으로 나가면 삭제

        Camera cam;
        float camHalfWidth;

        void Start()
        {
            cam = Camera.main;
            camHalfWidth = cam.orthographicSize * cam.aspect;
            // 충돌은 트리거로
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        void Update()
        {
            var gm = DinoRunGameMode.I;
            if (!gm || gm.State != GameState.Playing) return;

            float spd = gm.CurrentSpeed * extraSpeedMultiplier;
            transform.position += Vector3.left * spd * Time.deltaTime;

            float leftBound = cam.transform.position.x - camHalfWidth - deleteMargin;
            if (transform.position.x < leftBound) Destroy(gameObject);
        }
    }
}
