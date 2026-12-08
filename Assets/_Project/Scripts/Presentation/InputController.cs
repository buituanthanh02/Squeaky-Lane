using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using SqueakyLane.Core.Solver;
using SqueakyLane.Game;

namespace SqueakyLane.Presentation
{
    // 030: mỗi ngón tay là một cử chỉ riêng. Bấm nhanh hai xe, hai ngón chồng nhau thì cả hai xe đều nhận lệnh;
    // chỉ khi hai ngón cùng di chuyển để tách ra hoặc chụm lại mới là phóng to.
    public sealed class InputController : MonoBehaviour
    {
        // Id của con trỏ chuột khi thử trong Editor; id ngón tay của Unity không âm.
        public const int MouseId = -1;

        private sealed class Finger
        {
            public int Id;
            public Vector2 Start, Now;
            public CarView Car;
            public CarGesture Gesture;
            public Vector2 Axis;
            // 040: đã giữ bao lâu, giây.
            public float Age;
            // Đã ra lệnh xong, hoặc không chạm xe nào: chỉ còn dùng để nhận phóng to.
            public bool Spent, Lifted;
            // 042: nhấn chỗ trống; nhấn trúng thân xe; đang kéo khung nhìn; chỗ đã kéo tới.
            public bool Open, Direct, Panning;
            public Vector2 Last;
        }

        private Camera boardCamera;
        private GameConfig config;
        private BoardView board;
        private EventSystem pointerOwner;
        private PointerEventData uiPointer;
        private readonly List<RaycastResult> uiHits = new List<RaycastResult>(16);
        private readonly List<Finger> fingers = new List<Finger>(4);
        private readonly List<Finger> turn = new List<Finger>(4);
        public bool Accepting { get; set; }
        public event Action<SolverMove> Command;
        // Lệnh chạy xe vừa phát là do vuốt hay chạm; bài tập 019 dùng để dạy từng cách.
        public bool LastCommandWasSwipe { get; private set; }
        public event Action CarSelected;
        // 029: đang chọn xe cho booster — chạm vào xe chỉ chọn xe đó, không ra lệnh chạy hay xoay.
        public bool Picking { get; set; }
        public event Action<int> Picked;
        // 028: chụm hai ngón (hoặc lăn chuột khi thử trong Editor): tỉ lệ đổi, điểm giữa, quãng dời (pixel).
        public event Action<float, Vector2, Vector2> Pinched;
        public event Action PinchEnded;
        private bool pinching;
        private float pinchApart;
        private Vector2 pinchMiddle;
        public bool IsPinching => pinching;
        // 042: đang phóng to thì giữ và vuốt để xem quanh bãi; quãng dời tính bằng pixel màn hình.
        public event Action<Vector2> Panned;
        // Bãi có đang dời được không (người chơi đã phóng to và còn phần khuất).
        public Func<bool> CanPan { get; set; }
        private bool PanOpen => CanPan != null && CanPan();
        // 035: vùng màn hình bị thứ nằm ngoài uGUI che (nút DEV): ngón nhấn ở đó không chạm bãi.
        public Func<Vector2, bool> Blocked { get; set; }

        public void Initialize(Camera camera, BoardView view, GameConfig settings)
        { boardCamera = camera; board = view; config = settings; CancelAll(); }

        private bool OverUI(Vector2 position)
        {
            var owner = EventSystem.current; if (owner == null) return false;
            if (pointerOwner != owner) { pointerOwner = owner; uiPointer = new PointerEventData(owner); }
            // Raycast ngay tại con trỏ tránh phụ thuộc Update của EventSystem đã chạy trước hay chưa.
            uiPointer.Reset(); uiPointer.position = position; uiHits.Clear(); owner.RaycastAll(uiPointer, uiHits);
            return uiHits.Count > 0;
        }

