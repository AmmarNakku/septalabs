using System;
using UnityEngine;
using UnityEngine.UI;

internal static class UiPuzzle
{
    private static Font font;
    private static Sprite sudutBulat;

    internal static readonly Color Kertas = new Color32(250, 243, 216, 255);
    internal static readonly Color Tinta = new Color32(34, 62, 47, 255);
    internal static readonly Color Kartu = new Color32(232, 227, 194, 255);
    internal static readonly Color Hijau = new Color32(193, 224, 172, 255);
    internal static readonly Color Kuning = new Color32(255, 212, 126, 255);
    internal static readonly Color Putih = new Color32(255, 251, 234, 255);
    internal static readonly Color LatarJeda = new Color32(15, 32, 23, 188);

    internal static Text BuatPetunjuk(Canvas canvas, string nama, float lebar)
    {
        var instruksi = Kotak(nama, canvas.transform, Kertas, new Vector2(lebar, 48), Vector2.zero);
        instruksi.anchorMin = instruksi.anchorMax = new Vector2(.5f, 0f);
        instruksi.anchoredPosition = new Vector2(0, 45);
        instruksi.GetComponent<Image>().raycastTarget = false;
        Text teks = Teks("Petunjuk", instruksi, string.Empty, 20, new Vector2(lebar - 24, 44), Vector2.zero);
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
        var latar = Kotak(nama, canvas.transform, LatarJeda, Vector2.zero, Vector2.zero);
        AturPermukaan(latar.GetComponent<Image>(), LatarJeda, bulat: false);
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
        AturPermukaan(obj.GetComponent<Image>(), warna);
        return Ukur(obj, induk, ukuran, posisi);
    }

    internal static Text Teks(string nama, Transform induk, string isi, int ukuranFont, Vector2 ukuran, Vector2 posisi, Color? warna = null)
    {
        var obj = new GameObject(nama, typeof(RectTransform), typeof(Text));
        Ukur(obj, induk, ukuran, posisi);
        var teks = obj.GetComponent<Text>();
        AturTeks(teks, warna ?? Tinta);
        teks.fontSize = ukuranFont;
        teks.alignment = TextAnchor.MiddleCenter;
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

    internal static Button Tombol(string nama, Transform induk, Color warna, Vector2 ukuran, Vector2 posisi,
        Action klik, Action bunyi = null)
    {
        RectTransform rect = Kotak(nama, induk, Color.white, ukuran, posisi);
        var tombol = rect.gameObject.AddComponent<Button>();
        tombol.targetGraphic = rect.GetComponent<Image>();
        AturTombol(tombol, warna);
        tombol.onClick.AddListener(() =>
        {
            bunyi?.Invoke();
            klik();
        });
        return tombol;
    }

    internal static void AturTeks(Text teks, Color warna)
    {
        teks.font = font ??= Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        teks.fontStyle = FontStyle.Bold;
        teks.color = warna;
    }

    internal static void AturPanel(Transform panel)
    {
        if (panel.TryGetComponent(out Image bidang))
        {
            AturPermukaan(bidang, Kertas);
        }
        foreach (Text label in panel.GetComponentsInChildren<Text>(true))
        {
            AturTeks(label, Tinta);
        }
    }

    internal static void AturPermukaan(Image gambar, Color warna, bool bulat = true)
    {
        gambar.sprite = bulat ? (sudutBulat ??= BuatSudutBulat()) : null;
        gambar.type = bulat ? Image.Type.Sliced : Image.Type.Simple;
        gambar.color = warna;
    }

    internal static void AturTombol(Button tombol, Color warna)
    {
        if (tombol.targetGraphic is Image gambar)
        {
            AturPermukaan(gambar, Color.white);
        }
        tombol.transition = Selectable.Transition.ColorTint;
        var warnaTombol = tombol.colors;
        warnaTombol.normalColor = warna;
        warnaTombol.highlightedColor = Kuning;
        warnaTombol.selectedColor = Kuning;
        warnaTombol.pressedColor = new Color32(167, 206, 147, 255);
        warnaTombol.disabledColor = new Color32(228, 223, 203, 255);
        warnaTombol.colorMultiplier = 1f;
        warnaTombol.fadeDuration = .10f;
        tombol.colors = warnaTombol;
        foreach (Text label in tombol.GetComponentsInChildren<Text>(true))
        {
            AturTeks(label, Tinta);
        }
    }

    private static Sprite BuatSudutBulat()
    {
        const int sisi = 48;
        const float radius = 12f;
        var tekstur = new Texture2D(sisi, sisi, TextureFormat.RGBA32, false)
        {
            name = "Sudut bulat UI Tupi",
            wrapMode = TextureWrapMode.Clamp
        };
        var piksel = new Color32[sisi * sisi];
        for (int y = 0; y < sisi; y++)
        {
            for (int x = 0; x < sisi; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x + .5f - sisi * .5f) - (sisi * .5f - radius), 0f);
                float dy = Mathf.Max(Mathf.Abs(y + .5f - sisi * .5f) - (sisi * .5f - radius), 0f);
                byte alfa = (byte)(255 * Mathf.Clamp01(radius + .5f - Mathf.Sqrt(dx * dx + dy * dy)));
                piksel[y * sisi + x] = new Color32(255, 255, 255, alfa);
            }
        }
        tekstur.SetPixels32(piksel);
        tekstur.Apply(false, true);
        return Sprite.Create(tekstur, new Rect(0, 0, sisi, sisi), new Vector2(.5f, .5f), 100f, 0,
            SpriteMeshType.FullRect, Vector4.one * radius);
    }
}
