"""Perakit bentuk 3D untuk Tense Quest. Semua titik disimpan sebagai array numpy, lalu diubah menjadi mesh Blender.

Sumbu: Z ke atas, tokoh menghadap -Y, kiri tokoh = +X. Satuan meter.
Setiap titik membawa: warna (sRGB + alfa = bagian kostum), uv wajah, kelas bahan, dan bobot tulang.
"""
import math
import numpy as np

KAIN, KULIT, RAMBUT, LOGAM, NYALA = 0.1, 0.3, 0.5, 0.7, 0.9


def hexa(h, a=0.0):
    h = h.lstrip('#')
    return np.array([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)] + [a])


def campur(a, b, t):
    return np.asarray(a) * (1 - t) + np.asarray(b) * t


def halus(a, b, x):
    t = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def pchip(X, Y, x):
    """Interpolasi halus tanpa melewati nilai kendali (Fritsch-Carlson)."""
    X, Y, x = np.asarray(X, float), np.asarray(Y, float), np.asarray(x, float)
    satu = Y.ndim == 1
    if satu:
        Y = Y[:, None]
    if len(X) == 2:
        t = ((x - X[0]) / (X[1] - X[0]))[..., None]
        r = Y[0] * (1 - t) + Y[1] * t
        return r[..., 0] if satu else r
    h = np.diff(X)[:, None]
    d = np.diff(Y, axis=0) / h
    m = np.zeros_like(Y)
    w1, w2 = 2 * h[1:] + h[:-1], h[1:] + 2 * h[:-1]
    sama = d[1:] * d[:-1] > 0
    with np.errstate(divide='ignore', invalid='ignore'):
        m[1:-1] = np.where(sama, (w1 + w2) / (w1 / d[:-1] + w2 / d[1:]), 0)
    m[0], m[-1] = d[0], d[-1]
    i = np.clip(np.searchsorted(X, x, side='right') - 1, 0, len(X) - 2)
    hh = h[i, 0]
    t = np.clip((x - X[i]) / hh, 0, 1)[..., None]
    hh = hh[..., None]
    r = ((1 + 2 * t) * (1 - t) ** 2 * Y[i] + t * (1 - t) ** 2 * hh * m[i] + t * t * (3 - 2 * t) * Y[i + 1] + t * t * (t - 1) * hh * m[i + 1])
    return r[..., 0] if satu else r


def catmull(P, n):
    """Kurva mulus melewati semua titik kendali, n sampel."""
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


def satuan(v):
    v = np.asarray(v, float)
    return v / np.maximum(np.linalg.norm(v, axis=-1, keepdims=True), 1e-9)


