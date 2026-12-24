namespace TenseQuest.Model
{
    // Aturan "peristiwa -> suara" di satu tempat (Core murni): musik per scene/dunia/duel dan efek per tingkat Combo.
    public static class PemetaanSuara
    {
        public static JenisMusik MusikUntukScene(TujuanScene scene)
        {
            switch (scene)
            {
                case TujuanScene.MenuUtama:
                case TujuanScene.Intro:
                    return JenisMusik.MenuUtama;
                case TujuanScene.PetaWaktu:
                    return JenisMusik.PetaWaktu;
                case TujuanScene.DuniaPresent:
                    return JenisMusik.Eksplorasi;
                case TujuanScene.DuniaPast:
                    return JenisMusik.EksplorasiPast;
                case TujuanScene.DuniaFuture:
                    return JenisMusik.EksplorasiFuture;
                case TujuanScene.DuniaLost:
                    return JenisMusik.EksplorasiLost;
                case TujuanScene.Ending:
                    return JenisMusik.Ending;
                default:
                    return JenisMusik.Tidak;
            }
        }

        // Fase 2 duel Malakor lebih cepat dan gelap; Present memakai satu trek duel.
        public static JenisMusik MusikDuel(string idDunia, int fase)
        {
            if (idDunia == "PAST")
            {
                return fase >= 2 ? JenisMusik.DuelMalakorFase2 : JenisMusik.DuelMalakor;
            }

            return idDunia == "FUTURE" ? JenisMusik.DuelVega : idDunia == "LOST" ? JenisMusik.DuelParadox : JenisMusik.Duel;
        }

        // Dunia yang sedang dimainkan -> musik eksplorasinya (dipakai saat duel ditutup).
        public static JenisMusik MusikEksplorasi(string idDunia) =>
            idDunia == "PAST" ? JenisMusik.EksplorasiPast
            : idDunia == "FUTURE" ? JenisMusik.EksplorasiFuture
            : idDunia == "LOST" ? JenisMusik.EksplorasiLost : JenisMusik.Eksplorasi;

        // Serangan tiap Time Wizard punya bunyinya sendiri.
        public static JenisSfx SeranganBoss(string idDunia) =>
            idDunia == "PAST" ? JenisSfx.MalakorSerang : idDunia == "FUTURE" ? JenisSfx.VegaSerang : idDunia == "LOST" ? JenisSfx.ParadoxSerang : JenisSfx.LyraSerang;

        // tingkat: 0 (belum ada combo), 1 Good, 2 Great, 3 Perfect (lihat TingkatCombo).
        public static JenisSfx SfxMantraKena(int tingkatCombo)
        {
            switch (tingkatCombo)
            {
                case 1: return JenisSfx.Combo;
                case 2: return JenisSfx.ComboGreat;
                case 3: return JenisSfx.ComboPerfect;
                default: return JenisSfx.BossHit;
            }
        }
    }
}
