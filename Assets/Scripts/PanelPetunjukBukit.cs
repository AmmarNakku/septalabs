using System;
using UnityEngine;
using UnityEngine.UI;
using static UiPuzzle;

internal sealed class PanelPetunjukBukit
{
    private static readonly string[] PetunjukTambahan =
    {
        "Lihat jamur di sebelah batu berlumut. Berapa jamur yang terlihat?",
        "Lihat bunga di samping tunggul. Coba hitung bunganya.",
        "Perhatikan lentera, lalu hitung batang kayu di sebelahnya."
    };

    private readonly GameObject layar;
    private readonly Texture2D[] gambar;
    private readonly Text judul;
    private readonly Text petunjuk;
    private readonly RawImage ilustrasi;
    private readonly Button cari;
    private int tahap = -1;
    private int tingkatBantuan;
    private int frameBantuan = -1;

    internal bool Terbuka => layar.activeSelf;
    internal bool TunjukkanArea => tingkatBantuan == 2;

    internal PanelPetunjukBukit(Canvas canvas, Texture2D[] gambarPetunjuk, Action tutup, Action bunyi)
    {
        gambar = gambarPetunjuk;
        var latar = BuatLatar(canvas, "Petunjuk Burung Hantu");
        layar = latar.gameObject;
        var panel = Kotak("Kartu gambar", latar, Kertas, new Vector2(660, 448), Vector2.zero);
        judul = Teks("Judul", panel, string.Empty, 30, new Vector2(590, 44), new Vector2(0, 181));
        petunjuk = Teks("Petunjuk", panel, string.Empty, 20, new Vector2(604, 51), new Vector2(0, 130));
        var bingkai = Kotak("Bingkai gambar", panel, Kartu, new Vector2(486, 199), new Vector2(0, -7));
        ilustrasi = Gambar("Gambar tempat", bingkai, new Vector2(468, 187), Vector2.zero);

        Button bantuan = Tombol("Minta petunjuk", panel, Putih, new Vector2(228, 48), new Vector2(-130, -165), Bantu, bunyi);
        Teks("Nama", bantuan.transform, "Minta petunjuk", 19, new Vector2(218, 42), Vector2.zero);
        cari = Tombol("Ayo cari", panel, Hijau, new Vector2(228, 48), new Vector2(130, -165), tutup, bunyi);
        Teks("Nama", cari.transform, "Ayo cari", 22, new Vector2(218, 42), Vector2.zero);
        layar.AddComponent<KlikTombolGameView>().AturTombol(bantuan, cari);
        layar.SetActive(false);
    }

    internal void Buka(int nomor)
    {
        if (nomor != tahap)
        {
            tingkatBantuan = 0;
        }
        tahap = nomor;
        judul.text = $"Burung Hantu  |  Petunjuk {nomor + 1}/{gambar.Length}";
        AturBantuan();
        ilustrasi.texture = gambar[nomor];
        layar.transform.SetAsLastSibling();
        layar.SetActive(true);
        cari.Select();
    }

    private void Bantu()
    {
        if (frameBantuan == Time.frameCount)
        {
            return;
        }
        frameBantuan = Time.frameCount;
        tingkatBantuan = Mathf.Min(tingkatBantuan + 1, 2);
        AturBantuan();
    }

    private void AturBantuan()
    {
        petunjuk.text = tingkatBantuan switch
        {
            1 => PetunjukTambahan[tahap],
            2 => "Ikuti tanda ? di bukit. Bandingkan kedua tempat dengan gambar.",
            _ => "Cari tempat yang sama dengan gambar, lalu tekan E."
        };
    }

    internal void Tutup() => layar.SetActive(false);

    internal void AturUlangBantuan()
    {
        tahap = -1;
        tingkatBantuan = 0;
    }
}
