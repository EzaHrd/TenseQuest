using System.Collections;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;
using UnityEngine.Audio;

namespace TenseQuest.View
{
    // Pemutar audio: musik dengan lintas-pudar dan lapisan pertarungan, efek datar dan efek berposisi 3D, serta suara bicara.
    // Klip dimuat dari Resources/Audio/{Sfx,Musik,Bicara}. Efek bisa punya beberapa versi: Langkah, Langkah_2, Langkah_3, dan seterusnya.
    public class AudioView : MonoBehaviour, IAudioView
    {
        public const string KunciSimpan = "tq.audio";
        private const string PathMixer = "Audio/TenseQuestMixer";
        private const float DuckingPanel = 0.4f, DuckingBicara = 0.3f, KecepatanDucking = 3f;

        private static readonly Dictionary<KelompokAudio, string> ParamMixer = new Dictionary<KelompokAudio, string>
        {
            { KelompokAudio.Master, "VolMaster" },
            { KelompokAudio.Musik, "VolMusik" },
            { KelompokAudio.Sfx, "VolSfx" },
            { KelompokAudio.Ui, "VolUi" },
            { KelompokAudio.Ambience, "VolAmbience" },
            { KelompokAudio.Bicara, "VolBicara" }
        };

        private class Versi
        {
            public readonly List<AudioClip> Klip = new List<AudioClip>();
            public int Terakhir = -1;
            public float Kapan = -1f;
        }

        private AudioMixer mixer;
        private AudioMixerGroup grupMusik, grupSfx, grupUi, grupBicara;
        private AudioSource[] musik;
        private AudioSource[] tempur; // pasangan musik: lapisan pertarungan yang berjalan serempak
        private int musikAktif;
        private AudioSource[] kolamSfx, kolamUi, kolamRuang;
        private int berikutSfx, berikutUi, berikutRuang;
        private AudioSource suara;
        private string pembicara, antreSiapa, antreTeks;
        private float mulut;
        private readonly float[] contoh = new float[256];
        private float ducking = 1f, tegangan;
        private bool panelTerbuka;
        private Coroutine crossfade;
        private readonly Dictionary<JenisSfx, Versi> efek = new Dictionary<JenisSfx, Versi>();

        internal static AudioView Aktif { get; private set; }

        // 0 = tenang, 1 = makhluk sedang mengejar pemain.
        internal float Tegangan { get; set; }

        internal AudioMixerGroup GrupAlam { get; private set; }

        public static AudioView Buat()
        {
            var go = new GameObject("AudioView");
            DontDestroyOnLoad(go);
            return go.AddComponent<AudioView>();
        }

        private void Awake()
        {
            Aktif = this;
            mixer = Resources.Load<AudioMixer>(PathMixer);
            if (mixer != null)
            {
                grupMusik = Cari("Master/Musik");
                grupSfx = Cari("Master/SFX");
                grupUi = Cari("Master/UI");
                grupBicara = Cari("Master/Bicara");
                GrupAlam = Cari("Master/Ambience");
            }
            else
            {
                Debug.LogWarning("AudioMixer tidak ditemukan di Resources/" + PathMixer + "; audio diputar tanpa mixer.");
            }

            musik = Kolam("Musik", 2, grupMusik);
            tempur = Kolam("Tempur", 2, grupMusik);
            foreach (AudioSource s in tempur) s.volume = 0f;
            kolamSfx = Kolam("Sfx", 8, grupSfx);
            kolamUi = Kolam("Ui", 4, grupUi != null ? grupUi : grupSfx);
            kolamRuang = Kolam("Ruang", 14, grupSfx);
            foreach (AudioSource s in kolamRuang)
            {
                s.spatialBlend = 1f;
                s.rolloffMode = AudioRolloffMode.Linear;
                s.minDistance = 2f;
                s.dopplerLevel = 0f;
                s.spread = 40f;
            }

            suara = Kolam("Bicara", 1, grupBicara)[0];
            suara.priority = 0;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            bool bicara = suara.isPlaying;
            if (!bicara && antreTeks != null) Ucap(antreSiapa, antreTeks);
            float target = Mathf.Min(panelTerbuka ? DuckingPanel : 1f, bicara ? DuckingBicara : 1f);
            ducking = Mathf.MoveTowards(ducking, target, dt * KecepatanDucking); // dihaluskan supaya tidak terdengar patah
            tegangan = Mathf.MoveTowards(tegangan, Tegangan, dt * (Tegangan > tegangan ? 1.1f : 0.35f));
            if (crossfade == null) AturMusik(musikAktif, 1f);

            float keras = 0f;
            if (bicara)
            {
                suara.GetOutputData(contoh, 0);
                foreach (float x in contoh) keras += x * x;
                keras = Mathf.Clamp01(Mathf.Sqrt(keras / contoh.Length) * 5f / Mathf.Max(0.05f, suara.volume));
            }

            mulut = Mathf.Lerp(mulut, keras, 1f - Mathf.Exp(-dt * 26f));
        }

