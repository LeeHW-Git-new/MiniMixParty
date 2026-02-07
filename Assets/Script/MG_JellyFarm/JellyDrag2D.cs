using UnityEngine;

namespace MiniMixParty.JellyFarm
{
    /// <summary>
    /// ���콺�� ������ �巡���ؼ� �̵���Ű�� ������Ʈ
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class JellyDrag2D : MonoBehaviour
    {
        [Header("Options")]
        [SerializeField] private bool _useRigidbodyMove = true;
        [SerializeField] private float _followSpeed = 30f; // Rigidbody Move�� �� ���󰡴� �ӵ�
        [SerializeField] private float _zDepth = 0f;

        private Camera _cam;
        private Rigidbody2D _rb;
        private bool _dragging;
        private Vector3 _grabOffsetWorld;

        private void Awake()
        {
            _cam = Camera.main;
            _rb = GetComponent<Rigidbody2D>();

            // Rigidbody ������ Transform �̵� ������� ����
            if (_rb == null) _useRigidbodyMove = false;
        }

        private void OnMouseDown()
        {
            if (_cam == null) _cam = Camera.main;
            if (_cam == null) return;

            _dragging = true;

            Vector3 mouseWorld = GetMouseWorld();
            _grabOffsetWorld = transform.position - mouseWorld;

            // �巡�� �� ���� �浹�� ƨ��� �� ����
            if (_rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
                _rb.angularVelocity = 0f;
            }
        }

        private void OnMouseUp()
        {
            _dragging = false;
        }

        private void Update()
        {
            if (!_dragging) return;

            Vector3 target = GetMouseWorld() + _grabOffsetWorld;
            target.z = _zDepth;

            if (!_useRigidbodyMove || _rb == null)
            {
                transform.position = target;
            }
        }

        private void FixedUpdate()
        {
            if (!_dragging) return;
            if (!_useRigidbodyMove || _rb == null) return;

            Vector3 target = GetMouseWorld() + _grabOffsetWorld;
            target.z = _zDepth;

            Vector2 next = Vector2.Lerp(_rb.position, (Vector2)target, Time.fixedDeltaTime * _followSpeed);
            _rb.MovePosition(next);
        }

        private Vector3 GetMouseWorld()
        {
            Vector3 mp = Input.mousePosition;
            mp.z = -_cam.transform.position.z; // 2D ī�޶� z ����
            return _cam.ScreenToWorldPoint(mp);
        }
    }
}