        private void Update()
        {
            if (!Accepting) { CancelAll(); EndPinch(); return; }
            if (Input.touchCount > 0)
            {
                // Có cảm ứng thì bỏ qua chuột mô phỏng, không xử lý một ngón hai lần.
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var touch = Input.GetTouch(i);
                    if (touch.phase == TouchPhase.Began) { Press(touch.fingerId, touch.position); }
                    else if (touch.phase == TouchPhase.Ended) { Lift(touch.fingerId, touch.position); }
                    else if (touch.phase == TouchPhase.Canceled) { Drop(touch.fingerId); }
                    else { Move(touch.fingerId, touch.position); }
                }
            }
            else
            {
                if (Input.GetMouseButtonDown(0)) { Press(MouseId, Input.mousePosition); }
                else if (Input.GetMouseButton(0)) { Move(MouseId, Input.mousePosition); }
                if (Input.GetMouseButtonUp(0)) { Lift(MouseId, Input.mousePosition); }
                // Ngón biến mất mà không báo nhả (mất focus): bỏ, không để kẹt xe đang được chọn.
                else if (!Input.GetMouseButton(0)) { CancelAll(); pinching = false; }
                float wheel = Input.mouseScrollDelta.y;
                if (wheel != 0)
                {
                    Pinched?.Invoke(1 + wheel * .1f, Input.mousePosition, Vector2.zero);
                    PinchEnded?.Invoke();
                }
            }

            Resolve(Mathf.Min(Time.unscaledDeltaTime, .05f));
        }

        // Press/Move/Lift/Drop/Resolve tách khỏi Input để test được thao tác nhiều ngón.
        public void Press(int id, Vector2 position)
        {
            if (!Accepting) { return; }
            Drop(id);
            if (OverUI(position) || !boardCamera.pixelRect.Contains(position) || Blocked != null && Blocked(position)) { return; }
            var finger = new Finger { Id = id, Start = position, Now = position };
            if (pinching) { finger.Spent = true; fingers.Add(finger); return; }
            var ray = boardCamera.ScreenPointToRay(position);
            CarView car = null;
            Vector3 point = default;
            if (Physics.Raycast(ray, out var hit, 100))
            {
                car = hit.collider.GetComponentInParent<CarView>();
                point = hit.point;
            }

            finger.Direct = car != null;
            // Thứ tự ưu tiên: trúng xe, rồi trụ xoay, rồi xe gần nhất ngay cạnh ngón.
            if (car == null && !Picking && TryPylon(position)) { finger.Spent = true; fingers.Add(finger); return; }
            if (car == null) { car = NearestCar(ray, out point); }
            if (car != null && Held(car)) { car = null; }
            if (car == null) { finger.Spent = finger.Open = true; fingers.Add(finger); return; }
            if (Picking)
            {
                finger.Spent = true;
                fingers.Add(finger);
                Picked?.Invoke(car.Index);
                return;
            }

            var positive = car.PositiveDirection;
            // Ghi nửa xe lúc nhấn: xe có thể đang chuyển động trước lúc nhả tay.
            int tapSign = Vector3.Dot(point - car.transform.position, positive) >= 0 ? 1 : -1;
            var axis = (Vector2)(boardCamera.WorldToScreenPoint(car.transform.position + positive) - boardCamera.WorldToScreenPoint(car.transform.position));
            finger.Car = car;
            finger.Axis = axis.normalized;
            finger.Gesture.Begin(position, axis, tapSign, Threshold, config.SwipeAxisMinDot);
            fingers.Add(finger);
            car.Press();
            CarSelected?.Invoke();
        }

        public void Move(int id, Vector2 position)
        {
            var finger = Find(id);
            if (finger != null) { finger.Now = position; }
        }

        public void Lift(int id, Vector2 position)
        {
            var finger = Find(id);
            if (finger != null) { finger.Now = position; finger.Lifted = true; }
        }