        // Lagu dasar sedikit mengalah saat lapisan pertarungan masuk.
        private void AturMusik(int i, float bagian)
        {
            musik[i].volume = bagian * ducking * (tempur[i].clip != null ? 1f - 0.25f * tegangan : 1f);
            tempur[i].volume = bagian * ducking * tegangan;
        }

        // ---------- Efek ----------
        public void PutarSfx(JenisSfx sfx)
        {
            AudioClip klip = Pilih(sfx);
            if (klip == null) return;
            // Klik tombol dan panel lewat kolam UI, sisanya lewat kolam SFX: group mixer tidak pernah diganti saat klip masih berbunyi.
            bool ui = sfx == JenisSfx.KlikTombol || sfx == JenisSfx.PanelBuka || sfx == JenisSfx.PanelTutup;
            AudioSource s = ui ? kolamUi[berikutUi++ % kolamUi.Length] : kolamSfx[berikutSfx++ % kolamSfx.Length];
            if (s == null) return; // aplikasi sedang ditutup
            s.pitch = 1f;
            s.PlayOneShot(klip);
        }

        // Efek di satu tempat di dunia: makin jauh makin pelan, dan terdengar dari arahnya.
        internal void PutarDi(JenisSfx sfx, Vector3 posisi, float keras, float jangkauan)
        {
            AudioClip klip = Pilih(sfx);
            if (klip == null) return;
            AudioSource s = kolamRuang[berikutRuang++ % kolamRuang.Length];
            if (s == null) return;
            s.Stop();
            s.transform.position = posisi;
            s.clip = klip;
            s.maxDistance = jangkauan;
            s.volume = keras * Random.Range(0.88f, 1f);
            s.pitch = Random.Range(0.94f, 1.06f);
            s.Play();
        }

        // Versi acak yang tidak sama dengan yang barusan; bunyi kembar dalam 35 milidetik dilewati.
        private AudioClip Pilih(JenisSfx sfx)
        {
            if (!efek.TryGetValue(sfx, out Versi v))
            {
                efek[sfx] = v = new Versi();
                for (int i = 1; ; i++)
                {
                    AudioClip k = Resources.Load<AudioClip>("Audio/Sfx/" + sfx + (i > 1 ? "_" + i : string.Empty));
                    if (k == null) break;
                    v.Klip.Add(k);
                }
            }

            if (v.Klip.Count == 0 || Time.unscaledTime - v.Kapan < 0.035f) return null;
            v.Kapan = Time.unscaledTime;
            int n = v.Klip.Count;
            v.Terakhir = n == 1 ? 0 : v.Terakhir < 0 ? Random.Range(0, n) : (v.Terakhir + Random.Range(1, n)) % n;
            return v.Klip[v.Terakhir];
        }

        // ---------- Suara bicara ----------
        // Siapa yang sedang terdengar berbicara; null bila tidak ada.
        internal string Pembicara => suara != null && suara.isPlaying ? pembicara : null;
        internal bool AdaUcapan => pembicara != null;
        internal float Mulut => mulut;

