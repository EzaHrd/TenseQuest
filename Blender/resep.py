"""Daftar semua resep benda dunia."""
import resep_kini
SEMUA = {}
SEMUA.update(resep_kini.SEMUA)
for _m in ('resep_lama', 'resep_depan', 'resep_hilang', 'resep_objek', 'resep_lepas'):
    try:
        SEMUA.update(__import__(_m).SEMUA)
    except ModuleNotFoundError:
        pass
MELAYANG = {'Bangunan/Lost_Pulau', 'Prop/Lost_Jembatan'} | {'Objek/' + n for n in ('MukaJam', 'JarumJam', 'JarumMenit', 'Roda', 'Lonceng', 'Lentera', 'Pecahan', 'KristalKata', 'Kristal', 'Meteor', 'Surat')} | {'Studio/Pulau_' + n for n in ('kini', 'lama', 'depan', 'hilang')} | {'Studio/Tebing'}