        public void Drop(int id)
        {
            for (int i = fingers.Count - 1; i >= 0; i--)
            {
                if (fingers[i].Id != id) { continue; }
                Free(fingers[i]);
                fingers.RemoveAt(i);
            }
        }

        // Gọi một lần sau khi đã nạp hết ngón của khung hình.
        public void Resolve(float seconds = 0)
        {
            if (!Accepting) { CancelAll(); EndPinch(); return; }
            DetectPinch();
            if (pinching) { FollowPinch(); }
            turn.Clear();
            turn.AddRange(fingers);
            foreach (var finger in turn)
            {
                // Lệnh trước đó trong cùng khung có thể đã khóa bãi hoặc hủy hết cử chỉ.
                if (!Accepting || !fingers.Contains(finger)) { continue; }
                finger.Age += seconds;
                if (!pinching) { Drag(finger); }
                if (!finger.Spent) { Judge(finger); }
                if (finger.Lifted) { Free(finger); fingers.Remove(finger); }
            }

            if (pinching && fingers.Count == 0) { EndPinch(); }
        }

        private float Threshold => Mathf.Max(1, Mathf.Min(Screen.width, Screen.height) * config.SwipeShortSideRatio);

        // 042: vuốt chỗ trống, vuốt hụt cạnh xe hoặc vuốt ngang thân là kéo khung nhìn; vuốt dọc thân xe vẫn là lệnh chạy.
        private void Drag(Finger finger)
        {
            if (!finger.Panning)
            {
                bool loose = finger.Open || !finger.Spent && finger.Car != null && (!finger.Direct || finger.Gesture.Crosses(finger.Now));
                if (!loose || (finger.Now - finger.Start).magnitude < Threshold || !PanOpen || AnyPanning()) { return; }
                Free(finger);
                finger.Spent = finger.Panning = true;
                finger.Last = finger.Start;
            }

            if (finger.Now == finger.Last) { return; }
            Panned?.Invoke(finger.Now - finger.Last);
            finger.Last = finger.Now;
        }

        private bool AnyPanning()
        {
            foreach (var finger in fingers) { if (finger.Panning) { return true; } }
            return false;
        }

        private void Judge(Finger finger)
        {
            var car = finger.Car;
            if (car == null || !car.gameObject.activeInHierarchy || OverUI(finger.Now)) { finger.Spent = true; Free(finger); return; }
            bool fire = finger.Lifted ? finger.Gesture.TryRelease(finger.Now, out int sign) : finger.Gesture.TryDrag(finger.Now, out sign);
            // 040: giữ yên đủ lâu thì coi là chạm và chạy luôn, không đợi nhả tay. Ngón đã nhích (đang bắt đầu vuốt) thì thôi.
            // Đang dời được mà nhấn hụt cạnh xe: giữ yên có thể là sắp kéo khung, nên đợi nhả tay.
            if (!fire && !finger.Lifted && (finger.Direct || !PanOpen) && config.TapHoldSeconds > 0 && finger.Age >= config.TapHoldSeconds
                && (finger.Now - finger.Start).magnitude < Threshold * .25f)
            {
                fire = finger.Gesture.TryRelease(finger.Now, out sign);
            }
            if (!fire)
            {
                if (finger.Lifted) { return; }
                var delta = finger.Now - finger.Start;
                car.Pull(Mathf.Clamp(Vector2.Dot(delta, finger.Axis) / Threshold, -1, 1), delta / Threshold);
                return;
            }

            int index = car.Index;
            LastCommandWasSwipe = finger.Gesture.Dragged;
            // Đánh dấu xong trước callback: giữ hay nhả tay sau đó không phát thêm lệnh cho cùng cử chỉ.
            finger.Spent = true;
            Free(finger);
            Command?.Invoke(new SolverMove(SolverMoveKind.MoveCar, index, sign));
        }

