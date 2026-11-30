using System;
using UnityEngine;
using UnityEngine.UI;
using static UiPuzzle;

internal sealed class PanelPolaJembatan
{
    private enum Simbol { Daun, Jamur, Bunga }
    private static readonly string[] NamaSimbol = { "Daun", "Jamur", "Bunga" };

    private static readonly Simbol[][] Urutan =
    {
        new[] { Simbol.Daun, Simbol.Jamur, Simbol.Daun, Simbol.Jamur },
        new[] { Simbol.Jamur, Simbol.Jamur, Simbol.Bunga, Simbol.Jamur, Simbol.Jamur },
        new[] { Simbol.Bunga, Simbol.Daun, Simbol.Jamur, Simbol.Bunga, Simbol.Daun }
    };

    private static readonly Simbol[] Jawaban = { Simbol.Daun, Simbol.Bunga, Simbol.Jamur };
    private static readonly string[] Petunjuk =
    {
        "Coba lihat dua gambar pertama. Polanya berulang.",
        "Setelah dua jamur, lihat gambar ketiga.",
        "Lihat tiga gambar pertama. Gambar terakhir mana yang belum muncul lagi?"
    };

    private readonly Texture2D[] ikon;
    private readonly GameObject layar;
    private readonly Text petunjukArena;
    private readonly Text judul;
    private readonly Text pesan;
    private readonly Button[] pilihan = new Button[NamaSimbol.Length];
    private readonly Button lanjut;
    private readonly Button bantuan;
    private readonly Text labelLanjut;
    private readonly RectTransform[] petak = new RectTransform[6];
    private readonly RawImage[] gambar = new RawImage[6];
    private readonly Text[] tandaTanya = new Text[6];
    private readonly Outline[] garisPetak = new Outline[6];
    private int nomorPola = -1;
    private int tingkatBantuan;
    private int frameBantuan = -1;

    internal bool Terbuka => layar.activeSelf;
    internal bool MenungguLanjut => Terbuka && lanjut.gameObject.activeSelf;

    internal PanelPolaJembatan(Canvas canvas, Texture2D[] gambarSimbol, Action<int> jawab, Action berikutnya,
        Action tutup, Action bunyi)
    {
        ikon = gambarSimbol;
        petunjukArena = BuatPetunjuk(canvas, "Petunjuk Jembatan", 640);
        var latar = BuatLatar(canvas, "Pola Jembatan");
        layar = latar.gameObject;
        var panel = Kotak("Kartu pola", latar, Kertas, new Vector2(640, 398), Vector2.zero);

        judul = Teks("Judul", panel, string.Empty, 32, new Vector2(550, 46), new Vector2(0, 148));
        Teks("Pertanyaan", panel, "Gambar apa yang muncul berikutnya?", 22, new Vector2(560, 36), new Vector2(0, 105));
        pesan = Teks("Pesan", panel, string.Empty, 20, new Vector2(560, 52), new Vector2(0, -39));
        for (int i = 0; i < petak.Length; i++)
        {
            petak[i] = Kotak($"Petak {i + 1}", panel, Kartu, new Vector2(72, 72), Vector2.zero);
            garisPetak[i] = petak[i].gameObject.AddComponent<Outline>();
            garisPetak[i].effectColor = Tinta;
            garisPetak[i].effectDistance = new Vector2(3f, 3f);
            gambar[i] = Gambar("Simbol", petak[i], new Vector2(58, 58), Vector2.zero);
            tandaTanya[i] = Teks("Tanda tanya", petak[i], "?", 38, new Vector2(72, 72), Vector2.zero);
        }

        for (int i = 0; i < pilihan.Length; i++)
        {
            int indeks = i;
            pilihan[i] = Tombol(NamaSimbol[i], panel, Putih, new Vector2(156, 74), new Vector2((i - 1) * 171, -109), () => jawab(indeks));
            var card = pilihan[i].transform;
            Gambar("Ikon", card, new Vector2(47, 47), new Vector2(-45, 0)).texture = ikon[i];
            Teks("Nama", card, NamaSimbol[i], 21, new Vector2(97, 50), new Vector2(22, 0));
        }

        lanjut = Tombol("Berikutnya", panel, Hijau, new Vector2(224, 52), new Vector2(0, -109), berikutnya, bunyi);
        labelLanjut = Teks("Nama", lanjut.transform, "Berikutnya", 22, new Vector2(224, 52), Vector2.zero);
        bantuan = Tombol("Petunjuk", panel, Putih, new Vector2(126, 34), new Vector2(-73, -169), BeriPetunjuk, bunyi);
        Teks("Nama", bantuan.transform, "Petunjuk", 16, new Vector2(126, 34), Vector2.zero);
        Button kembali = Tombol("Tutup", panel, Kartu, new Vector2(106, 34), new Vector2(62, -169), tutup, bunyi);
        Teks("Nama", kembali.transform, "Tutup", 16, new Vector2(106, 34), Vector2.zero);

        layar.AddComponent<KlikTombolGameView>().AturTombol(pilihan[0], pilihan[1], pilihan[2], lanjut, bantuan, kembali);
        layar.SetActive(false);
    }

