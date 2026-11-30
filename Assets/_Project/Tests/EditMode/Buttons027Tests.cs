using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SqueakyLane.Presentation;
using Object = UnityEngine.Object;

namespace SqueakyLane.Tests.EditMode
{
    // 027: mọi nút chữ cùng một bộ hình, mọi hộp đóng bằng cùng một X, công tắc kiểu mới ở Tạm dừng và Cài đặt.
    public sealed class Buttons027Tests
    {
        private const string Art = "Assets/_Project/Art/UI/Buttons/";

        [Test]
        public void EveryTextButtonUsesTheSharedShape()
        {
            InScene(nav =>
            {
                var expected = new[]
                {
                    "paused:013 Card/013 Body/013 Buttons/ResumeButton:btn_green",
                    "paused:013 Card/013 Body/013 Buttons/RestartButton:btn_orange",
                    "paused:013 Card/013 Body/013 Buttons/SelectButton:btn_blue",
                    "won:013 Card/013 Body/013 Buttons/NextButton:btn_green",
                    "lost:013 Card/013 Body/013 Buttons/RestartButton:btn_orange",
                    "lost:013 Card/013 Body/013 Buttons/SelectButton:btn_blue",
                    "stuckDialog:024 Card/024 Undo:btn_green",
                    "stuckDialog:024 Card/024 Restart:btn_red",
                    "failedDialog:024 Card/024 Retry:btn_green",
                };
                foreach (var line in expected)
                {
                    var part = line.Split(':');
                    var button = Find(nav, part[0], part[1]);
                    var body = button.Find("013 ButtonVisual/013 Body") ?? button.Find("013 Body") ?? button;
                    var image = body.GetComponent<Image>();
                    Assert.That(AssetDatabase.GetAssetPath(image.sprite), Is.EqualTo(Art + part[2] + ".png"), line);
                    Assert.That(image.type, Is.EqualTo(Image.Type.Sliced), line);
                    Assert.That(image.pixelsPerUnitMultiplier, Is.EqualTo(2), line);
                    Assert.That(image.color, Is.EqualTo(Color.white), line);
                    Assert.That(image.sprite.border, Is.EqualTo(new Vector4(112, 128, 112, 104)), line);
                }
            });
        }

        [Test]
        public void EveryDialogClosesWithTheSameRedX_InTheSamePlace()
        {
            InScene(nav =>
            {
                var closes = new[]
                {
                    Find(nav, "paused", "013 Card/013 Close"), Find(nav, "won", "013 Card/023 Close"),
                    Find(nav, "failedDialog", "024 Card/024 Close"),
                };
                foreach (var close in closes)
                {
                    var body = close.Find("013 ButtonVisual/013 Body") ?? close.Find("013 Body") ?? close;
                    Assert.That(body.GetComponent<Image>().sprite.name, Is.EqualTo("btn_close"), close.parent.name);
                    Assert.That(close.anchorMin, Is.EqualTo(Vector2.one), close.parent.name);
                    Assert.That(close.anchoredPosition, Is.EqualTo(new Vector2(-8, -6)), close.parent.name);
                    Assert.That(close.sizeDelta, Is.EqualTo(new Vector2(130, 130)), close.parent.name);
                }
            });
        }

        [Test]
        public void TogglesCoverTheOffArtWhenOn_AndPauseCardMatchesTheOtherDialogs()
        {
            InScene(nav =>
            {
                var toggles = new[]
                {
                    "paused:013 Card/013 Body/013 Toggles/SoundToggle:sound", "paused:013 Card/013 Body/013 Toggles/HapticsToggle:vibrate",
                    "paused:013 Card/013 Body/013 Toggles/MusicToggle:music",
                    "menuSettings:016 Panel/016 SoundToggle:sound", "menuSettings:016 Panel/016 HapticsToggle:vibrate",
                    "menuSettings:016 Panel/032 MusicToggle:music",
                };
                foreach (var line in toggles)
                {
                    var part = line.Split(':');
                    var toggle = Find(nav, part[0], part[1]).GetComponent<Toggle>();
                    var check = (Image)toggle.graphic;
                    var back = toggle.transform.Find("Background").GetComponent<Image>();
                    Assert.That(check.sprite.name, Is.EqualTo("toggle_" + part[2] + "_on"), line);
                    Assert.That(back.sprite.name, Is.EqualTo("toggle_tile_off"), line);
                    Assert.That(check.rectTransform.sizeDelta, Is.EqualTo(back.rectTransform.sizeDelta), line);
                    Assert.That(check.rectTransform.anchoredPosition, Is.EqualTo(Vector2.zero), line);
                    Assert.That(back.transform.Find("013 IconOff").GetComponent<Image>().sprite.name, Is.EqualTo("ic_" + part[2] + "_off"), line);
                }

                Assert.That(Find(nav, "paused", "013 Card").sizeDelta.x, Is.EqualTo(Find(nav, "won", "013 Card").sizeDelta.x));
            });
        }

        // 034: nút màn đổi hình theo độ khó lúc chạy, nên Button không được tự đổi sang một hình cố định khi bị đè,
        // di qua hay đang được chọn (người làm báo vuốt trang thì ô Khó hóa xanh).
        [Test]
        public void LevelButtonNeverSwapsItsOwnFace()
        {
            var button = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/LevelButton.prefab").GetComponent<Button>();
            Assert.That(button.transition, Is.EqualTo(Selectable.Transition.None));
        }

        [Test]
        public void SceneNoLongerShowsTheExtractedButtonImages()
        {
            InScene(nav =>
            {
                var left = new List<string>();
                foreach (var image in nav.transform.root.gameObject.scene.GetRootGameObjects())
                {
                    foreach (var item in image.GetComponentsInChildren<Image>(true))
                    {
                        if (item.sprite != null && AssetDatabase.GetAssetPath(item.sprite).Contains("/Art/UI/AssetCar/")) { left.Add(item.transform.parent.name + "/" + item.name); }
                    }
                }

                Assert.That(left, Is.Empty);
            });
        }

        private static RectTransform Find(NavigationView nav, string field, string path)
        {
            var group = (CanvasGroup)new SerializedObject(nav).FindProperty(field).objectReferenceValue;
            var found = group.transform.Find(path) as RectTransform;
            Assert.That(found, Is.Not.Null, field + "/" + path);
            return found;
        }

        private static void InScene(Action<NavigationView> check)
        {
            const string path = "Assets/_Project/Scenes/Play.unity";
            var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
            bool opened = !scene.isLoaded;
            if (opened) { scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive); }
            try
            {
                NavigationView nav = null;
                foreach (var item in scene.GetRootGameObjects()) { nav = nav != null ? nav : item.GetComponentInChildren<NavigationView>(true); }
                Assert.That(nav, Is.Not.Null);
                check(nav);
            }
            finally
            {
                if (opened) { EditorSceneManager.CloseScene(scene, true); }
            }
        }
    }
}