        private bool TryPylon(Vector2 position)
        {
            // Trụ là nút riêng; không đoán luật từ collider của khối trang trí.
            for (int i = 0; i < board.Level.Pylons.Count; i++)
            {
                if (board.Level.Pylons[i].Fixed) continue;
                var point = (Vector2)boardCamera.WorldToScreenPoint(board.PylonPosition(i));
                if (Vector2.Distance(point, position) > TouchDiameterPixels(config.TableTouchMillimeters) * .5f) { continue; }
                LastCommandWasSwipe = false;
                Command?.Invoke(new SolverMove(SolverMoveKind.RotatePylon, i));
                return true;
            }

            return false;
        }

        // Xe có thân nằm gần điểm chạm nhất, trong khoảng NearCarCells ngoài collider.
        private CarView NearestCar(Ray ray, out Vector3 point)
        {
            point = default;
            CarView best = null;
            float bestDistance = config.NearCarCells;
            if (bestDistance <= 0) { return null; }
            for (int i = 0; i < board.CarCount; i++)
            {
                var car = board.Car(i);
                if (car == null || !car.gameObject.activeInHierarchy) { continue; }
                var box = car.GetComponent<BoxCollider>();
                if (box == null) { continue; }
                var plane = new Plane(Vector3.up, car.transform.TransformPoint(box.center));
                if (!plane.Raycast(ray, out float enter)) { continue; }
                var at = ray.GetPoint(enter);
                float distance = OutsideDistance(car.transform.InverseTransformPoint(at) - box.center, box.size * .5f);
                if (distance > bestDistance) { continue; }
                bestDistance = distance;
                best = car;
                point = at;
            }

            return best;
        }

        // Khoảng cách trên mặt phẳng ngang từ một điểm (hệ của hộp) tới hình chữ nhật đáy hộp; ở trong thì 0.
        public static float OutsideDistance(Vector3 local, Vector3 half)
        {
            float x = Mathf.Max(0, Mathf.Abs(local.x) - half.x), z = Mathf.Max(0, Mathf.Abs(local.z) - half.z);
            return Mathf.Sqrt(x * x + z * z);
        }

        // Phóng to khi cả hai ngón cùng di chuyển và khoảng cách giữa chúng đổi quá ngưỡng.
        public static bool IsPinch(Vector2 startA, Vector2 nowA, Vector2 startB, Vector2 nowB, float slop)
        {
            float moved = slop * .3f;
            if ((nowA - startA).magnitude < moved || (nowB - startB).magnitude < moved) { return false; }
            return Mathf.Abs(Vector2.Distance(nowA, nowB) - Vector2.Distance(startA, startB)) >= slop;
        }

        private void DetectPinch()
        {
            if (pinching) { return; }
            float slop = Mathf.Min(Screen.width, Screen.height) * config.PinchStartRatio;
            for (int a = 0; a < fingers.Count; a++)
            {
                for (int b = a + 1; b < fingers.Count; b++)
                {
                    Finger first = fingers[a], second = fingers[b];
                    if (first.Lifted || second.Lifted || !IsPinch(first.Start, first.Now, second.Start, second.Now, slop)) { continue; }
                    pinching = true;
                    pinchApart = Vector2.Distance(first.Start, second.Start);
                    pinchMiddle = (first.Start + second.Start) * .5f;
                    foreach (var finger in fingers) { finger.Spent = true; finger.Open = finger.Panning = false; Free(finger); }
                    return;
                }
            }
        }

        // Còn từ hai ngón thì phóng và dời; còn một ngón thì chờ nhấc hết tay mới nhận chạm lại.
        private void FollowPinch()
        {
            Finger first = null, second = null;
            foreach (var finger in fingers)
            {
                finger.Spent = true;
                finger.Open = false;
                if (finger.Lifted) { continue; }
                if (first == null) { first = finger; }
                else if (second == null) { second = finger; }
            }

            if (second == null) { pinchApart = 0; return; }
            float apart = Vector2.Distance(first.Now, second.Now);
            var middle = (first.Now + second.Now) * .5f;
            if (pinchApart > 1 && apart > 1) { Pinched?.Invoke(apart / pinchApart, middle, middle - pinchMiddle); }
            pinchApart = apart;
            pinchMiddle = middle;
        }

