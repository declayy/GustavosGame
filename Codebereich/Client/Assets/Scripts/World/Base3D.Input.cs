using UnityEngine;

namespace GustavosGame.Client
{
    public partial class Base3D
    {
        readonly GestureOwnership _gesture = new GestureOwnership();
        int _touchCount;
        bool _rightMouseOwned;
        Vector2 _touchStart;

        bool IsUiPointer(Vector2 position) => UiModalOpen || PointerOverUI(position);

        void PanCamera(Vector2 delta)
        {
            float worldPerPixel = 2f * _cam.orthographicSize / Mathf.Max(1, Screen.height);
            var change = (-_cam.transform.right * delta.x - _cam.transform.up * delta.y) * worldPerPixel;
            change.y = 0f;
            _pivot += change;
            UpdateCamera();
        }

        void HandleCameraInput()
        {
            if (Input.touchCount > 0)
            {
                var first = Input.GetTouch(0);
                if (_touchCount == 0)
                {
                    _touchStart = first.position;
                    _gesture.Begin(IsUiPointer(first.position));
                }
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var pointer = Input.GetTouch(i);
                    if (Input.touchCount > 1 && (pointer.phase == TouchPhase.Began || _touchCount < 2))
                        _gesture.AddPointer(IsUiPointer(pointer.position));
                    if (pointer.phase == TouchPhase.Canceled) _gesture.Cancel();
                }
                if (UiModalOpen) _gesture.Cancel();
                _gesture.Move(Vector2.Distance(_touchStart, first.position));
                if (_gesture.CanMove && Input.touchCount >= 2)
                {
                    var second = Input.GetTouch(1);
                    var before = (second.position - second.deltaPosition) - (first.position - first.deltaPosition);
                    var after = second.position - first.position;
                    if (before.magnitude > 1f && after.magnitude > 1f)
                    {
                        _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize * before.magnitude / after.magnitude, MinSize, _worldMode ? WorldMaxSize : MaxSize);
                        _yaw -= Vector2.SignedAngle(before, after);
                    }
                    PanCamera((first.deltaPosition + second.deltaPosition) * 0.5f);
                }
                else if (_gesture.CanMove && first.phase == TouchPhase.Moved && Vector2.Distance(_touchStart, first.position) > 8f)
                    PanCamera(first.deltaPosition);
                if (Input.touchCount == 1 && first.phase == TouchPhase.Ended && _gesture.End()) TrySelect(first.position);
                _touchCount = Input.touchCount;
                return; // Do not process Unity's emulated mouse events for the same touch.
            }
            if (_touchCount > 0) { _touchCount = 0; _gesture.Cancel(); return; }
            var mouse = (Vector2)Input.mousePosition;
            bool blocked = IsUiPointer(mouse);
            if (UiModalOpen) _gesture.Cancel();
            if (!blocked)
            {
                float scroll = Input.GetAxis("Mouse ScrollWheel");
                _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize - scroll * ZoomSpeed, MinSize, _worldMode ? WorldMaxSize : MaxSize);
                if (Input.GetKeyDown(KeyCode.Q)) _yaw -= 45f;
                if (Input.GetKeyDown(KeyCode.E)) _yaw += 45f;
                UpdateCamera();
            }
            if (Input.GetMouseButtonDown(1)) _rightMouseOwned = !blocked;
            if (Input.GetMouseButton(1) && _rightMouseOwned && !UiModalOpen) { _yaw += Input.GetAxis("Mouse X") * RotSpeed; UpdateCamera(); }
            if (Input.GetMouseButtonUp(1)) _rightMouseOwned = false;
            if (Input.GetMouseButtonDown(0))
            {
                _gesture.Begin(blocked);
                _lastMouse = _downMouse = Input.mousePosition;
            }
            else if (Input.GetMouseButton(0))
            {
                var delta = Input.mousePosition - _lastMouse;
                _lastMouse = Input.mousePosition;
                float distance = (Input.mousePosition - _downMouse).magnitude;
                _gesture.Move(distance);
                if (_gesture.CanMove && distance > 8f) PanCamera(delta);
            }
            else if (Input.GetMouseButtonUp(0) && _gesture.End()) TrySelect();
        }
    }
}
