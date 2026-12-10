"""
Cay Ocagi - bulmaca kurallari, cozucu ve zorluk olcumu.
Unity tarafindaki C# kurallari bu dosyanin birebir aynisidir; bolumler burada uretilip dogrulanir.

Kurallar
- Her bardak CAP (4) birim alir. Birimler alttan uste listede tutulur.
- Dokme: kaynak bardagin ustundeki ayni renkli blok, hedef bos ise ya da hedefin ustu ayni renkse,
  hedefte yer kaldigi kadar dokulur.
- Demleme: DEMLI ile SU birbirinin ustune dokulebilir. Her (1 demli + 1 su) cifti 2 TAVSAN KANI olur.
- Kazanma: dolu her bardak tek renk ve tam dolu (4).
- (Hesap B) Seker kupu (SEKER, Bolum 61+): sivi degildir, alinamaz/dokulemez. Ustunde seker olan bardaga
  HER cay (renk sarti olmadan) dokulebilir: ustteki tum seker kupleri erir ve kaybolur, cay kalan dizinin
  ustune eklenir (demleme olmaz). Seker iceren bardak bitmis sayilmaz.
- (Hesap B) Kapakli bardak (Bolum 101+): kapagin bir anahtar rengi vardir. Kapak kapaliyken o bardaktan
  dokulemez, o bardaga dokulemez. Anahtar renkte bir bardak tamamlaninca (4 ayni) kapak kalici olarak acilir.
  Durum S = (bardaklar, kapaklar); kapaklar[i] = 0 (yok/acik) ya da anahtar renk.
- (Hesap A, v1.2) Demlenen bardak (Bolum 126+): kapak degeri TIMER + k (k >= 1 kalan hamle). Kapali kapak gibi
  kilitlidir; HER dokmeden sonra (renk kapaklari acildiktan sonra) tum sayaclar 1 azalir, 0'a inen kapak acilir.
"""
from __future__ import annotations
import random
from dataclasses import dataclass, field

CAP = 4
EMPTY = 0
ACIK, TAVSAN, DEMLI = 1, 2, 3
ELMA, IHLAMUR, ADACAYI, KUSBURNU, SAHLEP, MAVI, BOGURTLEN, PORTAKAL = 4, 5, 6, 7, 8, 9, 10, 11
SU = 12
SEKER = 13          # seker kupu (Hesap B)
HID = 0x40          # gizli (buharli) birim isareti: renk | HID
TIMER = 100         # demlenen bardak: kapak = TIMER + kalan hamle
NORMAL_COLORS = [ACIK, TAVSAN, DEMLI, ELMA, IHLAMUR, ADACAYI, KUSBURNU, SAHLEP, MAVI, BOGURTLEN, PORTAKAL]

State = tuple  # tuple of tuples (bottom -> top)


def col(u):
    return u & ~HID


def top_run(g):
    """(renk, adet) - bardagin ustundeki ayni renkli ve GORUNUR blok. Gizli birim blogu keser."""
    if not g:
        return EMPTY, 0
    c = g[-1]
    n = 1
    for i in range(len(g) - 2, -1, -1):
        if g[i] == c:   # gizli birimin degeri farkli (HID biti) oldugu icin burada durur
            n += 1
        else:
            break
    return c, n


def reveal(g):
    """Ustteki birim gizliyse acar."""
    if g and g[-1] & HID:
        return g[:-1] + (g[-1] & ~HID,)
    return g


def is_mix_pair(a, b):
    return (a == DEMLI and b == SU) or (a == SU and b == DEMLI)


def can_pour(src, dst):
    if not src:
        return False
    sc, _ = top_run(src)
    if sc == SEKER:
        return False                      # seker alinamaz
    if dst and dst[-1] == SEKER:
        return True                       # seker erir, her zaman yer acilir
    if len(dst) >= CAP:
        return False
    if not dst:
        return True
    dc, _ = top_run(dst)
    return sc == dc or is_mix_pair(sc, dc)


def pour(src, dst):
    """Yeni (src, dst, dokulen_adet, karisti_mi) dondurur. can_pour dogru varsayilir."""
    sc, sn = top_run(src)
    if dst and dst[-1] == SEKER:
        _, k = top_run(dst)
        base = dst[:len(dst) - k]
        a = min(sn, CAP - len(base))
        return reveal(src[:len(src) - a]), base + tuple([sc] * a), a, False
    space = CAP - len(dst)
    a = min(sn, space)
    new_src = reveal(src[:len(src) - a])
    if not dst:
        return new_src, tuple([sc] * a), a, False
    dc, dn = top_run(dst)
    if sc == dc:
        return new_src, dst + tuple([sc] * a), a, False
    # demleme: alici ustundeki dn birimlik blok + dokulen a birim
    p = min(a, dn)
    base = dst[:len(dst) - dn]
    new_dst = base + tuple([dc] * (dn - p)) + tuple([TAVSAN] * (2 * p)) + tuple([sc] * (a - p))
    return new_src, new_dst, a, True


