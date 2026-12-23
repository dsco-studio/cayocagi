using System.Collections.Generic;
using UnityEngine;

namespace CayOcagi
{
    // v2.0: fiyatlar x4 (yeni ekonomi). "Cay Ocagim" koleksiyonu: bardak stilleri, tabaklar, masalar. Seker harcama alani.
    // Her urun bir bolum sarti (ve istege bagli yildiz sarti) ile acilir, sekerle alinir, secilir.
    public static class COCollection
    {
        public enum Kind { Glass = 0, Saucer = 1, Table = 2, Decor = 3 }

        public class Item
        {
            public string id;       // kayit kimligi (COSave.owned)
            public Kind kind;
            public string sprite;   // Resources/Art adi (oyunda kullanilan)
            public int price;       // 0 = varsayilan, bedava
            public int level;       // bu bolum bitirilince acilir
            public int stars;       // gereken toplam yildiz (0 = yok)
            public string NameKey => "col." + id;
            public string Thumb => "thumb_" + id;
        }

        // her 10 bolumde bir urun; fiyatlar ilerledikce artar
        public static readonly Item[] All =
        {
            new Item { id = "g_classic", kind = Kind.Glass,  sprite = "glass",         price = 0 },
            new Item { id = "g_gold",    kind = Kind.Glass,  sprite = "glass_gold",    price = 600, level = 10 },
            new Item { id = "g_etched",  kind = Kind.Glass,  sprite = "glass_etched",  price = 1000, level = 30 },
            new Item { id = "g_frost",   kind = Kind.Glass,  sprite = "glass_frost",   price = 1600, level = 60, stars = 120 },

            new Item { id = "s_red",     kind = Kind.Saucer, sprite = "saucer",        price = 0 },
            new Item { id = "s_navy",    kind = Kind.Saucer, sprite = "saucer_navy",   price = 800, level = 20 },
            new Item { id = "s_iznik",   kind = Kind.Saucer, sprite = "saucer_iznik",  price = 1200, level = 40 },
            new Item { id = "s_silver",  kind = Kind.Saucer, sprite = "saucer_silver", price = 1800, level = 70, stars = 150 },

            new Item { id = "t_oak",     kind = Kind.Table,  sprite = "bg_garden",     price = 0 },
            new Item { id = "t_walnut",  kind = Kind.Table,  sprite = "bg_walnut",     price = 1400, level = 50 },
            new Item { id = "t_mosaic",  kind = Kind.Table,  sprite = "bg_mosaic",     price = 2000, level = 80 },
            new Item { id = "t_kilim",   kind = Kind.Table,  sprite = "bg_kilim",      price = 2400, level = 90, stars = 200 },
            // v1.1: mevsimlik ortuler ve masa susleri
            new Item { id = "t_spring",  kind = Kind.Table,  sprite = "bg_spring",     price = 2600, level = 110 },
            new Item { id = "t_winter",  kind = Kind.Table,  sprite = "bg_winter",     price = 2800, level = 130, stars = 250 },

            new Item { id = "d_none",      kind = Kind.Decor, sprite = "",                price = 0 },
            new Item { id = "d_sugarbowl", kind = Kind.Decor, sprite = "decor_sugarbowl", price = 1000, level = 25 },
            new Item { id = "d_teapot",    kind = Kind.Decor, sprite = "decor_teapot",    price = 1400, level = 45 },
            new Item { id = "d_samovar",   kind = Kind.Decor, sprite = "decor_samovar",   price = 2000, level = 75, stars = 150 },
            // v2.1.1: uzun yolun parcalari (151'den sonra)
            new Item { id = "d_simit",     kind = Kind.Decor, sprite = "decor_simit",     price = 2200, level = 160 },
            new Item { id = "d_vase",      kind = Kind.Decor, sprite = "decor_vase",      price = 2600, level = 200 },
            new Item { id = "t_yayla",     kind = Kind.Table, sprite = "bg_yayla",        price = 3200, level = 240 },
            new Item { id = "d_lamp",      kind = Kind.Decor, sprite = "decor_lamp",      price = 3000, level = 290 },
            new Item { id = "d_radio",     kind = Kind.Decor, sprite = "decor_radio",     price = 3400, level = 350 },
            new Item { id = "t_bogaz",     kind = Kind.Table, sprite = "bg_bogaz",        price = 4000, level = 420 },
        };

