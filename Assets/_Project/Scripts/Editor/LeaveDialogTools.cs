using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Presentation;
using static SqueakyLane.EditorTools.EditorAssets;
using Object = UnityEngine.Object;

namespace SqueakyLane.EditorTools
{
    // 028: nút "Trang chủ" trên mọi hộp thoại trong màn (Tạm dừng, Thắng, Kẹt xe, Thất bại) và hộp "Rời màn?" báo mất 1 tim.
    // Nút và hộp mới được nhân từ object đã có trong scene nên cùng kiểu. Chạy lại được: cái đã có thì giữ nguyên.
    // Chạy sau '024 UI/Build Stuck Dialogs' và '027 UI/Apply Buttons'.
    public static class LeaveDialogTools
    {
        private const string ScenePath = "Assets/_Project/Scenes/Play.unity";
        private const string ReportPath = "docs/handoff/021-scene-changes.md";
        private const string HomeWords = "Trang chủ";
        private const float Gap = 24;

        private static StringBuilder report;

        [MenuItem("Tools/Squeaky Lane/028 UI/Build Home Buttons")]
        public static void Build()
        {
            RequireEditMode();
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (scene.path != ScenePath) { throw new InvalidOperationException("Mở Play.unity trước."); }
            if (scene.isDirty) { throw new InvalidOperationException("Play.unity còn thay đổi chưa lưu: lưu hoặc bỏ rồi chạy lại."); }
            var nav = Object.FindObjectOfType<NavigationView>(true);
            if (nav == null) { throw new InvalidOperationException("Thiếu NavigationView."); }
            var data = new SerializedObject(nav);
            report = new StringBuilder();
            var blue = RequireAsset<Sprite>(ButtonArtTools.Art + "btn_blue.png");
            var red = RequireAsset<Sprite>(ButtonArtTools.Art + "btn_red.png");

            var homes = new List<Button>();
            homes.Add(InColumn(Child(Group(data, "paused"), "013 Card"), "SelectButton", blue, 130, Gap));
            homes.Add(InColumn(Child(Group(data, "won"), "013 Card"), "SelectButton", blue, 120, 21.6f));
            var stuck = Child(Group(data, "stuckDialog"), "024 Card");
            homes.Add(BelowButtons(stuck, "024 Restart", blue));
            var failed = Child(Group(data, "failedDialog"), "024 Card");
            homes.Add(BelowButtons(failed, "024 Retry", blue));

            // Hộp Kẹt xe giờ có hai đường rời màn nên câu cảnh báo nói chung cho cả hai.
            var warning = Child(stuck, "Inset/Cảnh báo").GetComponent<TMP_Text>();
            if (warning.text == "Chơi lại sẽ mất 1 tim") { Words(warning, "Bỏ dở sẽ mất 1 tim"); }

            BuildConfirm(data, red);

            var list = data.FindProperty("dialogHomeButtons");
            list.arraySize = homes.Count;
            for (int i = 0; i < homes.Count; i++) { list.GetArrayElementAtIndex(i).objectReferenceValue = homes[i]; }
            data.ApplyModifiedPropertiesWithoutUndo();

            if (report.Length == 0)
            {
                Debug.Log("028: nút Trang chủ và hộp Rời màn đã có, không đổi gì.");
                return;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.AppendAllText(ReportPath, "\n## 028 · Build Home Buttons · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n\n" + report);
            Debug.Log("028: đã thêm nút Trang chủ và hộp Rời màn; ghi thay đổi ở " + ReportPath);
        }

        // Hộp xếp nút bằng Layout (Tạm dừng, Thắng): thêm một hàng cuối cột, thẻ cao thêm đúng một hàng.
        private static Button InColumn(RectTransform card, string sourceName, Sprite sprite, float height, float spacing)
        {
            var column = Child(card, "013 Body/013 Buttons");
            var found = column.Find("HomeButton") as RectTransform;
            if (found != null) { return found.GetComponent<Button>(); }
            found = Copy(Child(column, sourceName), column, "HomeButton");
            found.gameObject.SetActive(true);
            var element = found.GetComponent<LayoutElement>();
            element.minHeight = element.preferredHeight = height;
            Dress(found, sprite, HomeWords);
            card.sizeDelta += new Vector2(0, height + spacing);
            LayoutRebuilder.ForceRebuildLayoutImmediate(card);
            Note(found, "nút mới; " + card.parent.name + "/013 Card cao thêm " + (height + spacing));
            return found.GetComponent<Button>();
        }

        // Hộp đặt nút theo khoảng cách từ mép trên (Kẹt xe, Thất bại): đặt dưới nút cuối, thẻ cao thêm.
        private static Button BelowButtons(RectTransform card, string lastName, Sprite sprite)
        {
            var found = card.Find("028 Home") as RectTransform;
            if (found != null) { return found.GetComponent<Button>(); }
            var last = Child(card, lastName);
            found = Copy(last, card, "028 Home");
            found.SetSiblingIndex(last.GetSiblingIndex() + 1);
            found.sizeDelta = new Vector2(last.sizeDelta.x, 130);
            found.anchoredPosition = last.anchoredPosition - new Vector2(0, last.sizeDelta.y + Gap);
            Dress(found, sprite, HomeWords);
            card.sizeDelta += new Vector2(0, 130 + Gap);
            Note(found, "nút mới; " + card.parent.name + "/024 Card cao thêm " + (130 + Gap));
            return found.GetComponent<Button>();
        }

        // Hộp "Rời màn?" nhân từ hộp Thất bại: bỏ con dấu kỷ lục, đổi chữ, nút xanh = ở lại, nút đỏ = rời.
        private static void BuildConfirm(SerializedObject data, Sprite red)
        {
            var failed = Group(data, "failedDialog");
            var root = failed.parent.Find("028 Confirm") as RectTransform;
            if (root == null)
            {
                root = Copy(failed, (RectTransform)failed.parent, "028 Confirm");
                root.SetSiblingIndex(failed.GetSiblingIndex() + 1);
                var card = Child(root, "024 Card");
                card.name = "028 Card";
                var stamp = card.Find("025 Record Stamp");
                if (stamp != null) { Object.DestroyImmediate(stamp.gameObject); }
                var summary = card.GetComponent<ComboSummary>();
                if (summary != null) { Object.DestroyImmediate(summary); }

                Words(Child(card, "Header/Title").GetComponent<TMP_Text>(), "Rời màn?");
                var words = Child(card, "Inset/Thất bại").GetComponent<TMP_Text>();
                words.name = "Cảnh báo";
                words.enableAutoSizing = false;
                words.fontSize = 66;
                Words(words, "Bạn sẽ mất 1 tim");

                var stay = Child(card, "024 Retry");
                stay.name = "028 Stay";
                Words(stay.GetComponentInChildren<TMP_Text>(true), "Chơi tiếp");
                var leave = Child(card, "028 Home");
                leave.name = "028 Leave";
                Dress(leave, red, "Chơi lại");
                Child(card, "024 Close").name = "028 Close";

                var group = root.GetComponent<CanvasGroup>();
                group.alpha = 0;
                group.interactable = group.blocksRaycasts = false;
                Note(root, "hộp mới (nhân từ 024 Failed)");
            }

            var box = Child(root, "028 Card");
            var accept = Child(box, "028 Leave");
            data.FindProperty("confirmDialog").objectReferenceValue = root.GetComponent<CanvasGroup>();
            data.FindProperty("confirmAcceptButton").objectReferenceValue = accept.GetComponent<Button>();
            data.FindProperty("confirmAcceptLabel").objectReferenceValue = accept.GetComponentInChildren<TMP_Text>(true);
            var stays = data.FindProperty("confirmStayButtons");
            stays.arraySize = 2;
            stays.GetArrayElementAtIndex(0).objectReferenceValue = Child(box, "028 Stay").GetComponent<Button>();
            stays.GetArrayElementAtIndex(1).objectReferenceValue = Child(box, "028 Close").GetComponent<Button>();
        }

        private static RectTransform Copy(RectTransform source, RectTransform parent, string name)
        {
            var copy = (RectTransform)Object.Instantiate(source.gameObject, parent, false).transform;
            copy.name = name;
            return copy;
        }

        // Đổi hình thân nút (lớp 013 Body) và chữ.
        private static void Dress(RectTransform button, Sprite sprite, string value)
        {
            var body = button.Find("013 ButtonVisual/013 Body") ?? button.Find("013 Body");
            if (body == null) { throw new InvalidOperationException(button.name + " thiếu 013 Body"); }
            var image = body.GetComponent<Image>();
            image.sprite = sprite;
            EditorUtility.SetDirty(image);
            Words(button.GetComponentInChildren<TMP_Text>(true), value);
        }

        private static void Words(TMP_Text label, string value)
        {
            label.text = value;
            EditorUtility.SetDirty(label);
        }

        private static void Note(RectTransform rect, string change)
        {
            report.AppendLine(rect.parent.name + "/" + rect.name + " · " + change);
        }

        private static RectTransform Group(SerializedObject data, string field)
        {
            var group = data.FindProperty(field).objectReferenceValue as CanvasGroup;
            if (group == null) { throw new InvalidOperationException("NavigationView thiếu " + field); }
            return (RectTransform)group.transform;
        }

        private static RectTransform Child(Transform parent, string path)
        {
            var found = parent.Find(path) as RectTransform;
            if (found == null) { throw new InvalidOperationException("Thiếu " + parent.name + "/" + path); }
            return found;
        }
    }
}