def glass_done(g):
    return len(g) == CAP and col(g[0]) != SEKER and all(col(x) == col(g[0]) for x in g)


def mk(glasses, lids=None):
    """S = (bardaklar, kapaklar)"""
    glasses = tuple(tuple(g) for g in glasses)
    return (glasses, tuple(lids) if lids else tuple(0 for _ in glasses))


def is_solved(S):
    for g in S[0]:
        if g and not glass_done(g):
            return False
    return True


def canon(S):
    return tuple(sorted(zip(S[0], S[1])))


def legal_moves(S):
    state, lids = S
    moves = []
    n = len(state)
    for i in range(n):
        if lids[i]:
            continue
        src = state[i]
        if not src:
            continue
        sc, sn = top_run(src)
        uniform_full = (sn == len(src))
        empty_tried = False
        for j in range(n):
            if i == j or lids[j]:
                continue
            dst = state[j]
            if not can_pour(src, dst):
                continue
            if not dst:
                # tek renkli bardagi bos bardaga tasimak anlamsiz; bos bardaklar esdeger
                if uniform_full or empty_tried:
                    continue
                empty_tried = True
            moves.append((i, j))
    return moves


def apply(S, mv):
    state, lids = S
    i, j = mv
    s, d, _, _ = pour(state[i], state[j])
    lst = list(state)
    lst[i], lst[j] = s, d
    if any(lids) and glass_done(d):
        c = col(d[0])
        lids = tuple(0 if k == c else k for k in lids)
    if any(k > TIMER for k in lids):
        lids = tuple((k - 1 if k - 1 > TIMER else 0) if k > TIMER else k for k in lids)
    return (tuple(lst), lids)


def heuristic_order(S, moves):
    state = S[0]
    # once: tamamlayan, ayni renge eklenen, karisim; sonra bos bardaga
    def score(mv):
        i, j = mv
        src, dst = state[i], state[j]
        sc, sn = top_run(src)
        if not dst:
            return 3
        dc, dn = top_run(dst)
        if sc == dc:
            return 0 if dn + sn >= CAP else 1
        return 2
    return sorted(moves, key=score)


def from_level(lv):
    """levels.json kaydindan S (gizli birimler ve kapaklar dahil)"""
    gl = [list(g) for g in lv["glasses"]]
    for gi, ui in lv.get("hidden", []):
        gl[gi][ui] |= HID
    lids = [0] * len(gl)
    for gi, c in lv.get("lids", []):
        lids[gi] = c
    return mk(gl, lids)


def solve(state, node_limit=400_000):
    """DFS + ziyaret kumesi. (cozum_hamleleri | None, ziyaret_sayisi)."""
    seen = set()
    path = []
    stack = [(state, iter(heuristic_order(state, legal_moves(state))))]
    seen.add(canon(state))
    if is_solved(state):
        return [], 1
    while stack:
        st, it = stack[-1]
        nxt = next(it, None)
        if nxt is None:
            stack.pop()
            if path:
                path.pop()
            continue
        ns = apply(st, nxt)
        c = canon(ns)
        if c in seen:
            continue
        seen.add(c)
        if len(seen) > node_limit:
            return None, len(seen)
        path.append(nxt)
        if is_solved(ns):
            return list(path), len(seen)
        stack.append((ns, iter(heuristic_order(ns, legal_moves(ns)))))
    return None, len(seen)


def playout_success(state, rng, tries=60, max_steps=400):
    """Siradan bir oyuncuyu taklit eden rastgele oyunlar: makul hamleleri tercih eder, geri alma yok.
    Basari orani zorluk olcusudur (dusuk = zor)."""
    wins = 0
    for _ in range(tries):
        st = state
        visited = {canon(st)}
        for _ in range(max_steps):
            if is_solved(st):
                wins += 1
                break
            mvs = [m for m in legal_moves(st) if canon(apply(st, m)) not in visited]
            if not mvs:
                break
            ordered = heuristic_order(st, mvs)
            # %70 en iyi gorunen hamle grubundan, %30 tamamen rastgele
            if rng.random() < 0.7:
                best = ordered[0]
                i, j = best
                group = [m for m in ordered if _cls(st, m) == _cls(st, best)]
                mv = rng.choice(group)
            else:
                mv = rng.choice(mvs)
            st = apply(st, mv)
            visited.add(canon(st))
    return wins / tries


def _cls(S, mv):
    state = S[0]
    i, j = mv
    src, dst = state[i], state[j]
    sc, sn = top_run(src)
    if not dst:
        return 3
    dc, dn = top_run(dst)
    if sc == dc:
        return 0 if dn + sn >= CAP else 1
    return 2
