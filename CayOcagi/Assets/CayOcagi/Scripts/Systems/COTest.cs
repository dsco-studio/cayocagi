using System;
using System.Collections;
using UnityEngine;

namespace CayOcagi
{
    // WebGL sinama kancasi: yalniz adreste ?test=1 varken kurulur. Disaridaki betik SendMessage("Sinama", "Komut", "bolum 24") ile
    // istedigi ekrani acar, cozucuyle hamle yaptirir (tools/ci/kare.js). Oyuncu surumunde hic calismaz.
    public class COTest : MonoBehaviour
    {
        public static void Kur() { if (!(Application.absoluteURL ?? "").Contains("test=1")) return; new GameObject("Sinama").AddComponent<COTest>(); }

        public void Komut(string k)
        {
            var p = k.Split(' '); int n = p.Length > 1 && int.TryParse(p[1], out int q) ? q : 0; var a = COApp.I; string s = p.Length > 1 ? p[1] : "";
            try
            {
                switch (p[0])
                {
                    case "temiz": COSave.tutorialDone = 0x7FFFFFFF; COSave.bMoves3 = COSave.bStartGlass = 0; Kapat(); break;
                    case "kapat": Kapat(); break;
                    case "vitrinkur": CODebugTour.Vitrin(); break;
                    case "panel": Kapat(); Panel(s, p.Length > 2 ? int.Parse(p[2]) : 0); break;
                    case "seviye": COSave.level = n; a.RefreshHome(); break;
                    case "seker": COSave.coins = n; a.RefreshHome(); a.Hud.Refresh(); break;
                    case "ev": Kapat(); a.ShowHome(); break;
                    case "bolum": Kapat(); a.PlayLevel(n); break;
                    case "sira": Kapat(); a.PlaySira(n); break;
                    case "sirakart": COSiraKart.Show(Mathf.Max(1, n), () => a.PlaySira(Mathf.Max(1, n)), null); break;
                    case "sirapanel": COSiraPanel.Show(); break;
                    case "sirakazan": COSiraWin.Show(Mathf.Max(1, n), 100, 3, true, a.PlaySira, a.SiraListe, a.ShowHome); break;
                    case "siray": COSave.siraY = s; a.RefreshHome(); break;
                    case "siragor": COSave.siraGor = n == 1; break;
                    case "yolsayi": foreach (var t in FindObjectsByType<UnityEngine.UI.Text>(FindObjectsSortMode.None)) if (t.transform.parent.name == "Yolculuk" && t.text.Contains("/")) t.text = s; break;
                    case "oyna": StartCoroutine(a.Board.VideoPlay(n, .25f)); break;
                    case "dok": a.Board.DebugDok(n, int.Parse(p[2])); break;
                    case "geri": a.Board.Undo(); break;
                    case "bardakekle": a.Board.AddEmptyGlass(); break;
                    case "bastan": a.RestartLevel(); break;
                    case "sec": var it = COCollection.Find(s); COCollection.Own(it); COCollection.Select(it); break;
                    case "dil": COSave.lang = s; a.OnLanguageChanged(); break;
                    case "renkkoru": COSave.colorblind = n == 1; a.Board.RefreshAll(); break;
                    case "sakin": COSave.reduceMotion = n == 1; break;
                    case "buyuk": COSave.big = n == 1; COBuyuk.Yenile(); a.OnLanguageChanged(); break;
                    case "kenar": COKenar.DenemeUst = n / 1000f; COKenar.DenemeAlt = p.Length > 2 ? int.Parse(p[2]) / 1000f : 0; break;
                    case "guclendirici": COSave.bMoves3 = COSave.bStartGlass = n; a.Hud.Refresh(); break;
                    case "durum": Debug.Log("DURUM|" + a.Board.DebugDurum()); break;
                    default: Debug.Log("KOMUT?|" + k); break;
                }
            }
            catch (Exception e) { Debug.Log("KOMUT_HATA|" + k + "|" + e); }
        }
        // magaza kareleri: pencereyi ornek icerikle acar
        static void Panel(string ad, int n)
        {
            var a = COApp.I; switch (ad)
            {
                case "siparis": COOrder.DebugFill(0, 99); COOrder.DebugFill(1, 7); COOrder.DebugFill(2, 3); COOrderPanel.Show(); break;
                case "yolculuk": COJourneyMap.Show(); break;
                case "koleksiyon": a.OpenCollection(); break;
                case "hediye": COSave.giftDay = 12; COGift.Show(); break;
                case "kazan": COWin.Show(Mathf.Max(1, n), true, 40, 14, 7, 3, null); break;
                case "defter": COBookPanel.Show(); break;
                default: Debug.Log("KOMUT?|panel " + ad); break;
            }
        }
        static void Kapat() { foreach (Transform c in COApp.I.ModalRoot) Destroy(c.gameObject); COApp.I.Board.InputLocked = COApp.I.HomeOpen; }
    }
}