        // susul = tunggu ucapan yang sedang berbunyi selesai lebih dulu.
        internal bool Ucap(string siapa, string teks, bool susul = false)
        {
            if (susul && suara.isPlaying)
            {
                antreSiapa = siapa;
                antreTeks = teks;
                return true;
            }

            Henti();
            if (string.IsNullOrEmpty(teks)) return false;
            var klip = Resources.Load<AudioClip>("Audio/Bicara/" + NaskahSuara.Kunci(siapa, teks));
            Catat(siapa, teks, klip != null);
            if (klip == null) return false;
            pembicara = siapa;
            suara.clip = klip;
            suara.Play();
            return true;
        }

#if UNITY_EDITOR
        // Dipakai penguji otomatis: kalimat yang diminta game dan apakah rekamannya ada.
        internal static readonly Dictionary<string, bool> Diminta = new Dictionary<string, bool>();
#endif

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        private static void Catat(string siapa, string teks, bool ada)
        {
#if UNITY_EDITOR
            Diminta[siapa + "|" + teks] = ada;
#endif
        }

        internal void Henti()
        {
            suara.Stop();
            suara.clip = null;
            pembicara = antreSiapa = antreTeks = null;
        }

        // ---------- Musik ----------
        public void PutarMusik(JenisMusik jenis, float durasiCrossfade)
        {
            if (crossfade != null) StopCoroutine(crossfade);
            crossfade = StartCoroutine(Silang(jenis, durasiCrossfade));
        }

        public void TerapkanVolume(KelompokAudio kelompok, float desibel)
        {
            if (mixer != null) mixer.SetFloat(ParamMixer[kelompok], desibel);
        }

        public void AturDucking(bool aktif) => panelTerbuka = aktif;

        public void Simpan(string teks)
        {
            PlayerPrefs.SetString(KunciSimpan, teks);
            PlayerPrefs.Save();
        }

        public string Baca() => PlayerPrefs.GetString(KunciSimpan, string.Empty);

        private IEnumerator Silang(JenisMusik jenis, float durasi)
        {
            AudioClip dasar = jenis == JenisMusik.Tidak ? null : Resources.Load<AudioClip>("Audio/Musik/" + jenis);
            AudioClip lapis = dasar == null ? null : Resources.Load<AudioClip>("Audio/Musik/" + jenis + "_Tempur");
            int lama = musikAktif, baru = 1 - musikAktif;
            musikAktif = baru;
            float awalMusik = musik[lama].volume, awalTempur = tempur[lama].volume;
            Isi(musik[baru], dasar, jenis != JenisMusik.Kemenangan);
            Isi(tempur[baru], lapis, true);
            bool main = false;
            for (float t = 0f; t < 1f || !main;)
            {
                // Kedua lapisan dimulai pada ketukan yang sama persis, jadi menunggu keduanya siap.
                if (!main && Siap(dasar) && Siap(lapis))
                {
                    main = true;
                    double mulai = AudioSettings.dspTime + 0.08;
                    if (dasar != null) musik[baru].PlayScheduled(mulai);
                    if (lapis != null) tempur[baru].PlayScheduled(mulai);
                }

                yield return null;
                t = Mathf.Min(1f, t + Time.unscaledDeltaTime / Mathf.Max(0.01f, durasi));
                AturMusik(baru, t);
                musik[lama].volume = (1f - t) * awalMusik;
                tempur[lama].volume = (1f - t) * awalTempur;
            }

            Isi(musik[lama], null, false);
            Isi(tempur[lama], null, false);
            crossfade = null;
        }

        private static bool Siap(AudioClip k) => k == null || k.loadState == AudioDataLoadState.Loaded || k.loadState == AudioDataLoadState.Failed;

        private static void Isi(AudioSource s, AudioClip k, bool ulang)
        {
            s.Stop();
            s.clip = k;
            s.loop = ulang;
            s.volume = 0f;
            if (k != null && k.loadState == AudioDataLoadState.Unloaded) k.LoadAudioData();
        }

        private AudioSource[] Kolam(string nama, int jumlah, AudioMixerGroup grup)
        {
            var hasil = new AudioSource[jumlah];
            for (int i = 0; i < jumlah; i++)
            {
                var go = new GameObject(nama + i);
                go.transform.SetParent(transform, false);
                AudioSource s = hasil[i] = go.AddComponent<AudioSource>();
                s.playOnAwake = false;
                s.spatialBlend = 0f;
                s.outputAudioMixerGroup = grup;
            }

            return hasil;
        }

        private AudioMixerGroup Cari(string path)
        {
            AudioMixerGroup[] hasil = mixer.FindMatchingGroups(path);
            return hasil.Length > 0 ? hasil[0] : null;
        }
    }
}