class Rakit:
    def __init__(self):
        self.V, self.F, self.C, self.U, self.K, self.W, self.N = [], [], [], [], [], [], {}
        self.tulang = {}   # nama -> (induk, pangkal, ujung)
        self.n = 0

    # -- dasar -----------------------------------------------------------------
    def tambah(self, V, F, warna, kelas, bobot, uv=None, sepanjang=None):
        V = np.asarray(V, float)
        m = len(V)
        C = np.asarray(warna, float)
        if C.ndim == 1:
            C = np.repeat(C[None], m, 0)
        if C.shape[1] == 3:
            C = np.hstack([C, np.zeros((m, 1))])
        self.V.append(V)
        self.C.append(C)
        self.U.append(np.full((m, 2), -1.0) if uv is None else np.asarray(uv, float))
        s = np.zeros(m) if sepanjang is None else np.asarray(sepanjang, float)
        self.K.append(np.stack([np.full(m, kelas) if np.isscalar(kelas) else np.asarray(kelas, float), s], 1))
        if callable(bobot):
            self.W += [bobot(p) for p in V]
        elif isinstance(bobot, dict):
            self.W += [bobot] * m
        elif isinstance(bobot, str):
            self.W += [{bobot: 1.0}] * m
        else:
            self.W += list(bobot)
        a = self.n
        self.F += [tuple(int(i) + a for i in f) for f in F]
        self.n += m
        return a, self.n

    def kisi(self, G, tutup_u=False, balik=False):
        """Sisi-sisi kisi [baris, kolom]."""
        r, c = G
        F = []
        for i in range(r - 1):
            for j in range(c if tutup_u else c - 1):
                k = (j + 1) % c
                f = (i * c + j, i * c + k, (i + 1) * c + k, (i + 1) * c + j)
                F.append(f[::-1] if balik else f)
        return F

    # -- tabung mengikuti jalur --------------------------------------------------
    def tabung(self, P, R, warna, kelas=KAIN, bobot='Hips', n=12, atas=(0, 0, 1), sampel=None, tumpul=(True, True), pangkat=2.0, halus_=True, uv=None):
        """P: titik jalur; R: (a, b) tiap titik kendali (a = samping, b = searah 'atas')."""
        P = np.asarray(P, float)
        if isinstance(R, tuple) and len(R) == 2 and np.isscalar(R[0]) and len(P) != 2:
            R = [R]
        R = np.asarray(R, float)
        if R.ndim == 0:
            R = np.full((1, 2), float(R))
        if R.ndim == 1:
            R = np.stack([R, R], 1)
        W = warna if isinstance(warna, (list, tuple)) and not np.isscalar(warna[0]) else None
        if sampel and sampel != len(P):
            s = np.linspace(0, len(P) - 1, sampel)
            if len(R) == len(P):
                R = pchip(np.arange(len(P)), R, s)
            P = catmull(P, sampel)
        if len(R) != len(P):
            R = np.repeat(R[:1], len(P), 0) if len(R) == 1 else pchip(np.linspace(0, 1, len(R)), R, np.linspace(0, 1, len(P)))
        if W is not None:
            W = pchip(np.linspace(0, 1, len(W)), np.asarray([np.append(w, 0)[:4] if len(w) == 3 else w for w in W], float), np.linspace(0, 1, len(P)))
        T = satuan(np.gradient(P, axis=0))
        U = np.zeros_like(P)
        u = np.asarray(atas, float)
        for i, t in enumerate(T):
            u = u - t * np.dot(u, t)
            if np.linalg.norm(u) < 1e-5:
                u = np.cross(t, (1, 0, 0))
            u = satuan(u)
            U[i] = u
        S = np.cross(T, U)
        th = np.linspace(0, 2 * math.pi, n, endpoint=False)
        ca, sa = np.cos(th), np.sin(th)
        ca = np.sign(ca) * np.abs(ca) ** (2 / pangkat)
        sa = np.sign(sa) * np.abs(sa) ** (2 / pangkat)
        V = (P[:, None] + S[:, None] * (ca[None, :, None] * R[:, None, :1]) + U[:, None] * (sa[None, :, None] * R[:, None, 1:])).reshape(-1, 3)
        m = len(P)
        F = self.kisi((m, n), True, False)
        s = np.repeat(np.linspace(0, 1, m), n)
        C = np.repeat(np.asarray(W), n, 0) if W is not None else np.asarray(warna, float)
        # tutup ujung membulat
        V = list(V)
        s = list(s)
        C = np.repeat(C[None], m * n, 0) if C.ndim == 1 else C
        C = list(C)
        for sisi in (0, 1):
            if not tumpul[sisi]:
                continue
            i = 0 if sisi == 0 else m - 1
            arah = -T[0] if sisi == 0 else T[-1]
            pusat = P[i] + arah * min(R[i]) * (0.35 if tumpul[sisi] is True else tumpul[sisi])
            k = len(V)
            V.append(pusat)
            s.append(float(sisi))
            C.append(C[i * n])
            for j in range(n):
                a, b = i * n + j, i * n + (j + 1) % n
                F.append((b, a, k) if sisi == 0 else (a, b, k))
        return self.tambah(V, F, np.array(C), kelas, bobot, None, s)

    # -- selubung (kain mengelilingi sumbu Z) --------------------------------------
    def selubung(self, baris, az0, az1, warna, kelas=KAIN, bobot='Hips', nu=24, nv=16, tebal=0.006, tepi=None, lebar_tepi=0.012, sisi_tepi='lrb', lipat=0.0,
                 n_lipat=9, fase=0.0, dalam=None, alfa=0.0, penuh=False):
        """baris: (z, rx, ry, cy). az diukur dari depan (-Y), positif ke +X. az0/az1 boleh berupa daftar per baris."""
        B = np.asarray(baris, float)
        if B.shape[1] == 3:
            B = np.hstack([B, np.zeros((len(B), 1))])
        k = np.arange(len(B))
        v = np.linspace(0, len(B) - 1, nv)
        if tepi is not None and 'b' in sisi_tepi or tepi is not None and 't' in sisi_tepi:
            tinggi = abs(B[0, 0] - B[-1, 0]) + 1e-6
            e = lebar_tepi / tinggi * (len(B) - 1)
            tambahan = ([len(B) - 1 - e, len(B) - 1 - e * 1.02] if 'b' in sisi_tepi else []) + ([e, e * 1.02] if 't' in sisi_tepi else [])
            v = np.unique(np.concatenate([v, tambahan]))
        Q = pchip(k, B, v)
        a0 = pchip(k, np.broadcast_to(np.radians(az0), len(B)).astype(float), v)
        a1 = pchip(k, np.broadcast_to(np.radians(az1), len(B)).astype(float), v)
        u = np.linspace(0, 1, nu)
        if tepi is not None and not penuh and ('l' in sisi_tepi or 'r' in sisi_tepi):
            e = lebar_tepi / max(1e-4, (np.mean(Q[:, 1]) * np.mean(np.abs(a1 - a0))))
            u = np.unique(np.concatenate([u, [e, e * 1.03] if 'l' in sisi_tepi else [], [1 - e, 1 - e * 1.03] if 'r' in sisi_tepi else []]))
        nu, nv = len(u), len(v)
        if penuh:
            u = np.linspace(0, 1, nu, endpoint=False)
        az = a0[:, None] + (a1 - a0)[:, None] * u[None]
        turun = np.linspace(0, 1, nv)[:, None]
        g = 1 + lipat * turun * np.cos(az * n_lipat + fase)
        X = Q[:, 1:2] * np.sin(az) * g
        Y = Q[:, 3:4] - Q[:, 2:3] * np.cos(az) * g
        Z = np.repeat(Q[:, :1], nu, 1)
        L = np.stack([X, Y, Z], -1)
        du = np.gradient(L, axis=1)
        if penuh:
            du = (np.roll(L, -1, 1) - np.roll(L, 1, 1)) / 2
        dv = np.gradient(L, axis=0)
        N = satuan(np.cross(du, -dv))
        ar = np.stack([np.sin(az), -np.cos(az), np.zeros_like(az)], -1)
        N = np.where((N * ar).sum(-1, keepdims=True) < 0, -N, N)
        turun_z = B[0, 0] > B[-1, 0]
        D = L - N * tebal
        w = np.asarray(warna, float)
        w = np.append(w[:3], alfa if len(w) == 3 else w[3])
        C = np.repeat(np.repeat(w[None, None], nv, 0), nu, 1)
        if tepi is not None:
            t = np.append(np.asarray(tepi, float)[:3], 0)
            jarak = np.abs(Q[:, 0] - Q[-1, 0])
            if 'b' in sisi_tepi:
                C[jarak <= lebar_tepi * 1.001] = t
            if 't' in sisi_tepi:
                C[np.abs(Q[:, 0] - Q[0, 0]) <= lebar_tepi * 1.001] = t
            if not penuh:
                e = lebar_tepi / max(1e-4, (np.mean(Q[:, 1]) * np.mean(np.abs(a1 - a0))))
                if 'l' in sisi_tepi:
                    C[:, u <= e * 1.001] = t
                if 'r' in sisi_tepi:
                    C[:, u >= 1 - e * 1.001] = t
        Cd = C.copy()
        Cd[..., :3] = C[..., :3] * 0.72 if dalam is None else np.asarray(dalam)[:3]
        if dalam is not None:
            Cd[..., 3] = 0
        V = np.concatenate([L.reshape(-1, 3), D.reshape(-1, 3)])
        CC = np.concatenate([C.reshape(-1, 4), Cd.reshape(-1, 4)])
        m = nv * nu
        F = self.kisi((nv, nu), penuh, turun_z) + [tuple(i + m for i in f) for f in self.kisi((nv, nu), penuh, not turun_z)]

        def sabuk(ids, b):
            for a, c in zip(ids[:-1], ids[1:]):
                f = (a, c, c + m, a + m)
                F.append(f[::-1] if b else f)
        atas = [j for j in range(nu)] + ([0] if penuh else [])
        bawah = [(nv - 1) * nu + j for j in range(nu)] + ([(nv - 1) * nu] if penuh else [])
        sabuk(atas, not turun_z)
        sabuk(bawah, turun_z)
        if not penuh:
            sabuk([i * nu for i in range(nv)], turun_z)
            sabuk([i * nu + nu - 1 for i in range(nv)], not turun_z)
        sepanjang = np.concatenate([np.repeat(turun[:, 0], nu)] * 2)
        return self.tambah(V, F, CC, kelas, bobot, None, sepanjang)

    def bola(self, pusat, r, warna, kelas=KAIN, bobot='Hips', n=14, m=9, putar=None, potong=(0, 1)):
        r = np.broadcast_to(np.asarray(r, float), 3)
        V, F = [], []
        ph = np.linspace(math.pi * potong[0], math.pi * potong[1], m)
        for p in ph:
            for j in range(n):
                t = 2 * math.pi * j / n
                V.append((math.sin(p) * math.cos(t), math.sin(p) * math.sin(t), math.cos(p)))
        V = np.array(V) * r
        if putar is not None:
            V = V @ np.asarray(putar).T
        F = self.kisi((m, n), True, True)
        return self.tambah(V + np.asarray(pusat, float), F, warna, kelas, bobot)

    def kotak(self, pusat, ukuran, warna, kelas=KAIN, bobot='Hips', bevel=0.15, putar=None):
        """Kotak bersudut tumpul."""
        s = np.asarray(ukuran, float) / 2
        b = min(s) * bevel * 2
        V, F = [], []
        idx = {}
        for sx in (-1, 1):
            for sy in (-1, 1):
                for sz in (-1, 1):
                    for a in range(3):
                        q = np.array([sx, sy, sz]) * (s - b)
                        q[a] += (sx, sy, sz)[a] * b
                        idx[(sx, sy, sz, a)] = len(V)
                        V.append(q)
        for a in range(3):
            o = [(1, 2), (2, 0), (0, 1)][a]
            for d in (-1, 1):
                q = []
                for p1, p2 in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                    c = [0, 0, 0]
                    c[a], c[o[0]], c[o[1]] = d, p1, p2
                    q.append(idx[(*c, a)])
                F.append(tuple(q if d > 0 else q[::-1]))
        for a in range(3):  # rusuk
            o = [i for i in range(3) if i != a]
            for d1 in (-1, 1):
                for d2 in (-1, 1):
                    c0, c1 = [0, 0, 0], [0, 0, 0]
                    c0[a], c1[a] = -1, 1
                    c0[o[0]] = c1[o[0]] = d1
                    c0[o[1]] = c1[o[1]] = d2
                    F.append((idx[(*c0, o[0])], idx[(*c1, o[0])], idx[(*c1, o[1])], idx[(*c0, o[1])]))
        for sx in (-1, 1):
            for sy in (-1, 1):
                for sz in (-1, 1):
                    F.append(tuple(idx[(sx, sy, sz, a)] for a in range(3)))
        V = np.array(V)
        F2 = []
        for f in F:  # arahkan semua sisi ke luar
            p = V[list(f)]
            nn = np.cross(p[1] - p[0], p[2] - p[0])
            F2.append(f if np.dot(nn, p.mean(0)) > 0 else f[::-1])
        if putar is not None:
            V = V @ np.asarray(putar).T
        return self.tambah(V + np.asarray(pusat, float), F2, warna, kelas, bobot)

    def cermin(self, a0, tukar=True):
        """Menyalin titik mulai a0 ke sisi seberang (x -> -x), nama tulang Left <-> Right."""
        V, C, U, K = np.concatenate(self.V)[a0:], np.concatenate(self.C)[a0:], np.concatenate(self.U)[a0:], np.concatenate(self.K)[a0:]
        F = [tuple(i - a0 for i in f)[::-1] for f in self.F if min(f) >= a0]
        g = lambda s: s.replace('Left', '#').replace('Right', 'Left').replace('#', 'Right')
        W = [{g(k): v for k, v in w.items()} for w in self.W[a0:]]
        U = U.copy()
        self.V.append(V * [-1, 1, 1]); self.C.append(C); self.U.append(U); self.K.append(K); self.W += W
        self.F += [tuple(i + self.n for i in f) for f in F]
        self.n += len(V)

    def putar_bagian(self, a0, R, pusat, a1=None):
        """Memutar titik a0..a1 di sekitar pusat."""
        V = np.concatenate(self.V)
        a1 = len(V) if a1 is None else a1
        V[a0:a1] = (V[a0:a1] - pusat) @ np.asarray(R).T + pusat
        self.V = [V]


def rot(x=0, y=0, z=0):
    x, y, z = map(math.radians, (x, y, z))
    X = np.array([[1, 0, 0], [0, math.cos(x), -math.sin(x)], [0, math.sin(x), math.cos(x)]])
    Y = np.array([[math.cos(y), 0, math.sin(y)], [0, 1, 0], [-math.sin(y), 0, math.cos(y)]])
    Z = np.array([[math.cos(z), -math.sin(z), 0], [math.sin(z), math.cos(z), 0], [0, 0, 1]])
    return Z @ Y @ X
