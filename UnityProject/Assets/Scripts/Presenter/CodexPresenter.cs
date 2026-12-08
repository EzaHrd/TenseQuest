using System;
using System.Collections.Generic;
using TenseQuest.Model;

namespace TenseQuest.Presenter
{
    // Mengatur buku saku Codex: kartu terbuka dari misi yang sudah pulih, isi kartu dari data misi dan soal,
    // buka/tutup dengan Tab kapan saja (termasuk saat duel) dan kunci gerak selama terbuka.
    public class CodexPresenter
    {
        private readonly ICodexView view;
        private readonly CodexModel model;
        private readonly IReadOnlyList<MisiData> misi;
        private readonly IReadOnlyList<SoalData> soal;
        private readonly Func<bool> adaPanelLain;

        // adaPanelLain: true bila panel lain (dialog/duel) sedang terbuka, sehingga gerak tetap terkunci saat Codex ditutup.
        public CodexPresenter(ICodexView view, CodexModel model, IReadOnlyList<MisiData> misi, IReadOnlyList<SoalData> soal, Func<bool> adaPanelLain = null)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
            this.model = model ?? throw new ArgumentNullException(nameof(model));
            this.misi = misi ?? new List<MisiData>();
            this.soal = soal ?? new List<SoalData>();
            this.adaPanelLain = adaPanelLain ?? (() => false);
        }

        public CodexModel Model => model;
        public bool Terbuka => model.PanelTerbuka;

        // Membuka kartu untuk semua misi yang sudah selesai (dipanggil saat memuat dan tiap misi pulih).
        public void Segarkan(IEnumerable<string> idMisiSelesai)
        {
            foreach (string id in idMisiSelesai)
            {
                MisiData m = CariMisi(id);
                if (m != null)
                {
                    model.Buka(m.Tense);
                }
            }

            if (model.PanelTerbuka)
            {
                Gambar();
            }
        }

        public void Alihkan()
        {
            if (model.PanelTerbuka)
            {
                Tutup();
            }
            else
            {
                Buka();
            }
        }

        public void Buka()
        {
            if (model.PanelTerbuka)
            {
                return;
            }

            model.PanelTerbuka = true;
            view.KunciGerak(true);
            Gambar();
        }

        public void Tutup()
        {
            if (!model.PanelTerbuka)
            {
                return;
            }

            model.PanelTerbuka = false;
            view.Sembunyikan();
            if (!adaPanelLain())
            {
                view.KunciGerak(false);
            }
        }

        public void Pilih(int indeks)
        {
            model.PilihIndeks(indeks);
            if (model.PanelTerbuka)
            {
                Gambar();
            }
        }

        public void Berikut() => Pilih((model.IndeksAktif + 1) % model.Jumlah);

        public void Sebelum() => Pilih((model.IndeksAktif - 1 + model.Jumlah) % model.Jumlah);

        public IReadOnlyList<KartuCodexInfo> BuatKartu()
        {
            var hasil = new List<KartuCodexInfo>();
            foreach (string tense in CodexModel.UrutanTense)
            {
                MisiData m = CariMisiTense(tense);
                bool terbuka = model.TenseTerbuka(tense) && m != null;
                hasil.Add(terbuka
                    ? new KartuCodexInfo
                    {
                        Tense = tense,
                        Terbuka = true,
                        Judul = m.JudulKartu,
                        GarisWaktu = m.GarisWaktu,
                        Arti = m.PenjelasanId,
                        RumusPositif = m.RumusPositif,
                        RumusNegatif = m.RumusNegatif,
                        RumusTanya = m.RumusTanya,
                        Contoh = BuatContoh(m.IdMisi)
                    }
                    : new KartuCodexInfo { Tense = tense, Terbuka = false, Judul = "???" });
            }

            return hasil;
        }

        // Contoh = kalimat soal pertama dengan blank diisi jawaban benar; tanpa label [DUMMY].
        private string BuatContoh(string idMisi)
        {
            // Utamakan soal urutan 1; bila bukan pilihan ganda, pakai soal pilihan ganda mana pun
            // dari misi itu agar kartu tidak kosong.
            SoalData cadangan = null;
            foreach (SoalData s in soal)
            {
                if (s.IdMisi != idMisi || s.Tipe != TipeSoal.PilihanGanda)
                {
                    continue;
                }

                if (s.Urutan == 1)
                {
                    return IsiContoh(s);
                }

                cadangan = cadangan ?? s;
            }

            return cadangan != null ? IsiContoh(cadangan) : string.Empty;
        }

        private static string IsiContoh(SoalData s)
        {
            string kalimat = (s.KalimatSoal ?? string.Empty).Replace("[DUMMY]", string.Empty).Trim();
            return kalimat.Replace("___", s.JawabanBenar);
        }

        private MisiData CariMisi(string id)
        {
            foreach (MisiData m in misi)
            {
                if (m.IdMisi == id)
                {
                    return m;
                }
            }

            return null;
        }

        private MisiData CariMisiTense(string tense)
        {
            foreach (MisiData m in misi)
            {
                if (m.Tense == tense)
                {
                    return m;
                }
            }

            return null;
        }

        private void Gambar() => view.Tampilkan(BuatKartu(), model.IndeksAktif);
    }
}
