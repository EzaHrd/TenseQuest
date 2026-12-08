using System;
using System.IO;
using TenseQuest.Model;
using TenseQuest.Presenter;
using UnityEngine;

namespace TenseQuest.View
{
    // Berkas save lokal di persistentDataPath. Ditulis lewat berkas sementara lalu diganti,
    // sehingga crash di tengah penulisan tidak merusak save lama.
    public class BerkasSaveView : IPenyimpananBerkas
    {
        public const string NamaBerkas = "tensequest_save.json";
        private readonly string path;

        public BerkasSaveView(string folder = null)
        {
            path = Path.Combine(folder ?? Application.persistentDataPath, NamaBerkas);
        }

        public string PathBerkas => path;

        public string Baca() => File.Exists(path) ? File.ReadAllText(path) : null;

        public void Tulis(string isi)
        {
            try
            {
                string sementara = path + ".tmp";
                File.WriteAllText(sementara, isi);
                if (File.Exists(path))
                {
                    // Replace atomik: file lama tidak hilang bila proses terhenti di tengah jalan.
                    File.Replace(sementara, path, null);
                }
                else
                {
                    File.Move(sementara, path);
                }
            }
            catch (Exception e)
            {
                // Core menelan galat tulis agar game tidak berhenti; di sini galat dicatat agar tidak hilang diam-diam.
                Debug.LogWarning("Gagal menyimpan progres: " + e.Message);
                throw;
            }
        }

        public void Hapus()
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    public class KodekJsonUnity : IKodekJson
    {
        public string Encode(SaveData data) => JsonUtility.ToJson(data, true);

        public SaveData Decode(string json)
        {
            try
            {
                return JsonUtility.FromJson<SaveData>(json);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
