"""Perakit bangunan dan benda dunia Tense Quest.

Sumbu: Z ke atas, depan benda = -Y, satuan meter. Semua bentuk dibuat dari angka (numpy) supaya bisa dibuat ulang kapan saja.
Setiap titik membawa: posisi, normal, warna (sRGB), uv dalam meter, dan bobot goyang angin.
rinci = 1 untuk model dekat, 0 untuk model jauh yang ringan (dipakai otomatis oleh LODGroup di Unity).
"""
import contextlib
import math
import numpy as np

# Nama bahan dunia; tekstur dan kilapnya diatur di Unity (PembuatMaterialHD).
BAHAN = ['Kayu', 'Batu', 'Plester', 'Genteng', 'Halus', 'Logam', 'Kain', 'Kulit', 'Daun', 'Pinus', 'Jendela', 'Pijar', 'Kaca', 'Kristal', 'Air', 'Api', 'Jerami', 'Panel', 'Cermin']


def hexa(h):
    if not isinstance(h, str):
        return np.asarray(h, float)[:3]
    h = h.lstrip('#')
    return np.array([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)])


def campur(a, b, t):
    return hexa(a) * (1 - t) + hexa(b) * t


def rot(x=0, y=0, z=0):
    x, y, z = map(math.radians, (x, y, z))
    X = np.array([[1, 0, 0], [0, math.cos(x), -math.sin(x)], [0, math.sin(x), math.cos(x)]])
    Y = np.array([[math.cos(y), 0, math.sin(y)], [0, 1, 0], [-math.sin(y), 0, math.cos(y)]])
    Z = np.array([[math.cos(z), -math.sin(z), 0], [math.sin(z), math.cos(z), 0], [0, 0, 1]])
    return Z @ Y @ X


def satuan(v):
    return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-9)


def matriks(p=(0, 0, 0), r=(0, 0, 0), s=1.0):
    M = np.eye(4)
    M[:3, :3] = (rot(*r) if len(np.shape(r)) == 1 else np.asarray(r)) @ np.diag(np.broadcast_to(np.asarray(s, float), 3))
    M[:3, 3] = p
    return M


def catmull(P, n):
    P = np.asarray(P, float)
    if len(P) == 2:
        t = np.linspace(0, 1, n)[:, None]
        return P[0] * (1 - t) + P[1] * t
    Q = np.vstack([2 * P[0] - P[1], P, 2 * P[-1] - P[-2]])
    s = np.linspace(0, len(P) - 1, n)
    i = np.minimum(s.astype(int), len(P) - 2)
    t = (s - i)[:, None]
    a, b, c, d = Q[i], Q[i + 1], Q[i + 2], Q[i + 3]
    return 0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t ** 2 + (3 * b - a - 3 * c + d) * t ** 3)


class Wadah:
    def __init__(self, nama='', pusat=(0, 0, 0), sumbu='', laju=0.0):
        self.nama, self.pusat, self.sumbu, self.laju = nama, np.asarray(pusat, float), sumbu, laju
        self.isi = {}

    def tambah(self, bahan, V, N, C, U, G, F):
        w = self.isi.setdefault(bahan, [[], [], [], [], [], [], 0])
        for k, x in enumerate((V, N, C, U, G)):
            w[k].append(np.asarray(x, np.float32))
        w[5].append(np.asarray(F, np.int64) + w[6])
        w[6] += len(V)