        static readonly string[] defaults = { "g_classic", "s_red", "t_oak", "d_none" };

        // takim odulu: bir sekmenin butun parcalari alininca bir kez verilir (COSave.setClaim)
        static readonly int[] setCoins = { 500, 500, 1200, 1200 };
        public static int SetReward(Kind k) => setCoins[(int)k];
        public static int SetSize(Kind k) { int n = 0; foreach (var it in Of(k)) if (it.price > 0) n++; return n; }
        public static int SetOwned(Kind k) { int n = 0; foreach (var it in Of(k)) if (it.price > 0 && Owned(it)) n++; return n; }
        public static bool SetClaimed(Kind k) => (COSave.setClaim & (1 << (int)k)) != 0;
        public static bool SetReady(Kind k) => !SetClaimed(k) && SetOwned(k) >= SetSize(k);
        public static int SetsClaimed() { int n = 0; for (int i = 0; i < 4; i++) if (SetClaimed((Kind)i)) n++; return n; }
        public static bool ClaimSet(Kind k)
        {
            if (!SetReady(k)) return false;
            COSave.setClaim |= 1 << (int)k; COSave.coins += SetReward(k); COSave.Save();
            COOlay.Gonder("set_claim", "set", (int)k, "reward", SetReward(k));
            return true;
        }

        public static IEnumerable<Item> Of(Kind k)
        {
            foreach (var it in All) if (it.kind == k) yield return it;
        }

        public static Item Find(string id)
        {
            foreach (var it in All) if (it.id == id) return it;
            return null;
        }

        public static int CompletedLevels => COSave.level - 1;

        public static bool LevelOk(Item it) => CompletedLevels >= it.level;
        public static bool StarsOk(Item it) => it.stars <= 0 || COSave.TotalStars() >= it.stars;
        public static bool Unlocked(Item it) => LevelOk(it) && StarsOk(it);

        public static bool Owned(Item it)
        {
            if (it.price <= 0) return true;
            foreach (var s in COSave.owned.Split(','))
                if (s == it.id) return true;
            return false;
        }

        public static void Own(Item it)
        {
            if (Owned(it)) return;
            COSave.owned = string.IsNullOrEmpty(COSave.owned) ? it.id : COSave.owned + "," + it.id;
            COSave.Save();
        }

        public static string SelectedId(Kind k)
        {
            string id = k == Kind.Glass ? COSave.selGlass : k == Kind.Saucer ? COSave.selSaucer : k == Kind.Table ? COSave.selTable : COSave.selDecor;
            var it = Find(id);
            return it != null && it.kind == k && Owned(it) ? id : defaults[(int)k];
        }

        public static Item Selected(Kind k) => Find(SelectedId(k));

        public static void Select(Item it)
        {
            if (!Owned(it)) return;
            if (it.kind == Kind.Glass) COSave.selGlass = it.id;
            else if (it.kind == Kind.Saucer) COSave.selSaucer = it.id;
            else if (it.kind == Kind.Table) COSave.selTable = it.id;
            else COSave.selDecor = it.id;
            COSave.Save();
            if (COBoard.I != null) COBoard.I.ApplySkin();
        }

        public static string GlassSprite => Selected(Kind.Glass).sprite;
        public static string SaucerSprite => Selected(Kind.Saucer).sprite;
        public static string TableSprite => Selected(Kind.Table).sprite;
        public static string DecorSprite => Selected(Kind.Decor).sprite;

        // acilmis, alinmamis ve sekeri yeten urun sayisi (ana sayfa rozeti; surekli dirdir etmesin)
        public static int NewCount()
        {
            int n = 0;
            foreach (var it in All) if (Unlocked(it) && !Owned(it) && COSave.coins >= it.price) n++;
            for (int i = 0; i < 4; i++) if (SetReady((Kind)i)) n++;
            return n;
        }

        // bu bolumu bitirince yeni acilan urun var mi
        public static Item UnlockedAt(int completedLevel)
        {
            foreach (var it in All) if (it.price > 0 && it.level == completedLevel && StarsOk(it)) return it;
            return null;
        }
    }
}
