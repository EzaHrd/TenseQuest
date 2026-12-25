using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TenseQuest.Model
{
    // Kelompok suara yang volumenya bisa diatur terpisah (sesuai group pada AudioMixer).
    public enum KelompokAudio
    {
        Master,
        Musik,
        Sfx,
        Ui,
        Ambience,
        Bicara
    }

    // Efek suara yang dipakai game. Nama enum = nama file di Resources/Audio/Sfx.
    public enum JenisSfx
    {
        Langkah,
        Interaksi,
        PanelBuka,
        PanelTutup,
        KlikTombol,
        JawabanBenar,
        JawabanSalah,
        Bantuan,
        ZonaPulih,
        CodexTerbuka,
        RuneKlik,
        MantraCast,
        Combo,
        BossHit,
        OliverSelamat,
        NaikRank,
        Menang,
        ComboGreat,
        ComboPerfect,
        Gembok,
        GlitchAcak,
        RetakanMemudar,
        StabilityNaik,
        KristalDidapat,
        ChronosMenyatu,
        ResetCepat,
        Mekar,
        Teleport,
        PecahanWaktu,
        PerisaiRetak,
        BossSerang,
        Lonceng,
        Air,
        Benturan,
        Kosmetik,
        LangkahRumput,
        LangkahPasir,
        LangkahKayu,
        LangkahAir,
        BenturKayu,
        BenturLogam,
        BenturBatu,
        BenturLembut,
        MantraKena,
        LendirSadar,
        LendirLompat,
        LendirSakit,
        NgengatSadar,
        NgengatTembak,
        NgengatSakit,
        WekerSadar,
        WekerDering,
        WekerSakit,
        MakhlukPulih,
        Gagak,
        Kucing,
        RoboAnjing,
        LyraSerang,
        MalakorSerang,
        VegaSerang,
        ParadoxSerang,
        BossGeram,
        Tebas,
        TebasKuat,
        PedangKena,
        IsiDaya,
        LedakDaya,
        LaserTembak,
        BatuHantam,
        JarumTancap,
        LubangHitam,
        BossLenyap,
        GantiSenjata
    }

    // Musik latar. Nama enum = nama file di Resources/Audio/Musik.
    public enum JenisMusik
    {
        Tidak,
        MenuUtama,
        Eksplorasi,
        Duel,
        Kemenangan,
        PetaWaktu,
        EksplorasiPast,
        DuelMalakor,
        DuelMalakorFase2,
        Ending,
        EksplorasiFuture,
        EksplorasiLost,
        DuelVega,
        DuelParadox
    }

    // Volume per kelompok (0..1). Core murni: tidak tahu soal Unity, bisa diserialisasi ke teks untuk penyimpanan.
    public class PengaturanAudioModel
    {
        public const float VolumeBawaan = 0.8f;

        private readonly Dictionary<KelompokAudio, float> volume = new Dictionary<KelompokAudio, float>();

        public PengaturanAudioModel()
        {
            foreach (KelompokAudio k in Enum.GetValues(typeof(KelompokAudio)))
            {
                volume[k] = VolumeBawaan;
            }
        }

        public float Volume(KelompokAudio kelompok) => volume[kelompok];

        public void Atur(KelompokAudio kelompok, float nilai)
        {
            if (float.IsNaN(nilai))
            {
                nilai = VolumeBawaan;
            }

            volume[kelompok] = Math.Max(0f, Math.Min(1f, nilai));
        }

        // Konversi 0..1 ke desibel untuk parameter AudioMixer; 0 = senyap (-80 dB).
        public static float KeDesibel(float linear)
        {
            if (linear <= 0.0001f)
            {
                return -80f;
            }

            return (float)(20.0 * Math.Log10(linear));
        }

        public string Serialisasi()
        {
            var sb = new StringBuilder();
            foreach (KelompokAudio k in Enum.GetValues(typeof(KelompokAudio)))
            {
                if (sb.Length > 0)
                {
                    sb.Append(';');
                }

                sb.Append(k).Append('=').Append(volume[k].ToString("0.###", CultureInfo.InvariantCulture));
            }

            return sb.ToString();
        }

        // Teks rusak atau kosong diabaikan; bagian yang valid tetap dipakai.
        public void Muat(string teks)
        {
            if (string.IsNullOrWhiteSpace(teks))
            {
                return;
            }

            foreach (string bagian in teks.Split(';'))
            {
                string[] kv = bagian.Split('=');
                if (kv.Length != 2)
                {
                    continue;
                }

                if (Enum.TryParse(kv[0].Trim(), out KelompokAudio kelompok)
                    && float.TryParse(kv[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float nilai))
                {
                    Atur(kelompok, nilai);
                }
            }
        }
    }
}
