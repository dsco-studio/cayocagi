"""Bolum zorluk bantlari ('orta' oyuncu, sinirsiz hamlede kazanma orani). regen ve kontrol ortak kullanir."""
def band(n, t):
    r = min(1.0, max(0.0, (n - 150) / 300))
    if t == 0: return (0.35 - 0.15 * r, 0.85)
    if t == 1: return (0.22 - 0.10 * r, 0.45 - 0.15 * r)
    return (0.14 - 0.08 * r, 0.30 - 0.12 * r)