        private void EndPinch()
        {
            if (!pinching) { return; }
            pinching = false;
            pinchApart = 0;
            PinchEnded?.Invoke();
        }

        public static float TouchDiameterPixels(float millimeters)
        {
            float dpi = Screen.dpi * RenderBudget.Scale;
            // DPI 0 hoặc vô lý: dự phòng theo cạnh ngắn, cần xác nhận kích thước thật trên điện thoại.
            return dpi >= 72 && dpi <= 640 ? millimeters * dpi / 25.4f : Mathf.Min(Screen.width, Screen.height) * millimeters / 65f;
        }

        private Finger Find(int id)
        {
            foreach (var finger in fingers) { if (finger.Id == id) { return finger; } }
            return null;
        }

        private bool Held(CarView car)
        {
            foreach (var finger in fingers) { if (!finger.Spent && finger.Car == car) { return true; } }
            return false;
        }

        private void Free(Finger finger)
        {
            if (finger.Car != null) { finger.Car.LetGo(); finger.Car = null; }
            finger.Gesture.Cancel();
        }

        private void CancelAll()
        {
            foreach (var finger in fingers) { Free(finger); }
            fingers.Clear();
        }

        private void OnDisable() { CancelAll(); }
    }

    // Bộ nhận dạng nhỏ cùng file: không đọc Input/scene, để test được thời điểm ra lệnh và chống lặp.
    public struct CarGesture
    {
        private Vector2 down, axis;
        private float thresholdSquared, minDot;
        private int tapSign;
        private bool active, dragged;
        // Đã kéo vượt ngưỡng trong cử chỉ hiện tại (đọc trước khi Cancel).
        public bool Dragged => dragged;
        public void Begin(Vector2 position, Vector2 screenAxis, int tapDirection, float thresholdPixels, float axisMinDot = .5f)
        {
            if (thresholdPixels <= 0 || float.IsNaN(thresholdPixels) || float.IsInfinity(thresholdPixels)) throw new ArgumentOutOfRangeException(nameof(thresholdPixels));
            if (tapDirection != -1 && tapDirection != 1) throw new ArgumentOutOfRangeException(nameof(tapDirection));
            down = position; axis = screenAxis.normalized; thresholdSquared = thresholdPixels * thresholdPixels; minDot = axisMinDot;
            tapSign = tapDirection; active = axis.sqrMagnitude > 0; dragged = false;
        }
        public bool TryDrag(Vector2 position, out int sign)
        {
            sign = 0; if (!active) return false;
            Vector2 delta = position - down;
            if (delta.sqrMagnitude < thresholdSquared) return false;
            dragged = true;
            float along = Vector2.Dot(delta.normalized, axis);
            if (Mathf.Abs(along) < minDot) return false; // Vuốt ngang thân quá nhiều thì chưa ra lệnh.
            sign = along >= 0 ? 1 : -1; active = false; return true;
        }
        // Đã kéo quá ngưỡng theo hướng ngang thân: không phải lệnh chạy xe.
        public bool Crosses(Vector2 position)
        {
            Vector2 delta = position - down;
            return active && delta.sqrMagnitude >= thresholdSquared && Mathf.Abs(Vector2.Dot(delta.normalized, axis)) < minDot;
        }
        public bool TryRelease(Vector2 position, out int sign)
        {
            if (TryDrag(position, out sign)) return true; // Bắt cả flick nhanh chỉ có mẫu cuối ở frame nhả.
            if (!active) return false;
            bool tap = !dragged; sign = tap ? tapSign : 0; Cancel(); return tap;
        }
        public void Cancel() { active = false; dragged = false; }
    }
}
