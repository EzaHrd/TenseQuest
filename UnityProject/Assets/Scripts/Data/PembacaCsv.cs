using System;
using System.Collections.Generic;
using System.Text;

namespace TenseQuest.Data
{
    public class BarisCsv
    {
        public int NomorBaris; // baris fisik di file, mulai dari 1
        public string[] Sel;
    }

    // Pengurai CSV pemisah koma: mendukung tanda kutip, koma dan baris baru di dalam sel,
    // BOM UTF-8, serta akhir baris CRLF maupun LF.
    public static class PembacaCsv
    {
        public static List<BarisCsv> Urai(string teks)
        {
            var hasil = new List<BarisCsv>();
            if (string.IsNullOrEmpty(teks))
            {
                return hasil;
            }

            int i = teks[0] == '﻿' ? 1 : 0;
            int barisFisik = 1;
            int barisAwal = 1;
            var sel = new List<string>();
            var isi = new StringBuilder();
            bool dalamKutip = false;
            bool setelahKutip = false; // sel berkutip sudah ditutup

            for (; i < teks.Length; i++)
            {
                char c = teks[i];

                if (dalamKutip)
                {
                    if (c == '"')
                    {
                        if (i + 1 < teks.Length && teks[i + 1] == '"')
                        {
                            isi.Append('"');
                            i++;
                        }
                        else
                        {
                            dalamKutip = false;
                            setelahKutip = true;
                        }
                    }
                    else
                    {
                        if (c == '\n')
                        {
                            barisFisik++;
                        }

                        if (c != '\r')
                        {
                            isi.Append(c);
                        }
                    }

                    continue;
                }

                if (setelahKutip && c != ',' && c != '\n' && !char.IsWhiteSpace(c))
                {
                    throw new FormatException($"baris {barisAwal}: ada teks setelah tanda kutip penutup");
                }

                if (c == '"' && isi.ToString().Trim().Length == 0)
                {
                    isi.Length = 0;
                    dalamKutip = true;
                }
                else if (c == ',')
                {
                    setelahKutip = false;
                    sel.Add(isi.ToString().Trim());
                    isi.Length = 0;
                }
                else if (c == '\n')
                {
                    setelahKutip = false;
                    sel.Add(isi.ToString().Trim());
                    isi.Length = 0;
                    TambahBaris(hasil, sel, barisAwal);
                    sel.Clear();
                    barisFisik++;
                    barisAwal = barisFisik;
                }
                else if (c != '\r')
                {
                    isi.Append(c);
                }
            }

            if (dalamKutip)
            {
                throw new FormatException($"baris {barisAwal}: tanda kutip tidak ditutup");
            }

            if (isi.Length > 0 || sel.Count > 0)
            {
                sel.Add(isi.ToString().Trim());
                TambahBaris(hasil, sel, barisAwal);
            }

            return hasil;
        }

        // Baris yang semua selnya kosong diabaikan (sering muncul dari spreadsheet).
        private static void TambahBaris(List<BarisCsv> hasil, List<string> sel, int nomor)
        {
            if (sel.TrueForAll(string.IsNullOrEmpty))
            {
                return;
            }

            hasil.Add(new BarisCsv { NomorBaris = nomor, Sel = sel.ToArray() });
        }
    }
}
