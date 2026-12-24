"""Daftar tokoh: ukuran, wajah, rambut, dan pakaian. Dibaca tokoh.py (Blender) dan wajah.py (PIL)."""
KULIT_TERANG, KULIT_SAWO, KULIT_GELAP = '#ffdcc6', '#eab890', '#b87a56'

TOKOH = {
    'Pemain': dict(tinggi=1.0, jenis='L', kulit=KULIT_TERANG,
                   wajah=dict(mata='bulat', iris='#3f7fe0', bulu='#2b1a17', tebal_alis=1.05),
                   rambut=dict(gaya='jabrik', warna='#7a4a2c', terang='#b87a48')),
}
