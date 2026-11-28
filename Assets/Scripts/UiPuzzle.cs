using System;
using UnityEngine;
using UnityEngine.UI;

internal static class UiPuzzle
{
    private static Font font;

    internal static readonly Color Kertas = new Color32(250, 243, 216, 255);
    internal static readonly Color Tinta = new Color32(34, 62, 47, 255);
    internal static readonly Color Kartu = new Color32(232, 227, 194, 255);
    internal static readonly Color Hijau = new Color32(193, 224, 172, 255);
    internal static readonly Color Kuning = new Color32(255, 212, 126, 255);
    internal static readonly Color Putih = new Color32(255, 251, 234, 255);

    internal static Text BuatPetunjuk(Canvas canvas, string nama, float lebar)
    {
        var instruksi = Kotak(nama, canvas.transform, new Color32(28, 54, 39, 235), new Vector2(lebar, 48), Vector2.zero);
        instruksi.anchorMin = instruksi.anchorMax = new Vector2(.5f, 0f);
        instruksi.anchoredPosition = new Vector2(0, 45);
        instruksi.GetComponent<Image>().raycastTarget = false;
        Text teks = Teks("Petunjuk", instruksi, string.Empty, 20, new Vector2(lebar - 24, 44), Vector2.zero, Putih);
        instruksi.gameObject.SetActive(false);
        return teks;
    }

    internal static void TampilkanPetunjuk(Text label, string teks)
    {
        if (label.text != teks)
        {
            label.text = teks;
            label.transform.parent.gameObject.SetActive(teks.Length > 0);
        }
    }

    internal static RectTransform BuatLatar(Canvas canvas, string nama)
    {
        var latar = Kotak(nama, canvas.transform, new Color32(15, 32, 23, 188), Vector2.zero, Vector2.zero);
        latar.anchorMin = Vector2.zero;
        latar.anchorMax = Vector2.one;
        latar.offsetMin = latar.offsetMax = Vector2.zero;
        return latar;
    }

    internal static RectTransform KartuDunia(string nama, Transform induk, Vector3 posisi, Vector2 ukuran, Color warna)
    {
        var obj = new GameObject(nama, typeof(RectTransform), typeof(Canvas));
        var rect = (RectTransform)obj.transform;
        rect.SetParent(induk, false);
        rect.position = posisi;
        rect.localScale = Vector3.one * .012f;
        rect.sizeDelta = ukuran;
        obj.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        var kartu = Kotak("Latar", rect, warna, ukuran, Vector2.zero);
        kartu.GetComponent<Image>().raycastTarget = false;
        return kartu;
    }

    private static RectTransform Ukur(GameObject objek, Transform induk, Vector2 ukuran, Vector2 posisi)
    {
        objek.transform.SetParent(induk, false);
        var rect = (RectTransform)objek.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.sizeDelta = ukuran;
        rect.anchoredPosition = posisi;
        return rect;
    }

    internal static RectTransform Kotak(string nama, Transform induk, Color warna, Vector2 ukuran, Vector2 posisi)
    {
        var obj = new GameObject(nama, typeof(RectTransform), typeof(Image));
        obj.GetComponent<Image>().color = warna;
        return Ukur(obj, induk, ukuran, posisi);
    }

    internal static Text Teks(string nama, Transform induk, string isi, int ukuranFont, Vector2 ukuran, Vector2 posisi, Color? warna = null)
    {
        var obj = new GameObject(nama, typeof(RectTransform), typeof(Text));
        Ukur(obj, induk, ukuran, posisi);
        var teks = obj.GetComponent<Text>();
        teks.font = font ??= Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        teks.fontSize = ukuranFont;
        teks.fontStyle = FontStyle.Bold;
        teks.alignment = TextAnchor.MiddleCenter;
        teks.color = warna ?? Tinta;
        teks.raycastTarget = false;
        teks.text = isi;
        return teks;
    }

    internal static RawImage Gambar(string nama, Transform induk, Vector2 ukuran, Vector2 posisi)
    {
        var obj = new GameObject(nama, typeof(RectTransform), typeof(RawImage));
        Ukur(obj, induk, ukuran, posisi);
        var result = obj.GetComponent<RawImage>();
        result.raycastTarget = false;
        return result;
    }

    internal static Button Tombol(string nama, Transform induk, Color warna, Vector2 ukuran, Vector2 posisi, Action klik)
    {
        RectTransform rect = Kotak(nama, induk, Color.white, ukuran, posisi);
        var tombol = rect.gameObject.AddComponent<Button>();
        tombol.targetGraphic = rect.GetComponent<Image>();
        var warnaTombol = tombol.colors;
        warnaTombol.normalColor = warna;
        warnaTombol.highlightedColor = Kuning;
        warnaTombol.selectedColor = Kuning;
        warnaTombol.pressedColor = Hijau;
        tombol.colors = warnaTombol;
        tombol.onClick.AddListener(() => klik());
        return tombol;
    }
}
