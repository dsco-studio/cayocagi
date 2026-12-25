using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CayOcagi
{
    // Ilk bolum ogreticisi: parmak isareti bardaktan bardaga yol gosterir.
    // Ilk iki dokme yonlendirilir, sonra oyuncu serbest birakilir.
    public class COTutorial : MonoBehaviour
    {
        COBoard board;
        Camera cam;
        RectTransform root, pointer, bubble;
        Image ring;
        Coroutine moveCo;
        Text bubbleText;
        string bubbleKey;                                   // v2.0: dil degisince balon yazisi yenilensin

        public void ShowBubbleKey(string key) { bubbleKey = key; ShowBubble(COLoc.T(key)); }

        public void RefreshLanguage()
        {
            if (bubbleKey != null && bubbleText != null) bubbleText.text = COLoc.T(bubbleKey);
        }
        CanvasGroup pointerGroup, bubbleGroup;
        int guidedPours;
        int from = -1, to = -1;
        bool awaitingTarget;

        public static COTutorial Run(RectTransform parent, COBoard board, Camera cam)
        {
            var rt = COUI.Rect(parent, "Ogretici");
            COUI.Stretch(rt);
            var t = rt.gameObject.AddComponent<COTutorial>();
            t.root = rt;
            t.board = board;
            t.cam = cam;
            t.Build();
            return t;
        }

        void Build()
        {
            // konusma balonu: solda Usta madalyonu, sagda ceviz cerceveli parsomen balon + Ustaya bakan kuyruk
            bubble = COUI.Rect(root, "Balon");
            COUI.Place(bubble, new Vector2(0.5f, 1), new Vector2(0, -336), new Vector2(960, 226)); bubble.position = new Vector3(bubble.position.x, (1f - 0.768f) * Screen.height, bubble.position.z);      // 3.0: musterileri ortmesin, alt gozun onunde dursun
            var bsh = COUI.Img(bubble, "Golge", COArt.Shadow, new Color(0.08f, 0.03f, 0.01f, 0.45f));
            COUI.Place(bsh.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, -10), new Vector2(760, 258));
            var bg = COUI.Img(bubble, "Zemin", COArt.Panel, Color.white);
            bg.pixelsPerUnitMultiplier = 1.8f;
            COUI.Place(bg.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, 0), new Vector2(700, 218));
            // kuyruk: zemin renginde dondurulmus kare, cercevenin solundan Ustaya dogru
            var tail = COUI.Img(bubble, "Kuyruk", COArt.Px, new Color(0.45f, 0.24f, 0.13f, 1f));
            COUI.Place(tail.rectTransform, new Vector2(1, 0.5f), new Vector2(-700, -8), new Vector2(44, 44));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            tail.transform.SetSiblingIndex(bg.transform.GetSiblingIndex());
            var tailIn = COUI.Img(bubble, "KuyrukIc", COArt.Px, new Color(0.95f, 0.84f, 0.68f, 1f));
            COUI.Place(tailIn.rectTransform, new Vector2(1, 0.5f), new Vector2(-694, -8), new Vector2(30, 30));
            tailIn.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            bubbleText = COUI.Txt(bg.transform, "", 38, COColors.Ink, true);
            COUI.Stretch(bubbleText.rectTransform, 40, 24, 36, 24);
            COUI.Fit(bubbleText, 26);                                            // uc satirlik dillerde balondan tasiyordu
            bubbleText.lineSpacing = 0.95f;
            // v1.2: Caycı Usta anlatir
            usta = COUsta.Portrait(bubble, COUsta.Mood.Talk, 200);
            COUI.Place(usta, new Vector2(0, 0.5f), new Vector2(112, 0), new Vector2(200, 200));
            bubbleGroup = COUI.Group(bubble.gameObject);
            bubbleGroup.blocksRaycasts = false;
            bubbleGroup.alpha = 0;

            // isaretci: halka + asagi ok
            pointer = COUI.Rect(root, "Isaretci");
            pointer.sizeDelta = new Vector2(200, 200);
            ring = COUI.Img(pointer, "Halka", COArt.Circle, COColors.A(COColors.Gold, 0.35f));
            ring.rectTransform.sizeDelta = new Vector2(240, 240);
            ring.gameObject.AddComponent<COPulse>();
            var arrowRoot = COUI.Rect(pointer, "Ok");
            arrowRoot.anchoredPosition = new Vector2(0, 95);
            arrowRoot.gameObject.AddComponent<COBob>().Amp = 18f;
            var arrowSh = COUI.Icon(arrowRoot, "play", new Vector2(130, 130), new Color(0.2f, 0.08f, 0.03f, 0.55f));
            arrowSh.rectTransform.anchoredPosition = new Vector2(4, -6);
            arrowSh.rectTransform.localRotation = Quaternion.Euler(0, 0, -90);
            var arrow = COUI.Icon(arrowRoot, "play", new Vector2(130, 130), COColors.Gold);
            arrow.rectTransform.localRotation = Quaternion.Euler(0, 0, -90);
            pointerGroup = COUI.Group(pointer.gameObject);
            pointerGroup.blocksRaycasts = false;
            pointerGroup.alpha = 0;

            board.Poured += OnPoured;
            board.TapFilter = Allow;
            // ogretici sirasinda bolum oncesi guclendiriciler gizlensin (balonla cakismasin)
            var hud = FindAnyObjectByType<COHud>();
            if (hud != null) hud.Refresh();
            StartCoroutine(Begin());
        }

        void OnDestroy()
        {
            if (board != null)
            {
                board.Poured -= OnPoured;
                if (board.TapFilter == (System.Func<int, bool>)Allow) board.TapFilter = null;
            }
        }

        IEnumerator Begin()
        {
            yield return COTime.Wait(0.9f);
            ShowBubbleKey("tut.1");
            NextStep();
        }

        void NextStep()
        {
            if (!board.FindHint(out from, out to)) { Finish(); return; }
            awaitingTarget = false;
            MovePointer(from);
        }

        // ogretici sirasinda yalnizca gosterilen bardaga dokunulabilir
        bool Allow(int i)
        {
            if (!awaitingTarget)
            {
                if (i != from) return false;
                awaitingTarget = true;
                MovePointer(to);
                return true;
            }
            if (i == to) return true;
            return false;
        }

        void OnPoured(int f, int t)
        {
            guidedPours++;
            pointerGroup.alpha = 0;
            if (guidedPours == 1)
            {
                StartCoroutine(After(1.0f, () =>
                {
                    ShowBubbleKey("tut.2");
                    NextStep();
                }));
            }
            else
            {
                board.TapFilter = null;
                StartCoroutine(After(2.5f, Finish));
            }
        }

        IEnumerator After(float s, System.Action a)
        {
            yield return COTime.Wait(s);
            a();
        }

        // isaretci bardagin agzinin ustunde durur; nabiz halkasi bardagin ortasinda
        void MovePointer(int glass)
        {
            Vector2 rim = ToLocal(board.GlassTopWorld(glass));
            Vector2 center = ToLocal(board.GlassCenterWorld(glass));
            ring.rectTransform.anchoredPosition = center - rim;
            if (moveCo != null) StopCoroutine(moveCo);
            moveCo = StartCoroutine(PointerTo(rim));
        }

        Vector2 ToLocal(Vector3 world)
        {
            Vector3 screen = cam.WorldToScreenPoint(world);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, screen, null, out var local);
            return local;
        }

        IEnumerator PointerTo(Vector2 target)
        {
            Vector2 start = pointer.anchoredPosition;
            bool wasHidden = pointerGroup.alpha < 0.1f;
            if (wasHidden) start = target;
            pointer.anchorMin = pointer.anchorMax = new Vector2(0.5f, 0.5f);
            yield return COAnim.Run(0.35f, t =>
            {
                pointer.anchoredPosition = Vector2.Lerp(start, target, COAnim.InOutCubic(t));
                if (wasHidden) pointerGroup.alpha = t;
            });
            pointerGroup.alpha = 1;
        }

        RectTransform usta;

        void ShowBubble(string s)
        {
            bubbleText.text = s;
            COUsta.Set(usta, COUsta.Mood.Talk);
            StartCoroutine(COAnim.Fade(bubbleGroup, 1f, 0.3f));
            StartCoroutine(COAnim.Pop(bubble, 0.4f, 0.8f));
        }

        void Finish()
        {
            board.TapFilter = null;
            COSave.tutorialDone |= 1;
            COSave.Save();
            StartCoroutine(FinishRoutine());
        }

        IEnumerator FinishRoutine()
        {
            pointerGroup.alpha = 0;
            COUsta.Set(usta, COUsta.Mood.Proud);
            yield return COTime.Wait(0.5f);
            yield return COAnim.Fade(bubbleGroup, 0f, 0.3f);
            Destroy(gameObject);
        }
    }

    // halka nabzi
    public class COPulse : MonoBehaviour
    {
        void Update()
        {
            float t = Mathf.Repeat(COTime.T * 1.2f, 1f);
            transform.localScale = Vector3.one * Mathf.Lerp(0.55f, 1.15f, t);
            var img = GetComponent<Image>();
            if (img) { var c = img.color; c.a = 0.55f * (1f - t); img.color = c; }
        }
    }
}
