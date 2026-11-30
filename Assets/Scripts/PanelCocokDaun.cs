using System;
using UnityEngine;
using UnityEngine.UI;
using static UiPuzzle;

internal sealed class PanelCocokDaun
{
    private static readonly int[] UrutanSiluet = { 2, 0, 3, 1 };
    private static readonly string[] PetunjukBentuk =
    {
        "Perhatikan lekukan di bagian atas daun.",
        "Cari bentuk panjang, sempit, dan runcing.",
        "Perhatikan ujung-ujung runcing seperti bintang.",
        "Cari tepi daun yang bergelombang dan membulat."
    };

    private readonly Texture2D[] ikon;
    private readonly GameObject layar;
    private readonly Text petunjukArena;
    private readonly Text judul;
    private readonly Text pesan;
    private readonly RawImage contoh;
    private readonly RectTransform bingkaiContoh;
    private readonly RectTransform bingkaiBayangan;
    private readonly RawImage bayangan;
    private readonly Button[] kartu = new Button[UrutanSiluet.Length];
    private readonly RawImage[] siluet = new RawImage[UrutanSiluet.Length];
    private readonly Button lanjut;
    private readonly Button bantuan;
    private readonly Text labelLanjut;
    private int daunPetunjuk = -1;
    private int tingkatBantuan;
    private int frameBantuan = -1;

    internal bool Terbuka => layar.activeSelf;
    internal bool MenungguLanjut => Terbuka && lanjut.gameObject.activeSelf;
    internal bool BisaMenjawab => Terbuka && !MenungguLanjut;

    internal PanelCocokDaun(Canvas canvas, Texture2D[] ikonDaun, Action<int> jawab, Action berikutnya,
        Action tutup, Action bunyi)
    {
        ikon = ikonDaun;
        petunjukArena = BuatPetunjuk(canvas, "Petunjuk Kebun", 650);
        var latar = BuatLatar(canvas, "Papan Siluet");
        layar = latar.gameObject;
        var panel = Kotak("Papan Kebun", latar, Kertas, new Vector2(660, 412), Vector2.zero);
        judul = Teks("Judul", panel, string.Empty, 30, new Vector2(580, 50), new Vector2(0, 159));
        pesan = Teks("Pesan", panel, string.Empty, 20, new Vector2(580, 52), new Vector2(0, 107));

        bingkaiContoh = Kotak("Daun yang dibawa", panel, Kuning, new Vector2(100, 100), new Vector2(0, 26));
        contoh = Gambar("Contoh daun", bingkaiContoh, new Vector2(81, 81), Vector2.zero);
        bingkaiBayangan = Kotak("Bayangan daun", panel, Kartu, new Vector2(100, 100), new Vector2(58, 26));
        bayangan = Gambar("Siluet contoh", bingkaiBayangan, new Vector2(81, 81), Vector2.zero);
        bayangan.color = Color.black;
        for (int i = 0; i < kartu.Length; i++)
        {
            int bentuk = UrutanSiluet[i];
            kartu[bentuk] = Tombol($"Siluet {i + 1}", panel, Putih, new Vector2(104, 91), new Vector2((i - 1.5f) * 123, -79), () => jawab(bentuk));
            siluet[bentuk] = Gambar("Bentuk", kartu[bentuk].transform, new Vector2(68, 68), new Vector2(0, 4f));
            siluet[bentuk].texture = ikon[bentuk];
        }

        var posisiAksi = new Vector2(-62, -168);
        var ukuranAksi = new Vector2(216, 42);
        lanjut = Tombol("Lanjut", panel, Hijau, ukuranAksi, posisiAksi, berikutnya, bunyi);
        labelLanjut = Teks("Nama", lanjut.transform, string.Empty, 20, ukuranAksi, Vector2.zero);
        bantuan = Tombol("Petunjuk", panel, Putih, ukuranAksi, posisiAksi, () => BeriPetunjuk(daunPetunjuk), bunyi);
        Teks("Nama", bantuan.transform, "Petunjuk", 18, ukuranAksi, Vector2.zero);
        Button kembali = Tombol("Tutup", panel, Kartu, new Vector2(108, 42), new Vector2(116, -168), tutup, bunyi);
        Teks("Nama", kembali.transform, "Tutup", 18, new Vector2(108, 42), Vector2.zero);

        layar.AddComponent<KlikTombolGameView>().AturTombol(kartu[0], kartu[1], kartu[2], kartu[3], lanjut, bantuan, kembali);
        layar.SetActive(false);
    }