    internal void AturPetunjuk(string teks) => TampilkanPetunjuk(petunjukArena, teks);

    internal void Buka(int nomor)
    {
        if (nomor != nomorPola)
        {
            tingkatBantuan = 0;
        }
        nomorPola = nomor;
        layar.transform.SetAsLastSibling();
        layar.SetActive(true);
        judul.text = $"Berang-Berang  ·  Pola {nomor + 1}/{Urutan.Length}";
        pesan.text = nomor == 0 ? "Bantu aku memasang papan untuk menyeberang!" : "Ayo pasang papan berikutnya.";
        lanjut.gameObject.SetActive(false);
        bantuan.gameObject.SetActive(true);
        foreach (Button tombol in pilihan)
        {
            tombol.gameObject.SetActive(true);
        }

        Simbol[] urutan = Urutan[nomor];
        for (int i = 0; i < petak.Length; i++)
        {
            petak[i].gameObject.SetActive(i <= urutan.Length);
            petak[i].anchoredPosition = new Vector2((i - urutan.Length * .5f) * 84f, 44);
            bool kosong = i == urutan.Length;
            tandaTanya[i].gameObject.SetActive(kosong);
            gambar[i].gameObject.SetActive(!kosong);
            petak[i].GetComponent<Image>().color = kosong ? Kuning : Kartu;
            if (i < urutan.Length)
            {
                gambar[i].texture = ikon[(int)urutan[i]];
            }
        }

        AturBantuan();
        pilihan[0].Select();
    }

    internal bool JawabanBenar(int tahap, int jawaban) => jawaban == (int)Jawaban[tahap];

    internal void BeriPetunjuk()
    {
        if (!Terbuka || MenungguLanjut || frameBantuan == Time.frameCount)
        {
            return;
        }
        frameBantuan = Time.frameCount;
        tingkatBantuan = Mathf.Min(tingkatBantuan + 1, 2);
        AturBantuan();
    }

    private void AturBantuan()
    {
        if (tingkatBantuan > 0)
        {
            pesan.text = tingkatBantuan == 1 ? Petunjuk[nomorPola]
                : "Ulangi kelompok yang bergaris tebal. Gambar mana yang masih kurang?";
        }
        int panjangPola = nomorPola == 0 ? 2 : 3;
        for (int i = 0; i < garisPetak.Length; i++)
        {
            garisPetak[i].enabled = tingkatBantuan == 2 && i < panjangPola;
        }
    }

    internal void BeriUmpanBalik(bool selesai)
    {
        int kosong = Urutan[nomorPola].Length;
        gambar[kosong].texture = ikon[(int)Jawaban[nomorPola]];
        gambar[kosong].gameObject.SetActive(true);
        tandaTanya[kosong].gameObject.SetActive(false);
        petak[kosong].GetComponent<Image>().color = Hijau;

        pesan.text = selesai ? "Jembatan siap! Ayo ambil ketiga buah pinus." : "Tepat! Satu papan sudah terpasang.";
        foreach (Button tombol in pilihan)
        {
            tombol.gameObject.SetActive(false);
        }

        labelLanjut.text = selesai ? "Ke jembatan" : "Berikutnya";
        bantuan.gameObject.SetActive(false);
        lanjut.gameObject.SetActive(true);
        lanjut.Select();
    }

    internal void Tutup() => layar.SetActive(false);

    internal void AturUlangBantuan() => nomorPola = -1;
}