class Benda:
    def __init__(self, nama, rinci=1):
        self.nama, self.rinci = nama, rinci
        self.acak = np.random.default_rng(sum((i + 1) * ord(c) for i, c in enumerate(nama)) % 100003)
        self.utama = Wadah()
        self.anak = []
        self.kini = self.utama
        self.M = [np.eye(4)]
        self.titik = []   # (nama, posisi)
        self.goyang_bawaan = None

    # ---------- tempat ----------
    @contextlib.contextmanager
    def di(self, p=(0, 0, 0), r=(0, 0, 0), s=1.0):
        self.M.append(self.M[-1] @ matriks(p, r, s))
        yield self
        self.M.pop()

    @contextlib.contextmanager
    def bagian(self, nama, pusat, sumbu='y', laju=30.0):
        """Bagian yang berputar sendiri (roda gigi, jarum jam, baling-baling)."""
        w = Wadah(nama, (self.M[-1] @ np.append(np.asarray(pusat, float), 1))[:3], sumbu, laju)
        self.anak.append(w)
        lama, self.kini = self.kini, w
        self.M.append(self.M[-1] @ matriks(pusat))
        yield self
        self.M.pop()
        self.kini = lama

    def tanda(self, nama, p):
        self.titik.append((nama, (self.M[-1] @ np.append(np.asarray(p, float), 1))[:3]))

    def lampu(self, x, y, z):
        self.tanda('Lampu', (x, y, z))

    def ac(self, a, b):
        return a + self.acak.random() * (b - a)

    def ragam(self, warna, kuat=0.06):
        c = hexa(warna) * (1 + (self.acak.random() - 0.5) * 2 * kuat) + (self.acak.random(3) - 0.5) * kuat * 0.35
        return np.clip(c, 0, 1.6)

    # ---------- inti ----------
    def tambah(self, bahan, V, N, F, warna, U, goyang=0.0, M=None):
        V, N = np.asarray(V, float), np.asarray(N, float)
        T = self.M[-1] if M is None else self.M[-1] @ M
        A = T[:3, :3]
        V = V @ A.T + T[:3, 3]
        N = satuan(N @ np.linalg.inv(A))
        C = np.asarray(hexa(warna) if isinstance(warna, str) else warna, float)
        if C.ndim == 1:
            C = np.repeat(C[None, :3], len(V), 0)
        G = np.broadcast_to(np.asarray(goyang, float), len(V)).copy()
        F = [tuple(f) for f in F]
        tri = []
        for f in F:
            tri += [(f[0], f[i], f[i + 1]) for i in range(1, len(f) - 1)]
        tri = np.array(tri, np.int64)
        if len(tri) == 0:
            return
        if np.linalg.det(A) < 0:
            tri = tri[:, ::-1]
        # Putaran sisi mengikuti normal supaya tidak ada sisi yang terbalik.
        a, b, c = V[tri[:, 0]], V[tri[:, 1]], V[tri[:, 2]]
        n = np.cross(b - a, c - a)
        balik = (n * N[tri].mean(1)).sum(1) < 0
        tri[balik] = tri[balik][:, ::-1]
        tri = tri[np.linalg.norm(n, axis=1) > 1e-9]
        self.kini.tambah(bahan, V - self.kini.pusat, N, C, U, G, tri)

    def _uv(self, V, n, serat):
        """Proyeksi datar: serat (sumbu terpanjang) selalu mengikuti U."""
        a = int(np.argmax(np.abs(n)))
        s = [i for i in range(3) if i != a]
        if serat == s[1]:
            s = s[::-1]
        elif serat not in s:
            s = s if s[1] == 2 or True else s
        return V[:, s]

    # ---------- balok bersudut halus ----------
    def kotak(self, p, u, bahan='Kayu', warna='#8a6a58', r=(0, 0, 0), bevel=0.02, bagi=0.0, runcing=(1, 1), ragam=0.06, goyang=0.0, serat=None):
        """p pusat, u ukuran, runcing = skala sisi atas, bagi = jarak pembagian sisi (untuk dinding besar)."""
        u = np.asarray(u, float)
        h = u / 2
        b = min(bevel, h.min() * 0.6) if self.rinci else 0.0
        serat = int(np.argmax(u)) if serat is None else serat
        n = [max(1, int(math.ceil(x / bagi))) if bagi else (1 if x < 1.6 else int(math.ceil(x / 1.3))) for x in u]
        if not self.rinci:
            n = [min(k, 3) for k in n]
        V, N, U, F, tepi = [], [], [], [], {}
        geser = self.acak.random(2) * 7
        for a in range(3):
            o = [(1, 2), (2, 0), (0, 1)][a]
            for d in (-1, 1):
                s0 = np.linspace(-h[o[0]] + b, h[o[0]] - b, n[o[0]] + 1)
                s1 = np.linspace(-h[o[1]] + b, h[o[1]] - b, n[o[1]] + 1)
                q = np.zeros((len(s0), len(s1), 3))
                q[..., a] = d * h[a]
                q[..., o[0]] = s0[:, None]
                q[..., o[1]] = s1[None]
                k = sum(len(v) for v in V)
                q = q.reshape(-1, 3)
                nn = np.zeros(3)
                nn[a] = d
                V.append(q)
                N.append(np.repeat(nn[None], len(q), 0))
                U.append(self._uv(q, nn, serat) + geser)
                w = len(s1)
                id_ = k + np.arange(len(q)).reshape(len(s0), w)
                for i in range(len(s0) - 1):
                    for j in range(w - 1):
                        F.append((id_[i, j], id_[i + 1, j], id_[i + 1, j + 1], id_[i, j + 1]))
                for sg, baris in ((-1, id_[0]), (1, id_[-1])):
                    tepi[(a, d, o[0], sg)] = baris
                for sg, baris in ((-1, id_[:, 0]), (1, id_[:, -1])):
                    tepi[(a, d, o[1], sg)] = baris
        if b > 0:
            for a in range(3):
                for c in range(a + 1, 3):
                    for d in (-1, 1):
                        for e in (-1, 1):
                            A, B = tepi[(a, d, c, e)], tepi[(c, e, a, d)]
                            for i in range(len(A) - 1):
                                F.append((A[i], A[i + 1], B[i + 1], B[i]))
            sudut = {}
            semua = np.concatenate(V)
            for k, q in enumerate(semua):
                t = tuple(np.sign(q).astype(int))
                if (np.abs(q) >= h - b - 1e-9).all():
                    sudut.setdefault(t, []).append(k)
            for v in sudut.values():
                if len(v) == 3:
                    F.append(tuple(v))
        V, N, U = np.concatenate(V), np.concatenate(N), np.concatenate(U)
        if tuple(runcing) != (1, 1):
            t = (V[:, 2] / u[2] + 0.5)
            V[:, 0] *= 1 + (runcing[0] - 1) * t
            V[:, 1] *= 1 + (runcing[1] - 1) * t
            N[:, 2] += np.abs(N[:, 0]) * (1 - runcing[0]) * h[0] / u[2] + np.abs(N[:, 1]) * (1 - runcing[1]) * h[1] / u[2]
        self.tambah(bahan, V, N, F, self.ragam(warna, ragam), U, goyang, matriks(p, r))

    def balok(self, a, b, tebal, bahan='Kayu', warna='#8a6a58', lebar=None, atas=(0, 0, 1), bevel=0.02, ragam=0.06, sisa=0.0):
        """Balok dari titik a ke titik b."""
        a, b = np.asarray(a, float), np.asarray(b, float)
        z = b - a
        L = np.linalg.norm(z)
        z = z / L
        x = np.cross(np.asarray(atas, float), z)
        if np.linalg.norm(x) < 1e-3:
            x = np.cross((0, 1, 0), z)
        x = satuan(x)
        R = np.stack([x, np.cross(z, x), z], 1)
        self.kotak((a + b) / 2, (lebar or tebal, tebal, L + sisa), bahan, warna, R, bevel, ragam=ragam, serat=2)

    # ---------- benda bubut ----------
    def bubut(self, p, profil, bahan='Batu', warna='#ffffff', n=18, r=(0, 0, 0), segi=False, sudut=38, ragam=0.05, warna2=None, fase=0.0, busur=360, goyang=0.0):
        """profil: daftar (jari-jari, tinggi) dari bawah ke atas, diputar mengelilingi sumbu Z."""
        P = np.asarray(profil, float)
        if not self.rinci:
            n = max(5, int(n * 0.5)) if not segi else n
        penuh = busur >= 360
        th = np.radians(fase) + np.linspace(0, math.radians(busur), n + 1)
        d = np.diff(P, axis=0)
        L = np.linalg.norm(d, axis=1)
        ok = L > 1e-6
        nor = np.stack([d[:, 1], -d[:, 0]], 1) / np.maximum(L, 1e-9)[:, None]
        jarak = np.concatenate([[0], np.cumsum(L)])
        V, N, U, F, T = [], [], [], [], []
        k = 0
        rm = max(P[:, 0].max(), 1e-3)
        for i in range(len(d)):
            if not ok[i]:
                continue
            na = nb = nor[i]
            if not segi:
                if i > 0 and ok[i - 1] and np.dot(nor[i - 1], nor[i]) > math.cos(math.radians(sudut)):
                    na = satuan(nor[i - 1] + nor[i])
                if i < len(d) - 1 and ok[i + 1] and np.dot(nor[i + 1], nor[i]) > math.cos(math.radians(sudut)):
                    nb = satuan(nor[i + 1] + nor[i])
            for j in range(n):
                t0, t1 = th[j], th[j + 1]
                m = (t0 + t1) / 2
                for (rr, zz), nn, vv in ((P[i], na, jarak[i]), (P[i + 1], nb, jarak[i + 1])):
                    for t, q in ((t0, j), (t1, j + 1)):
                        c, s = math.cos(t), math.sin(t)
                        cn, sn = (math.cos(m), math.sin(m)) if segi else (c, s)
                        V.append((rr * c, rr * s, zz))
                        N.append((nn[0] * cn, nn[0] * sn, nn[1]))
                        U.append((t * rm, vv))
                        T.append((zz - P[:, 1].min()) / max(1e-6, np.ptp(P[:, 1])))
                F.append((k, k + 1, k + 3, k + 2))
                k += 4
        w = self.ragam(warna, ragam)
        if warna2 is not None:
            t = np.array(T)[:, None]
            w = w * (1 - t) + hexa(warna2) * t
        self.tambah(bahan, V, N, F, w, np.array(U) + self.acak.random(2) * 5, goyang, matriks(p, r))

    def silinder(self, p, r0, r1, t, bahan='Kayu', warna='#8a6a58', n=12, r=(0, 0, 0), bevel=0.02, **k):
        b = min(bevel, r0 * 0.4 + 1e-4, max(r1, 0.02) * 0.4, t * 0.3)
        self.bubut(p, [(0, 0), (r0 - b, 0), (r0, b), (r1, t - b), (max(r1 - b, 0), t), (0, t)], bahan, warna, n, r, **k)

    def bola(self, p, r, bahan='Halus', warna='#ffffff', n=16, m=9, potong=(0, 1), **k):
        r = np.broadcast_to(np.asarray(r, float), 3)
        a = np.linspace(-math.pi / 2 + math.pi * potong[0], -math.pi / 2 + math.pi * potong[1], m if self.rinci else max(4, m // 2))
        with self.di(p, (0, 0, 0), r):
            self.bubut((0, 0, 0), [(math.cos(x), math.sin(x)) for x in a], bahan, warna, n, sudut=80, **k)

    def cincin(self, p, besar, tebal, bahan='Logam', warna='#c9963f', r=(0, 0, 0), n=28, m=8, busur=360, **k):
        m = m if self.rinci else 4
        a = np.linspace(0, 2 * math.pi, m + 1)
        self.bubut(p, [(besar + tebal * math.cos(x), tebal * math.sin(x)) for x in a], bahan, warna, n, r, sudut=100, busur=busur, **k)

    # ---------- pipa, dahan, sulur ----------
    def tabung(self, P, R, bahan='Kayu', warna='#6d5340', n=8, sampel=None, goyang=0.0, warna2=None, tutup=True, ragam=0.05):
        P = np.asarray(P, float)
        R = np.atleast_1d(np.asarray(R, float))
        s = sampel or max(2, len(P))
        if not self.rinci:
            n, s = max(4, n // 2 + 1), max(2, (s + 1) // 2)
        P = catmull(P, s)
        R = np.interp(np.linspace(0, 1, s), np.linspace(0, 1, len(R)), R) if len(R) > 1 else np.full(s, R[0])
        T = satuan(np.gradient(P, axis=0))
        u = np.array([0.0, 0, 1]) if abs(T[0][2]) < 0.9 else np.array([1.0, 0, 0])
        L = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(P, axis=0), axis=1))])
        th = np.linspace(0, 2 * math.pi, n + 1)
        V, N, U, G, W = [], [], [], [], []
        for i in range(s):
            u = satuan(u - T[i] * np.dot(u, T[i]))
            w = np.cross(T[i], u)
            d = np.cos(th)[:, None] * u + np.sin(th)[:, None] * w
            V.append(P[i] + d * R[i])
            N.append(d)
            U.append(np.stack([np.full(n + 1, L[i]), th * max(R.max(), 0.02)], 1))
            f = i / (s - 1)
            G.append(np.full(n + 1, goyang(P[i]) if callable(goyang) else goyang if np.isscalar(goyang) else goyang[0] * (1 - f) + goyang[1] * f))
            W.append(np.repeat((hexa(warna) * (1 - f) + (hexa(warna2) if warna2 is not None else hexa(warna)) * f)[None], n + 1, 0))
        F = [(i * (n + 1) + j, i * (n + 1) + j + 1, (i + 1) * (n + 1) + j + 1, (i + 1) * (n + 1) + j) for i in range(s - 1) for j in range(n)]
        V, N, U, G, W = map(np.concatenate, (V, N, U, G, W))
        if tutup:
            for i, arah in ((0, -1), (s - 1, 1)):
                k = len(V)
                V = np.vstack([V, P[i] + th[:0, None] * 0 if False else V[i * (n + 1):(i + 1) * (n + 1)]])
                N = np.vstack([N, np.repeat((T[i] * arah)[None], n + 1, 0)])
                U = np.vstack([U, U[i * (n + 1):(i + 1) * (n + 1)]])
                G = np.append(G, G[i * (n + 1):(i + 1) * (n + 1)])
                W = np.vstack([W, W[i * (n + 1):(i + 1) * (n + 1)]])
                F.append(tuple(k + j for j in range(n)))
        self.tambah(bahan, V, N, F, np.clip(W * (1 + (self.acak.random() - 0.5) * 2 * ragam), 0, 2), U + self.acak.random(2) * 5, G)

    # ---------- lempeng bergambar (gunungan, lengkung, penyangga) ----------
    def lempeng(self, titik, tebal, bahan='Kayu', warna='#8a6a58', p=(0, 0, 0), r=(0, 0, 0), lubang=None, bevel=0.0, ragam=0.05, goyang=0.0):
        """titik: daftar (x, z) berlawanan arah jarum jam dilihat dari depan (-Y). Tebal sepanjang Y, muka depan di y = 0."""
        from mathutils.geometry import tessellate_polygon
        T = np.asarray(titik, float)
        luas = 0.5 * np.sum(T[:, 0] * np.roll(T[:, 1], -1) - np.roll(T[:, 0], -1) * T[:, 1])
        if luas < 0:
            T = T[::-1]
        kel = [T] + ([np.asarray(lubang, float)] if lubang is not None else [])
        b = bevel if self.rinci else 0
        V, N, U, F = [], [], [], []
        semua = np.vstack(kel)
        tri = tessellate_polygon([[(q[0], q[1], 0) for q in k] for k in kel])
        dalam = semua
        if b:
            K = []
            for i, k in enumerate(kel):
                e = satuan(np.roll(k, -1, 0) - k)
                nn = np.stack([e[:, 1], -e[:, 0]], 1) * (1 if i == 0 else (1 if 0.5 * np.sum(k[:, 0] * np.roll(k[:, 1], -1) - np.roll(k[:, 0], -1) * k[:, 1]) > 0 else -1))
                m = satuan(nn + np.roll(nn, 1, 0))
                K.append(k - m * b * (1 if i == 0 else -1))
            dalam = np.vstack(K)
        for y, arah in ((0.0, -1.0), (tebal, 1.0)):
            k = len(V)
            V += [(q[0], y, q[1]) for q in dalam]
            N += [(0, arah, 0)] * len(dalam)
            U += [(q[0], q[1]) for q in dalam]
            F += [tuple(k + i for i in t) for t in tri]
        a0 = 0
        for i, q in enumerate(kel):
            m = len(q)
            arahL = 1 if 0.5 * np.sum(q[:, 0] * np.roll(q[:, 1], -1) - np.roll(q[:, 0], -1) * q[:, 1]) > 0 else -1
            for j in range(m):
                c, d = q[j], q[(j + 1) % m]
                e = d - c
                L = np.linalg.norm(e)
                if L < 1e-6:
                    continue
                nn = np.array([e[1], 0, -e[0]]) / L * arahL * (1 if i == 0 else -1)
                k = len(V)
                V += [(c[0], b, c[1]), (d[0], b, d[1]), (d[0], tebal - b, d[1]), (c[0], tebal - b, c[1])]
                N += [nn] * 4
                U += [(0, 0), (L, 0), (L, tebal), (0, tebal)]
                F.append((k, k + 1, k + 2, k + 3))
                if b:
                    j1 = (j + 1) % m
                    F.append((a0 + j, a0 + j1, k + 1, k))
                    F.append((len(dalam) + a0 + j, len(dalam) + a0 + j1, k + 2, k + 3))
            a0 += m
        self.tambah(bahan, V, N, F, self.ragam(warna, ragam), np.asarray(U) + self.acak.random(2) * 5, goyang, matriks(p, r))

    @staticmethod
    def busur(w, h, n=10, tajam=0.0):
        """Bentuk pintu/jendela beratap lengkung: lebar w, tinggi total h, alas di z = 0. tajam > 0 = lengkung lancip."""
        r = w / 2
        t = np.linspace(0, math.pi, n + 1)
        a = [(-r, 0), (r, 0)]
        for x in t:
            z = math.sin(x) * r * (1 + tajam * (1 - abs(math.cos(x))))
            a.append((math.cos(x) * r, h - r * (1 + tajam) + z))
        return a

    def gir(self, p, R, gigi=12, tebal=0.12, bahan='Logam', warna='#c9963f', r=(0, 0, 0), jari=5, tinggi_gigi=None, dalam=0.72):
        """Roda gigi: cincin bergigi, jari-jari, dan poros. Sumbu putar = Y."""
        tg = tinggi_gigi or R * 0.16
        L = []
        for i in range(gigi):
            a = 2 * math.pi * i / gigi
            s = 2 * math.pi / gigi
            for f, q in ((-0.30, R - tg), (-0.18, R), (0.18, R), (0.30, R - tg)):
                L.append((math.cos(a + f * s) * q, math.sin(a + f * s) * q))
        n = 20 if self.rinci else 10
        H = [(math.cos(2 * math.pi * i / n) * (R - tg) * dalam, math.sin(2 * math.pi * i / n) * (R - tg) * dalam) for i in range(n)]
        with self.di(p, r):
            self.lempeng(L, tebal, bahan, warna, (0, -tebal / 2, 0), lubang=H, bevel=min(0.02, tebal * 0.15))
            for i in range(jari):
                a = 2 * math.pi * i / jari
                q = (R - tg) * dalam
                self.balok((0, 0, 0), (math.cos(a) * q * 1.04, 0, math.sin(a) * q * 1.04), tebal * 0.6, bahan, warna, lebar=R * 0.11, atas=(0, 1, 0), bevel=0.01)
            self.silinder((0, tebal * 0.75, 0), R * 0.2, R * 0.2, tebal * 1.5, bahan, warna, 12, (90, 0, 0))

    # ---------- permukaan bersisik: genteng, sirap ----------
    def genteng(self, S, lebar, panjang, warna, bahan='Genteng', ubin=(0.36, 0.42), lengkung=0.05, tebal=0.045, ragam=0.10, sela=0.06, warna2=None):
        """S(u, v) -> titik & normal (array). u 0..1 mendatar, v 0..1 dari tepi bawah ke puncak. lebar(v) dalam meter."""
        baris = max(1, int(round(panjang / ubin[1])))
        VV, NN, UU, CC, FF, k = [], [], [], [], [], 0
        ku = 3 if self.rinci else 2
        for i in range(baris):
            v0, v1 = i / baris, min(1.0, (i + 1.22) / baris)
            W = lebar((v0 + min(1.0, (i + 1) / baris)) / 2)
            m = max(1, int(round(W / ubin[0]))) if self.rinci else 1
            off = 0.5 * (i % 2) if self.rinci else 0
            awal = np.arange(m + (1 if off else 0)) - off
            u0, u1 = np.clip(awal / m, 0, 1), np.clip((awal + 1) / m, 0, 1)
            c = (self.acak.random((len(u0), 1)) - 0.5) * 2 * ragam
            w = hexa(warna) * (1 + c) + (self.acak.random((len(u0), 3)) - 0.5) * ragam * 0.3
            if warna2 is not None:
                w = np.where(self.acak.random((len(u0), 1)) < 0.16, hexa(warna2) * (1 + c), w)
            g = sela * 0.5 * (u1 - u0) if self.rinci else 0 * u0
            naik = self.acak.random(len(u0)) * 0.012 if self.rinci else 0 * u0
            kol = np.linspace(0, 1, ku)
            pts, nor = [], []
            for f in kol:
                uu = u0 + g + (u1 - u0 - 2 * g) * f
                cem = math.sin(f * math.pi) * lengkung if self.rinci else lengkung * 0.5
                for vv, angkat in ((v0, tebal + 0.03), (v1, 0.012)):
                    q, n = S(uu, np.full_like(uu, vv))
                    pts.append(q + n * (angkat + cem + naik)[:, None] if np.ndim(naik) else q + n * (angkat + cem))
                    nor.append((n, f))
                q, n = S(uu, np.full_like(uu, v0))
                pts.append(q + n * 0.004)
                nor.append((n, f))
            pts = np.stack(pts, 1)  # ubin, titik, 3
            sisi = satuan(pts[:, -3] - pts[:, 0])
            nn = []
            for (n, f) in nor:
                nn.append(satuan(n + sisi * (f - 0.5) * (1.5 if self.rinci else 0) * lengkung / 0.05))
            nn = np.stack(nn, 1)
            t = pts.shape[1]
            for f in range(ku - 1):
                a = 3 * f
                FF += [(k + z * t + a, k + z * t + a + 3, k + z * t + a + 4, k + z * t + a + 1) for z in range(len(u0))]
            VV.append(pts.reshape(-1, 3)); NN.append(nn.reshape(-1, 3))
            CC.append(np.repeat(w, t, 0))
            UU.append(pts.reshape(-1, 3)[:, :2] * 1.0)
            k += len(u0) * t
            # muka bawah ubin (tebalnya)
            muka = pts[:, [i2 for f in range(ku) for i2 in (3 * f, 3 * f + 2)]]
            turun = satuan(pts[:, 0] - pts[:, 1])
            VV.append(muka.reshape(-1, 3)); NN.append(np.repeat(turun, muka.shape[1], 0))
            CC.append(np.repeat(w * 0.8, muka.shape[1], 0)); UU.append(muka.reshape(-1, 3)[:, :2])
            t2 = muka.shape[1]
            for f in range(ku - 1):
                a = 2 * f
                FF += [(k + z * t2 + a, k + z * t2 + a + 2, k + z * t2 + a + 3, k + z * t2 + a + 1) for z in range(len(u0))]
            k += len(u0) * t2
        self.tambah(bahan, np.concatenate(VV), np.concatenate(NN), FF, np.concatenate(CC), np.concatenate(UU))

    def lereng(self, a, b, c, d, lekuk=0.0):
        """Permukaan atap dari empat sudut: a kiri-bawah, b kanan-bawah, c kanan-atas, d kiri-atas. lekuk > 0 = tepi atap melentik."""
        a, b, c, d = (np.asarray(x, float) for x in (a, b, c, d))
        n = satuan(np.cross((b - a) + (c - d), (d - a) + (c - b)))
        if n[2] < 0:
            n = -n

        def S(u, v):
            u, v = np.asarray(u)[..., None], np.asarray(v)[..., None]
            q = (a * (1 - u) + b * u) * (1 - v) + (d * (1 - u) + c * u) * v
            t = lekuk * 4 * v * (1 - v)
            nn = satuan(n + satuan((d + c - a - b)) * lekuk * 4 * (1 - 2 * v) / max(0.1, np.linalg.norm((d + c - a - b) / 2)))
            return q - n * t, nn
        lb, la = np.linalg.norm(b - a), np.linalg.norm(c - d)
        return S, (lambda v: lb * (1 - v) + la * v), np.linalg.norm((d + c - a - b) / 2)

    def atap_pelana(self, w, d, z, t, warna, tepi=0.45, samping=0.35, lekuk=0.14, kayu='#6d4c38', bahan='Genteng', arah='x', warna2=None, ubin=(0.36, 0.42), bubungan=None, papan=True):
        """Atap dua lereng; bubungan sejajar X (arah='x', gunungan di kiri-kanan) atau Y (gunungan menghadap depan)."""
        with self.di((0, 0, 0), (0, 0, 0 if arah == 'x' else 90)):
            if arah != 'x':
                w, d = d, w
            H = d / 2 + tepi
            zt = z + t
            zb = z - tepi * t / (d / 2) * 0.72
            X = w / 2 + samping
            for s in (-1, 1):
                ku = ((-X, s * H, zb), (X, s * H, zb), (X, 0, zt), (-X, 0, zt))
                S, lb, pj = self.lereng(*ku, lekuk)
                self.genteng(S, lb, pj, warna, bahan, ubin, warna2=warna2)
                # lapisan kayu di bawah genteng
                g = 5 if self.rinci else 2
                uu, vv = np.meshgrid([0, 1], np.linspace(0, 1, g + 1))
                q, n = S(uu.ravel(), vv.ravel())
                for off, tanda in ((-0.13, -1), (-0.05, 1)):
                    self.tambah('Kayu', q + n * off, n * tanda, [(2 * i, 2 * i + 1, 2 * i + 3, 2 * i + 2) for i in range(g)], hexa(kayu) * 0.8, q[:, [0, 1]])
                # papan tepi di gunungan mengikuti lengkung atap
                if papan:
                    for x in (-X, X):
                        v = np.linspace(0, 1, g + 1)
                        q, n = S(np.zeros_like(v) if x < 0 else np.ones_like(v), v)
                        for i in range(g):
                            self.balok(q[i] - n[i] * 0.06, q[i + 1] - n[i + 1] * 0.06, 0.26, 'Kayu', kayu, lebar=0.09, atas=(1, 0, 0) if False else np.cross((1, 0, 0), q[i + 1] - q[i]), sisa=0.03, ragam=0.02)
                    q, n = S(np.array([0.0, 1.0]), np.zeros(2))
                    self.balok(q[0] - n[0] * 0.07, q[1] - n[1] * 0.07, 0.12, 'Kayu', kayu, lebar=0.08, sisa=0.05)
            # bubungan
            bw = bubungan or campur(warna, '#ffffff', 0.12)
            k = max(2, int(2 * X / 0.42)) if self.rinci else 1
            for i in range(k):
                x0 = -X + 2 * X * i / k
                self.bubut((x0, 0, zt + 0.0), [(0.15, 0), (0.17, 0.02), (0.15, 2 * X / k)], bahan, bw, 8, (0, 90, 0), sudut=70, ragam=0.08)

    def atap_limas(self, w, d, z, t, warna, tepi=0.4, lekuk=0.16, puncak=(0, 0), kayu='#6d4c38', bahan='Genteng', warna2=None, ubin=(0.36, 0.42), bubungan=None):
        """Atap empat lereng; puncak = panjang bubungan (x, y)."""
        X, Y = w / 2 + tepi, d / 2 + tepi
        px, py = puncak[0] / 2 + 0.02, puncak[1] / 2 + 0.02
        zb, zt = z - 0.12, z + t
        B = [(-X, -Y, zb), (X, -Y, zb), (X, Y, zb), (-X, Y, zb)]
        A = [(-px, -py, zt), (px, -py, zt), (px, py, zt), (-px, py, zt)]
        for i in range(4):
            j = (i + 1) % 4
            S, lb, pj = self.lereng(B[i], B[j], A[j], A[i], lekuk)
            self.genteng(S, lb, pj, warna, bahan, ubin, warna2=warna2)
            v = np.linspace(0, 1, 6 if self.rinci else 3)
            q, n = S(np.zeros_like(v), v)
            self.tabung(q + n * 0.02, [0.1, 0.08], bahan, bubungan if bubungan is not None else campur(warna, '#ffffff', 0.12), 6)
            q, n = S(np.array([0.0, 1.0]), np.zeros(2))
            self.balok(q[0] - n[0] * 0.05, q[1] - n[1] * 0.05, 0.13, 'Kayu', kayu, lebar=0.09)
        self.tambah('Kayu', np.array(B) + (0, 0, 0.0), np.repeat([[0, 0, -1.0]], 4, 0), [(0, 1, 2, 3)], hexa(kayu) * 0.7, np.array(B)[:, :2])

    def atap_kerucut(self, r, z, t, warna, tepi=0.35, n=0, lekuk=0.25, bahan='Genteng', warna2=None, ubin=(0.34, 0.4), pangkat=1.0, puncak=0.03, p=(0, 0)):
        """Atap kerucut menara. n > 0 = bersegi n."""
        R = r + tepi

        def S(u, v):
            u, v = np.asarray(u, float), np.asarray(v, float)
            a = u * 2 * math.pi
            rr = puncak + (R - puncak) * (1 - v) ** (1 + lekuk)
            zz = z - 0.1 + (t + 0.1) * v
            dr = -(R - puncak) * (1 + lekuk) * np.maximum(1 - v, 1e-3) ** lekuk
            N = satuan(np.stack([np.cos(a) * t, np.sin(a) * t, -dr], -1))
            return np.stack([p[0] + rr * np.cos(a), p[1] + rr * np.sin(a), zz], -1), N
        lama = self.rinci
        if lama:
            self.genteng(S, lambda v: 2 * math.pi * (puncak + (R - puncak) * (1 - v) ** (1 + lekuk)), math.hypot(R, t), warna, bahan, ubin, warna2=warna2)
        else:
            v = np.linspace(0, 1, 5)
            q, _ = S(np.zeros(5), v)
            self.bubut((p[0], p[1], 0), [(math.hypot(a[0] - p[0], a[1] - p[1]), a[2]) for a in q], bahan, warna, 20)
        self.bubut((p[0], p[1], 0), [(0, z - 0.14), (R - 0.05, z - 0.14), (R - 0.02, z - 0.06)], 'Kayu', '#5c4334', 20, sudut=20)

    # ---------- daun ----------
    def tajuk(self, gumpal, banyak, ukuran, warna, warna2, bahan='Daun', goyang=None, tegak=0.35, isi=0.82, petak=4, dasar=None, rata=0.0):
        """Gumpalan daun: kartu daun menghadap ke luar bola-bola (x, y, z, rx, ry, rz)."""
        G = np.asarray(gumpal, float)
        if G.shape[1] == 4:
            G = np.hstack([G[:, :3], G[:, 3:], G[:, 3:], G[:, 3:]])
        if not self.rinci:
            banyak, ukuran = max(6, int(banyak * 0.3)), ukuran * 1.75
        bobot = G[:, 3] * G[:, 4]
        bobot /= bobot.sum()
        zmin, zmax = (G[:, 2] - G[:, 5]).min(), (G[:, 2] + G[:, 5]).max()
        if dasar is None:
            dasar = 0.0
        V, N, U, C, F, Gy = [], [], [], [], [], []
        w1, w2 = hexa(warna), hexa(warna2)
        gf = goyang or (lambda q: 0.05 * max(0.0, q[2] - dasar) + 0.05)
        for g, b in zip(G, bobot):
            m = max(3, int(round(banyak * b)))
            i = np.arange(m) + 0.5
            ph = np.arccos(1 - 2 * i / m * (1 - rata * 0.5))
            th = math.pi * (1 + 5 ** 0.5) * i
            D = np.stack([np.cos(th) * np.sin(ph), np.sin(th) * np.sin(ph), np.cos(ph)], 1)
            D = satuan(D + (self.acak.random((m, 3)) - 0.5) * 0.4)
            for d in D:
                f = isi + self.acak.random() * (1.06 - isi)
                q = g[:3] + d * g[3:] * f
                nd = satuan(d / g[3:] * g[3:].mean())
                x = np.cross(nd, (0, 0, 1.0))
                x = satuan(x + 1e-4)
                y = np.cross(x, nd)
                a = self.acak.random() * 2 * math.pi
                x, y = x * math.cos(a) + y * math.sin(a), y * math.cos(a) - x * math.sin(a)
                miring = satuan(nd + (self.acak.random(3) - 0.5) * 1.1)
                x = satuan(x - miring * np.dot(x, miring))
                y = np.cross(miring, x)
                s = ukuran * (0.75 + self.acak.random() * 0.5)
                k = len(V)
                V += [q - x * s / 2 - y * s / 2, q + x * s / 2 - y * s / 2, q + x * s / 2 + y * s / 2, q - x * s / 2 + y * s / 2]
                n = satuan(nd * (1 - tegak) + np.array([0, 0, tegak]))
                N += [n] * 4
                t = self.acak.integers(petak)
                ox, oy = (t % 2) * 0.5, (t // 2) * 0.5
                U += [(ox, oy), (ox + 0.5, oy), (ox + 0.5, oy + 0.5), (ox, oy + 0.5)]
                tz = np.clip((q[2] - zmin) / max(0.1, zmax - zmin), 0, 1)
                atas = np.clip(0.5 + 0.5 * d[2], 0, 1)
                c = (w1 * (1 - tz) + w2 * tz) * (0.62 + 0.5 * atas) * (0.9 + self.acak.random() * 0.2)
                C += [c] * 4
                h = gf(q)
                Gy += [h, h * 1.25, h * 1.35, h * 1.1]
                F += [(k, k + 1, k + 2, k + 3)]
        self.tambah2sisi(bahan, V, N, F, np.clip(C, 0, 1), U, Gy)

    def tambah2sisi(self, bahan, V, N, F, C, U, G):
        """Kartu tipis: putaran sisi dibiarkan apa adanya (bahan digambar dua sisi)."""
        V, N = np.asarray(V, float), np.asarray(N, float)
        T = self.M[-1]
        A = T[:3, :3]
        tri = []
        for f in F:
            tri += [(f[0], f[i], f[i + 1]) for i in range(1, len(f) - 1)]
        C = np.asarray(hexa(C) if isinstance(C, str) else C, float)
        if C.ndim == 1:
            C = np.repeat(C[None, :3], len(V), 0)
        self.kini.tambah(bahan, V @ A.T + T[:3, 3] - self.kini.pusat, satuan(N @ np.linalg.inv(A)), C, U, np.broadcast_to(np.asarray(G, float), len(V)).copy(), np.array(tri, np.int64))

    # ---------- batu pahat dan kristal ----------
    def batu(self, p, u, warna='#9a948c', warna2=None, bahan='Batu', benih=0, r=(0, 0, 0), potong=9, halus=0):
        """Bongkah batu: bola dipotong bidang acak sehingga bersisi tegas. warna2 = lumut di sisi atas."""
        import bmesh
        ac = np.random.default_rng(benih + 17)
        bm = bmesh.new()
        bmesh.ops.create_icosphere(bm, subdivisions=2 if self.rinci else 1, radius=1.0)
        for _ in range(potong):
            n = satuan(ac.normal(size=3) * (1, 1, 0.75))
            h = 0.62 + ac.random() * 0.26
            for v in bm.verts:
                q = np.array(v.co)
                s = np.dot(q, n) - h
                if s > 0:
                    v.co = q - n * s
        V = np.array([v.co for v in bm.verts]) * np.asarray(u, float) / 2
        bm.verts.index_update()
        F = [tuple(v.index for v in f.verts) for f in bm.faces]
        bm.free()
        self.sudutan(V, F, bahan, warna, warna2, matriks(p, r))

    def sudutan(self, V, F, bahan, warna, warna2=None, M=None, batas=32, ragam=0.06):
        """Mesh bebas dengan normal yang dipisah pada sudut tajam."""
        V = np.asarray(V, float)
        F = np.asarray(F)
        n = np.cross(V[F[:, 1]] - V[F[:, 0]], V[F[:, 2]] - V[F[:, 0]])
        luas = np.linalg.norm(n, axis=1)
        fn = n / np.maximum(luas, 1e-9)[:, None]
        tetangga = {}
        for i, f in enumerate(F):
            for v in f:
                tetangga.setdefault(v, []).append(i)
        cb = math.cos(math.radians(batas))
        VV, NN, FF = [], [], []
        for i, f in enumerate(F):
            k = len(VV)
            for v in f:
                s = sum(fn[j] * luas[j] for j in tetangga[v] if np.dot(fn[j], fn[i]) > cb)
                VV.append(V[v])
                NN.append(satuan(np.asarray(s, float)))
            FF.append((k, k + 1, k + 2))
        VV, NN = np.array(VV), np.array(NN)
        w = np.repeat(self.ragam(warna, ragam)[None], len(VV), 0)
        A = np.eye(3) if M is None else M[:3, :3]
        if warna2 is not None:
            t = np.clip(((NN @ A.T)[:, 2] - 0.55) / 0.3, 0, 1)[:, None]
            w = w * (1 - t) + hexa(warna2) * t
        U = np.where(np.abs(NN[:, 2:]) > 0.7, VV[:, :2], np.stack([VV[:, 0] + VV[:, 1], VV[:, 2]], 1))
        self.tambah(bahan, VV, NN, FF, w, U, 0.0, M)

    def kristal(self, p, r, t, r_=(0, 0, 0), warna='#6fe3ff', bahan='Kristal', n=6, warna2='#ffffff'):
        self.bubut(p, [(r * 0.7, 0), (r, t * 0.22), (r * 0.82, t * 0.72), (0.0, t)], bahan, warna, n, r_, segi=True, warna2=warna2)

    # ---------- kain ----------
    def kain(self, S, nu, nv, warna, bobot, bahan='Kain', tepi=None, lebar_tepi=0.12):
        """S(u, v) -> titik; bobot(u, v) -> goyang angin (0 = terikat)."""
        if not self.rinci:
            nu, nv = max(2, nu // 2), max(2, nv // 2)
        u = np.linspace(0, 1, nu + 1)
        v = np.linspace(0, 1, nv + 1)
        if tepi is not None and self.rinci:
            u = np.unique(np.concatenate([u, [lebar_tepi, 1 - lebar_tepi]]))
        uu, vv = np.meshgrid(u, v)
        P = np.array([[S(a, b) for a in u] for b in v], float)
        du, dv = np.gradient(P, axis=1), np.gradient(P, axis=0)
        N = satuan(np.cross(du, dv)).reshape(-1, 3)
        c = np.repeat(hexa(warna)[None], uu.size, 0)
        if tepi is not None:
            c = np.where(((uu < lebar_tepi * 1.01) | (uu > 1 - lebar_tepi * 1.01)).reshape(-1, 1), hexa(tepi), c)
        w = len(u)
        F = [(i * w + j, i * w + j + 1, (i + 1) * w + j + 1, (i + 1) * w + j) for i in range(len(v) - 1) for j in range(w - 1)]
        G = np.array([bobot(a, b) for a, b in zip(uu.ravel(), vv.ravel())])
        self.tambah2sisi(bahan, P.reshape(-1, 3), N, F, c, np.stack([uu.ravel(), vv.ravel()], 1), G)
