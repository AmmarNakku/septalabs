using UnityEngine;

internal enum PosPenyimpanan
{
    Awal,
    Jembatan,
    Kebun,
    Bukit,
    Pesta,
    Topi
}

internal static class SimpananTupi
{
    private const string Kunci = "Tupi.PosPenyimpanan.v1";
    private static bool lanjutDiminta;

    internal static PosPenyimpanan Terakhir
    {
        get
        {
            int nilai = PlayerPrefs.GetInt(Kunci, 0);
            return nilai >= (int)PosPenyimpanan.Jembatan && nilai <= (int)PosPenyimpanan.Topi
                ? (PosPenyimpanan)nilai : PosPenyimpanan.Awal;
        }
    }

    internal static void PilihLanjut(bool lanjut) => lanjutDiminta = lanjut;

    internal static PosPenyimpanan AmbilUntukArena()
    {
        PosPenyimpanan pos = lanjutDiminta ? Terakhir : PosPenyimpanan.Awal;
        lanjutDiminta = false;
        return pos;
    }

    internal static void Simpan(PosPenyimpanan pos)
    {
        PlayerPrefs.SetInt(Kunci, (int)pos);
        PlayerPrefs.Save();
    }
}
