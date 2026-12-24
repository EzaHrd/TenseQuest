# Pemeriksa partitur: hitungan bar harus pas, dan nada panjang tidak boleh berjarak setengah nada dari nada akor.
import musik
N = ['C', 'C#', 'D', 'D#', 'E', 'F', 'F#', 'G', 'G#', 'A', 'A#', 'B']
salah = 0


class Cek(musik.Lagu):
    def taruh(s, *a): pass
    def main(s, *a): pass
    def pukul(s, *a, **k): pass
    def sintetis(s, *a, **k): pass
    def selesai(s, *a, **k): return s

    def lagukan(s, ins, teks, mulai_bar=0, oktaf=0, keras=1.0, sambung=1.0):
        global salah
        t = mulai_bar * s.bar
        for i, ruas in enumerate(teks.split('|')):
            jumlah = 0
            for tok in ruas.split():
                d, _, l = tok.partition(':')
                l = float(l) if l else 1.0
                bar = int(t // s.bar)
                if d != '-':
                    m = s.derajat(d, oktaf)
                    akor, _ = s.nada_akor(bar)
                    kelas = {x % 12 for x in akor}
                    bentrok = [x for x in kelas if (m - x) % 12 in (1, 11)]
                    kuat = (t % s.bar == 0 if s.bar == 3 else (t % s.bar) % 2 == 0) or l >= 2
                    if m % 12 not in kelas and bentrok and kuat and l >= 1:
                        print(f'  {nama} {ins} bar {bar} ketuk {t % s.bar:g}: {tok} = {N[m % 12]} lawan akor {s.akor[bar % len(s.akor)]} {[N[k] for k in sorted(kelas)]}')
                        salah += 1
                jumlah += l
                t += l
            if abs(jumlah - s.bar) > 1e-6 and jumlah % s.bar:
                print(f'  {nama} {ins} ruas {i}: {jumlah} ketuk, seharusnya {s.bar}')
                salah += 1


musik.Lagu = Cek
for nama, f in musik.LAGU.items(): f()
print('temuan:', salah)
