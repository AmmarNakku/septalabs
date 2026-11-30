using UnityEngine;
using UnityEngine.UI;
#if !UNITY_EDITOR
using UnityEngine.InputSystem;
#endif

[DisallowMultipleComponent]
[RequireComponent(typeof(SistemGame), typeof(NavigasiScene))]
public sealed class JedaRonde : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button tombolLanjutkan;
    [SerializeField] private Button tombolMenu;

    private SistemGame sistem;
    private NavigasiScene navigasi;
    private GameObject bukuStiker;
    private Button tombolBuku;
    private Button tombolTutupBuku;
    private Text jumlahStiker;
    private readonly RawImage[] gambarStiker = new RawImage[3];
    private readonly Text[] labelStiker = new Text[3];
    private bool jedaAktif;
    private float skalaWaktuSebelumnya;
    private bool audioDijedaSebelumnya;

    private void Awake()
    {
        sistem = GetComponent<SistemGame>();
        navigasi = GetComponent<NavigasiScene>();
    }

    private void Start()
    {
        if (panel.TryGetComponent(out Image latarJeda))
        {
            UiPuzzle.AturPermukaan(latarJeda, UiPuzzle.LatarJeda, bulat: false);
        }
        Transform kartuJeda = tombolLanjutkan.transform.parent;
        UiPuzzle.AturPanel(kartuJeda);
        UiPuzzle.AturTombol(tombolLanjutkan, UiPuzzle.Hijau);
        if (tombolMenu != null)
        {
            UiPuzzle.AturTombol(tombolMenu, UiPuzzle.Putih);
        }
        if (!sistem.PunyaBukuStiker || tombolMenu == null)
        {
            return;
        }

        ((RectTransform)kartuJeda).sizeDelta = new Vector2(400, 340);
        ((RectTransform)tombolMenu.transform).anchoredPosition = new Vector2(0, -133);
        tombolBuku = UiPuzzle.Tombol("Buku Stiker", kartuJeda, UiPuzzle.Kuning, new Vector2(230, 46),
            new Vector2(0, -75), BukaBuku);
        UiPuzzle.Teks("Nama", tombolBuku.transform, "Buku Stiker", 20, new Vector2(222, 42), Vector2.zero);
        panel.GetComponent<KlikTombolGameView>()?.AturTombol(tombolLanjutkan, tombolBuku, tombolMenu);

        var latar = UiPuzzle.BuatLatar(tombolLanjutkan.GetComponentInParent<Canvas>(true), "Buku Stiker Tupi");
        bukuStiker = latar.gameObject;
        var buku = UiPuzzle.Kotak("Halaman", latar, UiPuzzle.Kertas, new Vector2(650, 350), Vector2.zero);
        UiPuzzle.Teks("Judul", buku, "Buku Stiker Tupi", 33, new Vector2(590, 48), new Vector2(0, 127));
        jumlahStiker = UiPuzzle.Teks("Jumlah", buku, string.Empty, 18, new Vector2(420, 32), new Vector2(0, 85));
        string[] nama = { "Berang-Berang", "Kelinci", "Burung Hantu" };
        for (int i = 0; i < nama.Length; i++)
        {
            var kartu = UiPuzzle.Kotak(nama[i], buku, UiPuzzle.Kartu, new Vector2(176, 153), new Vector2((i - 1) * 192, -8));
            gambarStiker[i] = UiPuzzle.Gambar("Stiker", kartu, new Vector2(80, 80), new Vector2(0, 23));
            gambarStiker[i].texture = sistem.IkonStiker(i);
            UiPuzzle.Teks("Nama", kartu, nama[i], 17, new Vector2(164, 26), new Vector2(0, -32));
            labelStiker[i] = UiPuzzle.Teks("Status", kartu, string.Empty, 14, new Vector2(164, 24), new Vector2(0, -55));
        }
        tombolTutupBuku = UiPuzzle.Tombol("Tutup", buku, UiPuzzle.Hijau, new Vector2(176, 42),
            new Vector2(0, -129), TutupBuku);
        UiPuzzle.Teks("Nama", tombolTutupBuku.transform, "Tutup", 19, new Vector2(168, 38), Vector2.zero);
        latar.gameObject.AddComponent<KlikTombolGameView>().AturTombol(tombolTutupBuku);
        bukuStiker.SetActive(false);
    }

    private void BukaBuku()
    {
        if (!jedaAktif || !panel.activeSelf || navigasi.SedangMemuat)
        {
            return;
        }
        int jumlah = sistem.JumlahStiker;
        jumlahStiker.text = $"{jumlah}/3 stiker terkumpul";
        for (int i = 0; i < gambarStiker.Length; i++)
        {
            gambarStiker[i].color = i < jumlah ? Color.white : new Color(.28f, .35f, .30f, .25f);
            labelStiker[i].text = i < jumlah ? "Didapat" : "Bantu teman ini";
        }
        panel.SetActive(false);
        bukuStiker.transform.SetAsLastSibling();
        bukuStiker.SetActive(true);
        tombolTutupBuku.Select();
    }

    private void TutupBuku()
    {
        bukuStiker.SetActive(false);
        panel.SetActive(true);
        tombolBuku.Select();
    }

#if UNITY_EDITOR
    private bool escDitahan;

    private void OnGUI()
    {
        Event input = Event.current;
        if (input.keyCode != KeyCode.Escape)
        {
            return;
        }

        if (input.rawType == EventType.KeyUp)
        {
            escDitahan = false;
        }
        else if (input.rawType == EventType.KeyDown && !escDitahan)
        {
            escDitahan = true;
            UbahJeda();
        }
    }

    private void OnApplicationFocus(bool fokus)
    {
        if (!fokus)
        {
            escDitahan = false;
        }
    }
#else
    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
        {
            UbahJeda();
        }
    }
#endif

    private void UbahJeda()
    {
        if (!sistem.BisaJeda || navigasi.SedangMemuat)
        {
            return;
        }

        if (jedaAktif)
        {
            if (bukuStiker != null && bukuStiker.activeSelf)
            {
                TutupBuku();
            }
            else
            {
                Lanjutkan();
            }
            return;
        }

        if (sistem.TutupPuzzle())
        {
            return;
        }

        skalaWaktuSebelumnya = Time.timeScale;
        audioDijedaSebelumnya = AudioListener.pause;
        jedaAktif = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        sistem.TampilkanPilihanPesta(false);
        panel.SetActive(true);
        tombolLanjutkan.Select();
        Debug.Log("Ronde dijeda.", this);
    }

    public void Lanjutkan()
    {
        if (!jedaAktif || navigasi.SedangMemuat)
        {
            return;
        }

        panel.SetActive(false);
        bukuStiker?.SetActive(false);
        PulihkanWaktuDanAudio();
        sistem.TampilkanPilihanPesta(true);
        Debug.Log("Ronde dilanjutkan.", this);
    }

    private void OnDisable()
    {
        if (jedaAktif)
        {
            PulihkanWaktuDanAudio();
            bukuStiker?.SetActive(false);
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }
    }

    private void PulihkanWaktuDanAudio()
    {
        Time.timeScale = skalaWaktuSebelumnya;
        AudioListener.pause = audioDijedaSebelumnya;
        jedaAktif = false;
    }
}
