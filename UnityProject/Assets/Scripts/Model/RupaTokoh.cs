namespace TenseQuest.Model
{
    // Siapa memakai rupa (model 3D) yang mana. Dipakai dunia 3D dan juga naskah suara, supaya tokoh yang sama selalu bersuara sama.
    public static class RupaTokoh
    {
        public static string Npc(string nama)
        {
            switch (nama)
            {
                case "Master Hendra": return "Tokoh/Present_MasterHendra";
                case "Madam Selin": return "Tokoh/Selin";
                case "Baker Rina": return "Tokoh/Present_BakerRina";
                case "Conductor Bima": return "Tokoh/Present_ConductorBima";
                case "Captain Doran": return "Tokoh/Doran";
                case "Keeper Isolde": return "Tokoh/Isolde";
                case "Scribe Corvin": return "Tokoh/Corvin";
                case "Mason Thessaly": return "Tokoh/Thessaly";
                case "Robot Nova": return "Tokoh/Robo";
                case "Conductor Mira": return "Tokoh/Kondektur";
                case "Engineer Arka": return "Tokoh/Insinyur";
                case "Keeper Surya": return "Tokoh/PenjagaSurya";
                case "Sir Alden": return "Tokoh/Kesatria";
                case "Hermit Orlo": return "Tokoh/Pertapa";
                case "Dreamer Ilo": return "Tokoh/Pemimpi";
                case "Maestra Selene": return "Tokoh/Dirigen";
                default: return "Tokoh/Oliver";
            }
        }

        public static string[] Warga(string idDunia)
        {
            switch (idDunia)
            {
                case "PAST": return new[] { "Tokoh/Petani", "Tokoh/Kesatria", "Tokoh/Anak", "Tokoh/Corvin" };
                case "FUTURE": return new[] { "Tokoh/Robo", "Tokoh/Insinyur", "Tokoh/Anak", "Tokoh/Kondektur" };
                case "LOST": return new[] { "Tokoh/Pemimpi", "Tokoh/Pertapa", "Tokoh/Dirigen", "Tokoh/Anak" };
                default: return new[] { "Tokoh/Petani", "Tokoh/Present_Clara", "Tokoh/Anak", "Tokoh/Present_ArchivistBram", "Tokoh/Present_GardenerMaya" };
            }
        }

        public static string Boss(string idDunia) =>
            "Boss/" + (idDunia == "PAST" ? "Malakor" : idDunia == "FUTURE" ? "Vega" : idDunia == "LOST" ? "Paradox" : "Lyra");
    }
}
