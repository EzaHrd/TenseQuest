using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Pemutar audio nyata (Unity). Presenter hanya memberi perintah lewat antarmuka ini.
    public interface IAudioView
    {
        void PutarSfx(JenisSfx sfx);

        void PutarMusik(JenisMusik musik, float durasiCrossfade);

        void TerapkanVolume(KelompokAudio kelompok, float desibel);

        // Musik direndahkan (ducking) saat panel terbuka.
        void AturDucking(bool aktif);

        void Simpan(string teks);

        string Baca();
    }
}