    internal void AturPetunjuk(string teks) => TampilkanPetunjuk(petunjukArena, teks);

    internal void Buka(int daun, int ditemukan, int jumlahCocok, bool[] cocok)
    {
        layar.transform.SetAsLastSibling();
        layar.SetActive(true);
        judul.text = $"Kelinci  |  Cocok {jumlahCocok}/{ikon.Length}";
        bool bawaDaun = daun >= 0;
        if (daun != daunPetunjuk)
        {
            tingkatBantuan = 0;
        }
        daunPetunjuk = daun;
        pesan.text = bawaDaun
            ? "Pilih siluet yang bentuknya sama dengan daun ini."
            : $"Cari empat daun bergambar di kebun, lalu bawa ke sini. Daun ditemukan {ditemukan}/{ikon.Length}.";
        bingkaiContoh.gameObject.SetActive(bawaDaun);
        bantuan.gameObject.SetActive(bawaDaun);
        lanjut.gameObject.SetActive(!bawaDaun);
        labelLanjut.text = "Cari daun";
        foreach (int bentuk in UrutanSiluet)
        {
            kartu[bentuk].gameObject.SetActive(bawaDaun);
            kartu[bentuk].interactable = !cocok[bentuk];
            siluet[bentuk].color = cocok[bentuk] ? Color.white : Color.black;
        }

        if (bawaDaun)
        {
            contoh.texture = ikon[daun];
            bayangan.texture = contoh.texture;
            foreach (int bentuk in UrutanSiluet)
            {
                if (kartu[bentuk].interactable)
                {
                    kartu[bentuk].Select();
                    break;
                }
            }
        }
        else
        {
            lanjut.Select();
        }
        AturBantuan();
    }

    internal void BeriPetunjuk(int daun)
    {
        if (!BisaMenjawab || daun < 0 || frameBantuan == Time.frameCount)
        {
            return;
        }
        frameBantuan = Time.frameCount;
        tingkatBantuan = Mathf.Min(tingkatBantuan + 1, 2);
        AturBantuan();
    }

    private void AturBantuan()
    {
        bool tunjukkanBayangan = daunPetunjuk >= 0 && tingkatBantuan == 2;
        bingkaiBayangan.gameObject.SetActive(tunjukkanBayangan);
        bingkaiContoh.anchoredPosition = new Vector2(tunjukkanBayangan ? -58f : 0f, 26f);
        if (daunPetunjuk >= 0 && tingkatBantuan > 0)
        {
            pesan.text = tunjukkanBayangan ? "Bandingkan bayangan daun dengan pilihan di bawah." : PetunjukBentuk[daunPetunjuk];
        }
    }

    internal void Tepat(int daun, int jumlahCocok, bool masihAdaDaun)
    {
        judul.text = $"Kelinci  |  Cocok {jumlahCocok}/{ikon.Length}";
        pesan.text = "Tepat! Satu buah pinus muncul di dekat Kelinci.";
        siluet[daun].color = Color.white;
        foreach (Button tombol in kartu)
        {
            tombol.interactable = false;
        }

        labelLanjut.text = masihAdaDaun ? "Daun berikutnya" : jumlahCocok == ikon.Length ? "Ambil pinus" : "Kembali ke kebun";
        bantuan.gameObject.SetActive(false);
        lanjut.gameObject.SetActive(true);
        lanjut.Select();
    }

    internal void Tutup() => layar.SetActive(false);

    internal void AturUlangBantuan() => daunPetunjuk = -1;
}
