"""Daftar tokoh: ukuran, wajah, rambut, dan pakaian. Dibaca tokoh.py (Blender) dan wajah.py (PIL)."""
KULIT_TERANG, KULIT_SAWO, KULIT_GELAP, KULIT_PUCAT = '#ffdcc6', '#eab890', '#b87a56', '#f3e2e6'


def W(mata='bulat', iris='#6b4226', **k):
    return dict(mata=mata, iris=iris, **k)


def R(gaya, warna, terang=None, **k):
    return dict(gaya=gaya, warna=warna, terang=terang or warna, **k)


DEWASA = dict(kaki=1.06, badan=1.02)
TOKOH = {
    'Pemain': dict(jenis='L', kulit=KULIT_TERANG, wajah=W('bulat', '#3f7fe0', bulu='#2b1a17', tebal_alis=1.05), rambut=R('jabrik', '#7a4a2c', '#b87a48')),
    # -- Sahabat dan tokoh misi
    'Oliver': dict(jenis='L', kulit=KULIT_TERANG, badan=dict(leher=-0.014, rahang=0.10, kaki=1.02, badan=1.03, lebar=1.06, perut=0.25), wajah=W('tua', '#5a86b8', bulu='#6a5a58', alis='#e9e6e6', tua=1, tebal_alis=1.5), rambut=R('uban', '#e4e2e4', '#ffffff')),
    'Selin': dict(jenis='P', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=1.03), wajah=W('lembut', '#8a4a2a', bulu='#2b1714', bibir='#c65a50'), rambut=R('sanggul', '#5a3222', '#9a5f3c')),
    'Doran': dict(jenis='L', kulit=KULIT_TERANG, badan=dict(leher=-0.014, rahang=0.22, kaki=1.10, badan=1.06, lebar=1.16, bahu=1.10, tebal_lengan=1.16), wajah=W('gagah', '#7a5230', tebal_alis=1.3), rambut=R('cepak', '#4a2f20', '#7a5236')),
    'Isolde': dict(jenis='P', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=1.02), wajah=W('lembut', '#7a4a28', bulu='#241512'), rambut=R('tudung', '#4a2c20', '#7a4c34')),
    'Corvin': dict(jenis='L', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=1.05), wajah=W('bulat', '#5a3a28'), rambut=R('acak', '#33241f', '#5e4436')),
    'Thessaly': dict(jenis='P', kulit=KULIT_SAWO, badan=dict(leher=-0.014, kaki=1.04, lebar=1.06, tebal_lengan=1.06, pinggang=0.96), wajah=W('tajam', '#6b4020', bulu='#241310', tebal_alis=1.1), rambut=R('sanggul_atas', '#4a2a1e', '#7c4a32')),
    'Kondektur': dict(jenis='P', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=1.05), wajah=W('lembut', '#2f8a86', bulu='#3a1a12'), rambut=R('sanggul_topi', '#a8482a', '#dc7a48')),
    'Insinyur': dict(jenis='L', kulit=KULIT_TERANG, badan=dict(leher=-0.014, rahang=0.18, kaki=1.05, lebar=1.10, tebal_lengan=1.10), wajah=W('gagah', '#7a5a2c', tebal_alis=1.2), rambut=R('jabrik_goggle', '#5e3b26', '#94643c')),
    'PenjagaSurya': dict(jenis='P', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=1.08), wajah=W('lembut', '#d8962c', bulu='#6a4420'), rambut=R('kepang', '#e2b456', '#ffe49a')),
    'Kesatria': dict(jenis='L', kulit=KULIT_PUCAT, badan=dict(leher=-0.014, rahang=0.10, kaki=1.08, lebar=1.08, bahu=1.05), wajah=W('gagah', '#8a72c8', bulu='#4a4258', alis='#b8b4c4'), rambut=R('panjang_sedang', '#d4d2de', '#ffffff')),
    'Pertapa': dict(jenis='L', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=0.98, lebar=0.98), wajah=W('tua', '#7a6a8a', bulu='#6a5a60', alis='#e6e2e6', tua=1, tebal_alis=1.6), rambut=R('tudung_tua', '#dcd8de', '#ffffff')),
    'Pemimpi': dict(jenis='L', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=0.86, badan=0.90, lebar=0.92), wajah=W('anak', '#7a4a24'), rambut=R('jabrik', '#6e4228', '#a86e42')),
    'Dirigen': dict(jenis='P', kulit=KULIT_PUCAT, badan=dict(leher=-0.014, kaki=1.08), wajah=W('lembut', '#4a6ce0', bulu='#1c2450', bibir='#c86a78'), rambut=R('terurai', '#2a3f8a', '#6a8ae0')),
    'Penyanyi_0': dict(jenis='P', kulit='#e6dcff', badan=dict(leher=-0.014), wajah=W('lembut', '#8a78e8', bulu='#5a48a8'), rambut=R('sanggul', '#b4a2f4', '#e2d8ff'), busana='penyanyi'),
    'Penyanyi_1': dict(jenis='L', kulit='#d2c4fa', badan=dict(leher=-0.014), wajah=W('bulat', '#8a78e8', bulu='#5a48a8'), rambut=R('keriting', '#8e7ce0', '#b8a8f4'), busana='penyanyi'),
    'Penyanyi_2': dict(jenis='P', kulit='#e6dcff', badan=dict(leher=-0.014), wajah=W('lembut', '#8a78e8', bulu='#5a48a8', tua=1), rambut=R('sanggul_atas', '#cabcf8', '#f0eaff'), busana='penyanyi'),
    # -- Warga
    'Petani': dict(jenis='L', kulit=KULIT_SAWO, badan=dict(leher=-0.014, rahang=0.20, kaki=1.05, lebar=1.08), wajah=W('gagah', '#6b4226', tebal_alis=1.2), rambut=R('topi', '#4e3020', '#80543a')),
    'Anak': dict(jenis='P', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=0.66, badan=0.76, lebar=0.86, dada=0.0, pinggul=0.98, pinggang=0.98, lengan=0.80, kepala=0.98), wajah=W('anak', '#a8602c', bulu='#4a2614'), rambut=R('ekor_dua', '#b8682e', '#e89a54')),
    'ArchivistBram': dict(jenis='L', kulit=KULIT_TERANG, badan=dict(leher=-0.014, rahang=0.10, kaki=1.10, badan=1.03, lebar=0.98), wajah=W('tua', '#6a6a78', alis='#6a625e', tua=1, tebal_alis=1.1), rambut=R('klimis', '#77706e', '#b8b2ae')),
    'BakerRina': dict(jenis='P', kulit=KULIT_TERANG, badan=dict(leher=-0.014, rahang=0.24, kaki=0.92, badan=0.98, lebar=1.24, pinggang=1.16, perut=0.55, pinggul=1.10, tebal_lengan=1.20), wajah=W('lembut', '#7a4a24', bibir='#d8705e'), rambut=R('sanggul_topi', '#8a5630', '#bc8450')),
    'Clara': dict(jenis='P', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=0.98), wajah=W('lembut', '#4a7a58', bulu='#2a1810'), rambut=R('bob', '#54352a', '#8a5c46')),
    'ConductorBima': dict(jenis='L', kulit='#c98d64', badan=dict(leher=-0.014, rahang=0.20, kaki=0.98, badan=1.0, lebar=1.16, tebal_lengan=1.10), wajah=W('gagah', '#4a3020', alis='#241a18', tebal_alis=1.7), rambut=R('topi', '#2a1f1e', '#4a3a36')),
    'GardenerMaya': dict(jenis='P', kulit='#f2c8a2', badan=dict(leher=-0.014, kaki=0.98), wajah=W('bulat', '#5a8a3c', bulu='#2e1c14'), rambut=R('bob', '#5e3a26', '#946042')),
    'MasterHendra': dict(jenis='L', kulit=KULIT_SAWO, badan=dict(leher=-0.014, rahang=0.24, kaki=0.88, badan=1.0, lebar=1.26, perut=0.62, pinggang=1.10, tebal_lengan=1.26), wajah=W('tua', '#6a5236', alis='#e2dedc', tua=1, tebal_alis=1.6), rambut=R('botak', '#dcd8d6', '#ffffff')),
    'Robo': dict(jenis='L', kulit='#f4efe2', badan=dict(leher=-0.014, kaki=0.92, badan=0.96), wajah=W('bulat', '#38e0e8'), rambut=R(None, '#f4efe2')),
    # -- Boss dunia
    'Lyra': dict(jenis='P', kulit=KULIT_TERANG, badan=dict(leher=-0.014, kaki=1.20, badan=1.06), wajah=W('tajam', '#2fae72', bulu='#4a1a12', bibir='#c8443c', tebal_alis=0.95), rambut=R('ratu', '#c23a20', '#ff8a4a')),
    'Malakor': dict(jenis='L', kulit='#e8b8a0', badan=dict(leher=-0.014, rahang=0.16, kaki=1.20, badan=1.10, lebar=1.16, bahu=1.12), wajah=W('gagah', '#ff3a24', bulu='#3a1414', alis='#e8e2e0', tua=1, tebal_alis=1.8, miring_alis=-0.016), rambut=R('tudung_tua', '#e4dedc', '#ffffff')),
    'Paradox': dict(jenis='L', kulit='#2a1c48', badan=dict(leher=-0.014, kaki=1.20, badan=1.08, lebar=1.06, bahu=1.08), wajah=W('tajam', '#b060ff'), rambut=R(None, '#1c1232')),
    'Vega': dict(jenis='P', kulit=KULIT_PUCAT, badan=dict(leher=-0.014, kaki=1.20, badan=1.06), wajah=W('lembut', '#38b8f4', bulu='#4a5c8a', alis='#a8b6d4', bibir='#d890a8'), rambut=R('ratu', '#c6d2ee', '#ffffff')),
}
