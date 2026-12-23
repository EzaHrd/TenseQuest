using System.Collections;
using System.Collections.Generic;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;
using UnityEngine.Audio;

namespace TenseQuest.View
{
    // Pemutar audio: dua AudioSource musik untuk crossfade, kolam AudioSource untuk SFX, dan routing ke AudioMixer.
    // Klip dimuat dari Resources/Audio/Sfx/<JenisSfx> dan Resources/Audio/Musik/<JenisMusik>; klip yang tidak ada diabaikan.
    public class AudioView : MonoBehaviour, IAudioView
    {
        public const string KunciSimpan = "tq.audio";
        private const string PathMixer = "Audio/TenseQuestMixer";
        private const int UkuranKolamSfx = 8;
        private const float VolumeDucking = 0.35f;
        private const float KecepatanDucking = 3f;
        private const int UkuranKolamUi = 4;

        private static readonly Dictionary<KelompokAudio, string> ParamMixer = new Dictionary<KelompokAudio, string>
        {
            { KelompokAudio.Master, "VolMaster" },
            { KelompokAudio.Musik, "VolMusik" },
            { KelompokAudio.Sfx, "VolSfx" },
            { KelompokAudio.Ui, "VolUi" },
            { KelompokAudio.Ambience, "VolAmbience" }
        };

        private AudioMixer mixer;
        private AudioMixerGroup grupMusik;
        private AudioMixerGroup grupSfx;
        private AudioMixerGroup grupUi;
        private AudioSource[] musik;
        private int musikAktif;
        private AudioSource[] kolamSfx;
        private int kolamBerikut;
        private AudioSource[] kolamUi;
        private int kolamUiBerikut;
        private float pengaliDucking = 1f;
        private float pengaliDuckingTarget = 1f;
        private Coroutine crossfade;
        private readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

        public static AudioView Buat()
        {
            var go = new GameObject("AudioView");
            DontDestroyOnLoad(go);
            return go.AddComponent<AudioView>();
        }

        private void Awake()
        {
            mixer = Resources.Load<AudioMixer>(PathMixer);
            if (mixer != null)
            {
                grupMusik = Cari("Master/Musik");
                grupSfx = Cari("Master/SFX");
                grupUi = Cari("Master/UI");
            }
            else
            {
                Debug.LogWarning("AudioMixer tidak ditemukan di Resources/" + PathMixer + "; audio diputar tanpa mixer.");
            }

            musik = new AudioSource[2];
            for (int i = 0; i < 2; i++)
            {
                musik[i] = BuatSumber("Musik" + i, grupMusik, true);
            }

            kolamSfx = new AudioSource[UkuranKolamSfx];
            for (int i = 0; i < UkuranKolamSfx; i++)
            {
                kolamSfx[i] = BuatSumber("Sfx" + i, grupSfx, false);
            }

            // Kolam UI terpisah: group mixer sumber tidak pernah diganti saat klip masih berbunyi.
            kolamUi = new AudioSource[UkuranKolamUi];
            for (int i = 0; i < UkuranKolamUi; i++)
            {
                kolamUi[i] = BuatSumber("Ui" + i, grupUi != null ? grupUi : grupSfx, false);
            }
        }

        private void Update()
        {
            // Ducking dihaluskan supaya perpindahan volume tidak terdengar patah.
            pengaliDucking = Mathf.MoveTowards(pengaliDucking, pengaliDuckingTarget, Time.unscaledDeltaTime * KecepatanDucking);
            if (crossfade == null)
            {
                musik[musikAktif].volume = pengaliDucking;
            }
        }

        public void PutarSfx(JenisSfx sfx)
        {
            AudioClip klip = Muat("Audio/Sfx/" + sfx);
            if (klip == null)
            {
                return;
            }

            // Klik tombol dan panel lewat kolam UI, sisanya lewat kolam SFX.
            bool ui = sfx == JenisSfx.KlikTombol || sfx == JenisSfx.PanelBuka || sfx == JenisSfx.PanelTutup;
            AudioSource sumber;
            if (ui)
            {
                sumber = kolamUi[kolamUiBerikut];
                kolamUiBerikut = (kolamUiBerikut + 1) % kolamUi.Length;
            }
            else
            {
                sumber = kolamSfx[kolamBerikut];
                kolamBerikut = (kolamBerikut + 1) % kolamSfx.Length;
            }

            if (sumber == null) return; // aplikasi sedang ditutup
            sumber.pitch = 1f;
            sumber.PlayOneShot(klip);
        }

        public void PutarMusik(JenisMusik jenis, float durasiCrossfade)
        {
            AudioClip klip = jenis == JenisMusik.Tidak ? null : Muat("Audio/Musik/" + jenis);
            if (crossfade != null)
            {
                StopCoroutine(crossfade);
            }

            crossfade = StartCoroutine(Silang(klip, jenis != JenisMusik.Kemenangan, durasiCrossfade));
        }

        public void TerapkanVolume(KelompokAudio kelompok, float desibel)
        {
            if (mixer != null)
            {
                mixer.SetFloat(ParamMixer[kelompok], desibel);
            }
        }

        public void AturDucking(bool aktif) => pengaliDuckingTarget = aktif ? VolumeDucking : 1f;

        public void Simpan(string teks)
        {
            PlayerPrefs.SetString(KunciSimpan, teks);
            PlayerPrefs.Save();
        }

        public string Baca() => PlayerPrefs.GetString(KunciSimpan, string.Empty);

        private IEnumerator Silang(AudioClip klipBaru, bool ulang, float durasi)
        {
            AudioSource lama = musik[musikAktif];
            musikAktif = 1 - musikAktif;
            AudioSource baru = musik[musikAktif];
            baru.Stop();
            baru.clip = klipBaru;
            baru.loop = ulang;
            baru.volume = 0f;
            if (klipBaru != null)
            {
                baru.Play();
            }

            float waktu = 0f;
            float awalLama = lama.volume;
            while (waktu < durasi)
            {
                waktu += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(waktu / durasi);
                baru.volume = t * pengaliDucking;
                lama.volume = (1f - t) * awalLama;
                yield return null;
            }

            lama.Stop();
            lama.clip = null;
            baru.volume = pengaliDucking;
            crossfade = null;
        }

        private AudioSource BuatSumber(string nama, AudioMixerGroup grup, bool ulang)
        {
            var go = new GameObject(nama);
            go.transform.SetParent(transform, false);
            AudioSource s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = ulang;
            s.spatialBlend = 0f;
            s.outputAudioMixerGroup = grup;
            return s;
        }

        private AudioMixerGroup Cari(string path)
        {
            AudioMixerGroup[] hasil = mixer.FindMatchingGroups(path);
            return hasil.Length > 0 ? hasil[0] : null;
        }

        private AudioClip Muat(string path)
        {
            if (!cache.TryGetValue(path, out AudioClip klip))
            {
                klip = Resources.Load<AudioClip>(path);
                cache[path] = klip;
            }

            return klip;
        }
    }
}
