using System;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class KebunKelinci : MonoBehaviour
{
    [SerializeField] private GameObject kawasan;
    [SerializeField] private Transform kelinci;
    [SerializeField] private Transform titikAman;
    [SerializeField] private Transform[] daun;
    [SerializeField] private Koin[] hadiah;
    [SerializeField] private Texture2D[] ikonDaun;

    private const float JarakBicara = 3.2f;
    private const float JarakAmbil = 1.7f;
    private SistemGame sistem;
    private KarakterJalan pemain;
    private PanelCocokDaun panel;
    private Camera kamera;
    private Transform[] gambarDunia;
    private bool[] ditemukan;
    private bool[] cocok;
    private int jumlahDaun;
    private int jumlahCocok;
    private int daunDiPapan = -1;
    private int frameInteraksi = -1;
    private bool pernahSampai;
    private bool pernahBicara;

    internal Koin[] Hadiah => hadiah;
    internal Transform Pemandu => kelinci;
    internal Transform TitikAman => titikAman;
    internal string Tujuan
    {
        get
        {
            if (!pernahBicara)
            {
                return pernahSampai ? "Bicara dengan Kelinci" : "Ikuti penanda kuning ke Kelinci";
            }
            if (jumlahCocok == daun.Length)
            {
                return "Ambil pinus di dekat Kelinci";
            }
            if (jumlahDaun > jumlahCocok)
            {
                return "Cocokkan daun di papan Kelinci";
            }
            foreach (Koin pinus in hadiah)
            {
                if (pinus.gameObject.activeSelf)
                {
                    return "Ambil pinus di dekat Kelinci";
                }
            }
            return "Cari daun di kebun";
        }
    }
    private bool DapatBermain => sistem != null && kawasan.activeSelf && sistem.RondeBerjalan && !sistem.KebunSelesai && Time.timeScale > 0f;

    internal void Siapkan(SistemGame pengelola, KarakterJalan karakter, Canvas canvas)
    {
        sistem = pengelola;
        pemain = karakter;
        kamera = Camera.main;
        ditemukan = new bool[daun.Length];
        cocok = new bool[daun.Length];
        gambarDunia = new Transform[daun.Length];
        panel = new PanelCocokDaun(canvas, ikonDaun, Jawab, Lanjut, () => TutupPanel(), sistem.BunyiInteraksi);

        for (int i = 0; i < daun.Length; i++)
        {
            var visual = new GameObject("Ikon daun", typeof(RectTransform), typeof(Canvas));
            var rect = (RectTransform)visual.transform;
            rect.SetParent(daun[i], false);
            rect.localPosition = Vector3.up * .23f;
            rect.localScale = Vector3.one * .013f;
            rect.sizeDelta = new Vector2(70, 70);
            visual.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            var badge = UiPuzzle.Kotak("Penanda", rect, UiPuzzle.Kertas, new Vector2(64, 64), Vector2.zero);
            UiPuzzle.Gambar("Bentuk daun", badge, new Vector2(57, 57), Vector2.zero).texture = ikonDaun[i];
            gambarDunia[i] = rect;
        }

        Ulang();
    }

    internal void BukaKebun()
    {
        kawasan.SetActive(true);
    }

    internal void PulihkanSelesai()
    {
        BukaKebun();
        pernahBicara = pernahSampai = true;
        jumlahDaun = jumlahCocok = daun.Length;
        for (int i = 0; i < daun.Length; i++)
        {
            ditemukan[i] = cocok[i] = true;
        }
    }

    internal void Ulang()
    {
        TutupPanel();
        panel.AturUlangBantuan();
        kawasan.SetActive(false);
        pernahSampai = false;
        pernahBicara = false;
        jumlahDaun = jumlahCocok = 0;
        daunDiPapan = -1;
        Array.Clear(ditemukan, 0, ditemukan.Length);
        Array.Clear(cocok, 0, cocok.Length);
        for (int i = 0; i < daun.Length; i++)
        {
            daun[i].gameObject.SetActive(false);
            hadiah[i].gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (panel == null)
        {
            return;
        }

        if (!DapatBermain)
        {
            panel.AturPetunjuk(string.Empty);
            return;
        }

        if (Input.GetKeyDown(KeyCode.E) || Keyboard.current?.eKey.wasPressedThisFrame == true)
        {
            Interaksi();
        }

        bool dekatKelinci = Dekat(kelinci, JarakBicara);
        pernahSampai |= dekatKelinci;
        string teks;
        if (panel.Terbuka)
        {
            teks = string.Empty;
        }
        else if (DaunTerdekat() >= 0)
        {
            teks = "E   Ambil daun";
        }
        else if (jumlahCocok == daun.Length)
        {
            teks = "Ambil pinus yang muncul di dekat Kelinci.";
        }
        else if (dekatKelinci)
        {
            teks = "E   Bicara dengan Kelinci";
        }
        else if (!pernahBicara)
        {
            teks = "Ikuti penanda kuning ke Kebun Kelinci di seberang jembatan.";
        }
        else
        {
            teks = $"Daun ditemukan  {jumlahDaun}/{daun.Length}   |   Bawa daun ke Kelinci.";
        }

        panel.AturPetunjuk(teks);
    }

    private void LateUpdate()
    {
        if (!DapatBermain || kamera == null)
        {
            return;
        }

        foreach (Transform ikon in gambarDunia)
        {
            ikon.rotation = kamera.transform.rotation;
        }
    }

#if UNITY_EDITOR
    private bool eDitahan;

    private void OnGUI()
    {
        Event input = Event.current;
        if (input.keyCode != KeyCode.E)
        {
            return;
        }

        if (input.rawType == EventType.KeyUp)
        {
            eDitahan = false;
        }
        else if (input.rawType == EventType.KeyDown && !eDitahan)
        {
            eDitahan = true;
            Interaksi();
        }
    }

    private void OnApplicationFocus(bool fokus)
    {
        if (!fokus)
        {
            eDitahan = false;
        }
    }
#endif

    internal Vector3 PosisiAman(Vector3 cadangan) => pernahSampai ? titikAman.position : cadangan;

    internal bool TutupPanel()
    {
        if (panel == null || !panel.Terbuka)
        {
            return false;
        }

        panel.Tutup();
        pemain.AturInteraksi(false);
        return true;
    }

    private bool Dekat(Transform target, float jarak)
    {
        Vector3 jarakKeTarget = target.position - pemain.transform.position;
        return jarakKeTarget.sqrMagnitude <= jarak * jarak;
    }

    private int DaunTerdekat()
    {
        if (!pernahBicara)
        {
            return -1;
        }

        int terdekat = -1;
        float batas = JarakAmbil * JarakAmbil;
        for (int i = 0; i < daun.Length; i++)
        {
            float jarak = (daun[i].position - pemain.transform.position).sqrMagnitude;
            if (!ditemukan[i] && jarak <= batas)
            {
                terdekat = i;
                batas = jarak;
            }
        }
        return terdekat;
    }

    private void Interaksi()
    {
        if (!DapatBermain || panel.Terbuka || frameInteraksi == Time.frameCount)
        {
            return;
        }

        frameInteraksi = Time.frameCount;
        int pilihan = DaunTerdekat();
        if (pilihan >= 0)
        {
            ditemukan[pilihan] = true;
            jumlahDaun++;
            daun[pilihan].gameObject.SetActive(false);
            sistem.PutarBunyiMisi(BunyiMisi.Ambil);
            return;
        }

        if (Dekat(kelinci, JarakBicara) && jumlahCocok < daun.Length)
        {
            if (!pernahBicara)
            {
                pernahBicara = true;
                foreach (Transform bagianDaun in daun)
                {
                    bagianDaun.gameObject.SetActive(true);
                }
            }

            pemain.AturInteraksi(true);
            BukaPapan();
            sistem.BunyiInteraksi();
        }
    }

    private void BukaPapan()
    {
        daunDiPapan = -1;
        for (int i = 0; i < daun.Length; i++)
        {
            if (ditemukan[i] && !cocok[i])
            {
                daunDiPapan = i;
                break;
            }
        }

        panel.Buka(daunDiPapan, jumlahDaun, jumlahCocok, cocok);
    }

    private void Jawab(int bentuk)
    {
        if (!DapatBermain || !panel.BisaMenjawab || daunDiPapan < 0)
        {
            return;
        }

        if (bentuk != daunDiPapan)
        {
            panel.BeriPetunjuk(daunDiPapan);
            sistem.PutarBunyiMisi(BunyiMisi.CobaLagi);
            return;
        }

        cocok[bentuk] = true;
        jumlahCocok++;
        hadiah[bentuk].Pulihkan();
        sistem.PutarBunyiMisi(BunyiMisi.Tepat);
        panel.Tepat(bentuk, jumlahCocok, jumlahDaun > jumlahCocok);
        daunDiPapan = -1;
    }

    private void Lanjut()
    {
        if (!panel.MenungguLanjut)
        {
            return;
        }

        if (jumlahDaun > jumlahCocok && daunDiPapan < 0)
        {
            BukaPapan();
        }
        else
        {
            TutupPanel();
        }
    }
}
