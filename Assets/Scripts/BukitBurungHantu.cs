using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class BukitBurungHantu : MonoBehaviour
{
    [SerializeField] private GameObject kawasan;
    [SerializeField] private Transform burungHantu;
    [SerializeField] private Transform titikAman;
    [SerializeField] private Transform[] petakBenar;
    [SerializeField] private Transform[] petakPembanding;
    [SerializeField] private Koin[] hadiah;
    [SerializeField] private Texture2D[] gambar;
    [SerializeField] private GameObject penghalangGerbang;
    [SerializeField] private Transform daunPintuKiri;
    [SerializeField] private Transform daunPintuKanan;
    [SerializeField] private GameObject rombonganPesta;
    [SerializeField] private Renderer[] lampionPesta;
    [SerializeField] private PestaHutan perlengkapanPesta;

    private const float JarakBicara = 3.4f;
    private const float JarakPeriksa = 2.25f;
    private const float JarakGerbang = 2.8f;
    private const float DurasiSambutan = 3.3f;
    private SistemGame sistem;
    private KarakterJalan pemain;
    private PanelPetunjukBukit panel;
    private Text petunjukArena;
    private RectTransform posisiPetunjuk;
    private Transform tandaAreaSatu;
    private Transform tandaAreaDua;
    private Camera kamera;
    private Quaternion rotasiPintuKiri;
    private Quaternion rotasiPintuKanan;
    private (Transform anggotaBadan, Vector3 posisi, Quaternion rotasi)[] lambaian;
    private Light[] cahayaLampion;
    private Material bahanLampion;
    private int tahap;
    private int frameInteraksi = -1;
    private bool pernahTiba;
    private bool pernahBicara;
    private bool gambarSudahDilihat;
    private bool menungguPinus;
    private bool pestaSiap;
    private bool gerbangTerbuka;
    private float waktuSambutan;
    private float waktuPesan;
    private string pesanSementara;

    internal Koin[] Hadiah => hadiah;
    internal Transform TitikAman => titikAman;
    internal Transform Gerbang => penghalangGerbang.transform;
    internal bool TopiDipakai => perlengkapanPesta != null && perlengkapanPesta.TopiDipakai;
    internal string Tujuan
    {
        get
        {
            if (gerbangTerbuka)
            {
                if (perlengkapanPesta != null && perlengkapanPesta.HadiahTersedia)
                {
                    return "Ambil hadiah di depan meja";
                }
                if (sistem.SedangPesta)
                {
                    return "Jelajahi hutan sesukamu";
                }
                return "Rayakan Pesta Hutan";
            }
            if (pestaSiap)
            {
                return DekatGerbang() ? "Buka gerbang Pesta Hutan" : "Ikuti penanda kuning ke Pesta Hutan";
            }
            if (menungguPinus)
            {
                return "Ambil pinus yang muncul";
            }
            if (!pernahBicara)
            {
                return "Ikuti penanda kuning ke Burung Hantu";
            }
            return gambarSudahDilihat ? "Cari tempat yang cocok dengan gambar" : "Lihat gambar petunjuk berikutnya";
        }
    }
    private bool SedangBermain => sistem != null && kawasan.activeSelf && sistem.BisaJeda && Time.timeScale > 0f;

    internal void Siapkan(SistemGame pengelola, KarakterJalan karakter, Canvas canvas)
    {
        sistem = pengelola;
        pemain = karakter;
        kamera = Camera.main;
        panel = new PanelPetunjukBukit(canvas, gambar, () => TutupPanel(), sistem.BunyiInteraksi);
        petunjukArena = UiPuzzle.BuatPetunjuk(canvas, "Petunjuk Bukit", 650);
        posisiPetunjuk = (RectTransform)petunjukArena.transform.parent;
        tandaAreaSatu = BuatTandaArea();
        tandaAreaDua = BuatTandaArea();
        rotasiPintuKiri = daunPintuKiri.localRotation;
        rotasiPintuKanan = daunPintuKanan.localRotation;
        SiapkanSambutan();
        perlengkapanPesta?.Siapkan(pemain);
        Ulang();
    }

    internal void BukaBukit() => kawasan.SetActive(true);

    internal void PulihkanSelesai(bool sudahPesta, bool punyaTopi)
    {
        BukaBukit();
        pernahTiba = pernahBicara = true;
        tahap = hadiah.Length;
        IzinkanMasukPesta();
        if (!sudahPesta)
        {
            return;
        }

        BukaGerbang(sambut: false);
        daunPintuKiri.localRotation = rotasiPintuKiri * Quaternion.Euler(0f, 95f, 0f);
        daunPintuKanan.localRotation = rotasiPintuKanan * Quaternion.Euler(0f, -95f, 0f);
        waktuSambutan = DurasiSambutan;
        AturSambutan(waktuSambutan);
        posisiPetunjuk.anchoredPosition = new Vector2(0f, 104f);
        perlengkapanPesta?.PulihkanHadiah(punyaTopi);
    }

    internal void Ulang()
    {
        TutupPanel();
        panel.AturUlangBantuan();
        AturTandaPencarian(false);
        kawasan.SetActive(false);
        tahap = 0;
        pernahTiba = pernahBicara = gambarSudahDilihat = menungguPinus = pestaSiap = gerbangTerbuka = false;
        waktuPesan = waktuSambutan = 0f;
        AturSambutan(0f);
        perlengkapanPesta?.Ulang();
        posisiPetunjuk.anchoredPosition = new Vector2(0f, 45f);
        penghalangGerbang.SetActive(true);
        rombonganPesta.SetActive(false);
        daunPintuKiri.localRotation = rotasiPintuKiri;
        daunPintuKanan.localRotation = rotasiPintuKanan;
        foreach (Koin pinus in hadiah)
        {
            pinus.gameObject.SetActive(false);
        }
    }

    internal void CatatPinus(Koin pinus)
    {
        if (menungguPinus && hadiah[tahap] == pinus)
        {
            tahap++;
            menungguPinus = false;
            gambarSudahDilihat = false;
            waktuPesan = 0f;
        }
    }

    internal void IzinkanMasukPesta()
    {
        pestaSiap = true;
        TutupPanel();
    }

    private void BukaGerbang(bool sambut = true)
    {
        gerbangTerbuka = true;
        penghalangGerbang.SetActive(false);
        rombonganPesta.SetActive(true);
        if (!sambut)
        {
            return;
        }
        sistem.PutarSambutanPesta();
        sistem.BunyiInteraksi();
        if (perlengkapanPesta != null)
        {
            perlengkapanPesta.Mulai();
            sistem.PutarLetupanPesta();
        }
        Debug.Log("Tupi membuka gerbang Pesta Hutan. Sambutan dimulai.", this);
    }

    internal Vector3 PosisiAman(Vector3 cadangan) => pernahTiba ? titikAman.position : cadangan;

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

    private void Update()
    {
        if (panel == null)
        {
            return;
        }

        if (!SedangBermain)
        {
            UiPuzzle.TampilkanPetunjuk(petunjukArena, string.Empty);
            return;
        }

        pernahTiba |= Dekat(burungHantu, JarakBicara);
        if (gerbangTerbuka && !sistem.SedangPesta)
        {
            PerbaruiPesta();
        }

        Keyboard keyboard = Keyboard.current;
        if (Input.GetKeyDown(KeyCode.E) || keyboard?.eKey.wasPressedThisFrame == true)
        {
            Interaksi(false);
        }
        else if (Input.GetKeyDown(KeyCode.Q) || keyboard?.qKey.wasPressedThisFrame == true)
        {
            Interaksi(true);
        }

        string panduan = !panel.Terbuka ? Panduan() : string.Empty;
        UiPuzzle.TampilkanPetunjuk(petunjukArena, panduan);
    }

    private Transform BuatTandaArea()
    {
        var kartu = UiPuzzle.KartuDunia("Tanda area pencarian", kawasan.transform, Vector3.zero,
            new Vector2(60, 60), UiPuzzle.Tinta);
        UiPuzzle.Teks("Tanda tanya", kartu, "?", 43, new Vector2(60, 60), Vector2.zero, UiPuzzle.Kuning);
        return kartu.parent;
    }

    private void LateUpdate()
    {
        bool tampil = sistem != null && kawasan.activeInHierarchy && sistem.RondeBerjalan
            && !pestaSiap && !menungguPinus && gambarSudahDilihat && !panel.Terbuka && panel.TunjukkanArea;
        if (tandaAreaSatu != null)
        {
            AturTandaPencarian(tampil);
        }
        if (!tampil)
        {
            return;
        }

        Quaternion rotasi = kamera != null ? kamera.transform.rotation : Quaternion.identity;
        var tinggi = Vector3.up * 1.32f;
        tandaAreaSatu.SetPositionAndRotation(petakBenar[tahap].position + tinggi, rotasi);
        tandaAreaDua.SetPositionAndRotation(petakPembanding[tahap].position + tinggi, rotasi);
    }

    private void AturTandaPencarian(bool tampil)
    {
        if (tandaAreaSatu.gameObject.activeSelf != tampil)
        {
            tandaAreaSatu.gameObject.SetActive(tampil);
            tandaAreaDua.gameObject.SetActive(tampil);
        }
    }

    private void PerbaruiPesta()
    {
        float langkah = 165f * Time.deltaTime;
        daunPintuKiri.localRotation = Quaternion.RotateTowards(daunPintuKiri.localRotation,
            rotasiPintuKiri * Quaternion.Euler(0f, 95f, 0f), langkah);
        daunPintuKanan.localRotation = Quaternion.RotateTowards(daunPintuKanan.localRotation,
            rotasiPintuKanan * Quaternion.Euler(0f, -95f, 0f), langkah);

        waktuSambutan = Mathf.Min(waktuSambutan + Time.deltaTime, DurasiSambutan);
        AturSambutan(waktuSambutan);
        if (waktuSambutan >= DurasiSambutan)
        {
            posisiPetunjuk.anchoredPosition = new Vector2(0f, 104f);
            sistem.SelesaikanPesta();
        }
    }

    private void SiapkanSambutan()
    {
        lambaian = rombonganPesta.GetComponentsInChildren<Transform>(true)
            .Where(bagian => (bagian.name == "Tangan" || bagian.name == "Sayap") && bagian.localPosition.x > 0f)
            .Select(bagian => (bagian, bagian.localPosition, bagian.localRotation))
            .ToArray();

        cahayaLampion = new Light[lampionPesta?.Length ?? 0];
        if (cahayaLampion.Length == 0)
        {
            return;
        }

        bahanLampion = new Material(lampionPesta[0].sharedMaterial);
        bahanLampion.EnableKeyword("_EMISSION");
        for (int i = 0; i < cahayaLampion.Length; i++)
        {
            Renderer lampion = lampionPesta[i];
            lampion.sharedMaterial = bahanLampion;
            var cahaya = new GameObject("Cahaya lampion", typeof(Light));
            cahaya.transform.SetParent(lampion.transform, false);
            Light lampu = cahaya.GetComponent<Light>();
            lampu.type = LightType.Point;
            lampu.range = 4.5f;
            lampu.color = new Color32(255, 200, 116, 255);
            cahayaLampion[i] = lampu;
        }
    }

    private void AturSambutan(float waktu)
    {
        float terang = Mathf.Clamp01(waktu / .45f) * (.78f + .22f * Mathf.Sin(waktu * 3.7f));
        if (bahanLampion != null)
        {
            bahanLampion.SetColor("_EmissionColor", (Color)new Color32(255, 185, 70, 255) * (terang * 1.4f));
        }
        foreach (Light lampu in cahayaLampion)
        {
            lampu.intensity = terang * 2.2f;
            lampu.enabled = waktu > 0f;
        }

        float angkat = Mathf.Clamp01(Mathf.Min(waktu, DurasiSambutan - waktu) / .36f);
        for (int i = 0; i < lambaian.Length; i++)
        {
            var (anggotaBadan, posisi, rotasi) = lambaian[i];
            float ayunan = 18f * Mathf.Sin(waktu * 11f + i * .75f);
            anggotaBadan.localPosition = posisi + new Vector3(.035f, .18f, -.02f) * angkat;
            anggotaBadan.localRotation = rotasi * Quaternion.Euler(-12f * angkat, 0f, (76f + ayunan) * angkat);
        }
    }

    private void OnDestroy()
    {
        if (bahanLampion != null)
        {
            Destroy(bahanLampion);
        }
    }

    private string Panduan()
    {
        if (gerbangTerbuka)
        {
            if (perlengkapanPesta != null && perlengkapanPesta.DekatHadiah(pemain.transform.position))
            {
                return "E   Ambil dan pakai Topi Pesta";
            }
            if (Time.time < waktuPesan && perlengkapanPesta != null && perlengkapanPesta.TopiDipakai)
            {
                return "Topi Pesta dipakai!";
            }
            return sistem.SedangPesta ? string.Empty : "Selamat datang di pesta, Tupi!";
        }

        if (pestaSiap)
        {
            return DekatGerbang() ? "E   Buka gerbang pesta" : "Ikuti penanda kuning ke gerbang pesta.";
        }

        if (menungguPinus)
        {
            return "Tepat! Ambil buah pinus yang muncul di dekatmu.";
        }

        if (Time.time < waktuPesan)
        {
            return pesanSementara;
        }

        if (Dekat(burungHantu, JarakBicara))
        {
            return pernahBicara ? "E   Minta petunjuk Burung Hantu" : "E   Bicara dengan Burung Hantu";
        }

        if (!pernahBicara)
        {
            return "Ikuti penanda kuning dari kebun ke Bukit Burung Hantu.";
        }

        if (AdaPetakDekat())
        {
            return gambarSudahDilihat ? "E   Periksa tempat ini     Q   Lihat gambar" : "Q   Lihat gambar berikutnya";
        }
        if (gambarSudahDilihat && panel.TunjukkanArea)
        {
            return "Ikuti tanda ? untuk membandingkan kedua tempat.";
        }

        return gambarSudahDilihat ? "Cari tempat yang cocok dengan gambar.   Q   Lihat lagi" : "Q   Lihat gambar berikutnya";
    }

    private bool Dekat(Transform titik, float jarak) =>
        (titik.position - pemain.transform.position).sqrMagnitude <= jarak * jarak;

    private bool DekatGerbang() => Dekat(penghalangGerbang.transform, JarakGerbang);

    private bool AdaPetakDekat()
    {
        foreach (Transform petak in petakBenar)
        {
            if (Dekat(petak, JarakPeriksa))
            {
                return true;
            }
        }

        foreach (Transform petak in petakPembanding)
        {
            if (Dekat(petak, JarakPeriksa))
            {
                return true;
            }
        }

        return false;
    }

    private void Interaksi(bool lihatGambar)
    {
        if (!SedangBermain || frameInteraksi == Time.frameCount)
        {
            return;
        }

        frameInteraksi = Time.frameCount;
        if (gerbangTerbuka)
        {
            if (!lihatGambar && perlengkapanPesta != null && perlengkapanPesta.Ambil(pemain.transform.position))
            {
                waktuPesan = Time.time + 2.4f;
                sistem.CatatTopiPesta();
                sistem.PutarBunyiMisi(BunyiMisi.Ambil);
            }
            return;
        }
        if (pestaSiap)
        {
            if (!lihatGambar && DekatGerbang())
            {
                BukaGerbang();
            }
            return;
        }
        if (panel.Terbuka || menungguPinus || tahap >= hadiah.Length)
        {
            return;
        }

        if (lihatGambar ? pernahBicara : Dekat(burungHantu, JarakBicara))
        {
            pernahBicara = gambarSudahDilihat = true;
            waktuPesan = 0f;
            pemain.AturInteraksi(true);
            panel.Buka(tahap);
            sistem.BunyiInteraksi();
            return;
        }

        if (!lihatGambar && gambarSudahDilihat && Dekat(petakBenar[tahap], JarakPeriksa))
        {
            menungguPinus = true;
            hadiah[tahap].Pulihkan();
            sistem.PutarBunyiMisi(BunyiMisi.Tepat);
        }
        else if (!lihatGambar && gambarSudahDilihat && AdaPetakDekat())
        {
            sistem.PutarBunyiMisi(BunyiMisi.CobaLagi);
            pesanSementara = "Coba lihat bentuk dan jumlahnya lagi.   Q   Lihat gambar";
            waktuPesan = Time.time + 3.5f;
        }
    }

#if UNITY_EDITOR
    private bool eDitahan;
    private bool qDitahan;

    private void OnGUI()
    {
        Event input = Event.current;
        if (input.keyCode == KeyCode.E)
        {
            BacaTombolEditor(input.rawType, ref eDitahan, false);
        }
        else if (input.keyCode == KeyCode.Q)
        {
            BacaTombolEditor(input.rawType, ref qDitahan, true);
        }
    }

    private void BacaTombolEditor(EventType jenis, ref bool ditahan, bool lihatGambar)
    {
        if (jenis == EventType.KeyUp)
        {
            ditahan = false;
        }
        else if (jenis == EventType.KeyDown && !ditahan)
        {
            ditahan = true;
            Interaksi(lihatGambar);
        }
    }

    private void OnApplicationFocus(bool fokus)
    {
        if (!fokus)
        {
            eDitahan = qDitahan = false;
        }
    }
#endif
}
