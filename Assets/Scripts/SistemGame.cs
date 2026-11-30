using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public sealed class SistemGame : MonoBehaviour
{
    [SerializeField] private KarakterJalan pemain;
    [SerializeField] private Transform lingkungan;
    [SerializeField] private float batasJatuh = -2f;
    [SerializeField, Min(0f)] private float jedaRespawn = 1.25f;
    [SerializeField] private Text hud;
    [FormerlySerializedAs("layarMenang")]
    [SerializeField] private LayarHasilRonde layarHasil;
    [SerializeField] private MusuhArena musuh;
    [SerializeField] private JembatanBerang jembatan;
    [SerializeField] private KebunKelinci kebun;
    [SerializeField] private BukitBurungHantu bukit;
    [SerializeField] private GameObject[] penandaJalur;
    [SerializeField] private Texture2D[] ikonJalur;
    [SerializeField] private Transform[] tandaPemandu;
    [SerializeField, Min(1)] private int hpMaksimum = 3;
    [SerializeField, Min(0.02f)] private float jedaDamage = 1f;

    private TembakanPemain tembakan;
    private AudioArena audioArena;
    private NavigasiScene navigasi;
    private Koin[] koinArena;
    private ZonaRintangan[] zona;
    private KameraOrbit kameraArena;
    private Text tujuanHud;
    private RawImage ikonHud;
    private Vector3[] posisiTandaPemandu;
    private GameObject pilihanPesta;
    private Vector3 posisiAwal;
    private Quaternion rotasiAwal;
    private enum StatusRonde { Bermain, Kalah, Menang, Pesta }
    private StatusRonde status;
    private int ronde;
    private int skor;
    private int detik;
    private int hp;
    private float waktuMulai;
    private float waktuRespawn;
    private float waktuDamageBerikutnya;

    private const int TargetPinusPesta = 10;
    private int DetikRonde => Mathf.FloorToInt(Time.time - waktuMulai);
    internal bool RondeBerjalan => ronde > 0 && status == StatusRonde.Bermain;
    internal bool SedangPesta => status == StatusRonde.Pesta;
    internal bool BisaJeda => RondeBerjalan || SedangPesta;
    internal bool JembatanSelesai => jembatan != null && skor >= jembatan.Hadiah.Length;
    internal bool KebunSelesai => kebun != null && skor >= TargetKebun;
    internal bool PunyaBukuStiker => jembatan != null && kebun != null && bukit != null;
    internal int JumlahStiker => skor >= TargetRonde ? 3 : KebunSelesai ? 2 : JembatanSelesai ? 1 : 0;
    internal Texture2D IkonStiker(int nomor) => ikonJalur != null && nomor < ikonJalur.Length ? ikonJalur[nomor] : null;
    private int TargetKebun => koinArena.Length + (kebun != null ? kebun.Hadiah.Length : 0);
    private int TargetRonde => TargetKebun + (bukit != null ? bukit.Hadiah.Length : 0);
    private int TargetPesta => bukit == null && kebun != null ? TargetPinusPesta : TargetRonde;

    private void Awake()
    {
        TryGetComponent(out audioArena);
        TryGetComponent(out navigasi);
        Debug.Log("Sistem Game Disiapkan", this);
    }

    private void Start()
    {
        posisiAwal = pemain.transform.position;
        pemain.TryGetComponent(out tembakan);
        rotasiAwal = pemain.transform.rotation;
        kameraArena = FindFirstObjectByType<KameraOrbit>();
        if (jembatan != null)
        {
            BuatTujuanHud();
            if (bukit != null)
            {
                BuatPilihanPesta();
            }
            jembatan.Siapkan(this, pemain, hud.canvas, kameraArena);
            koinArena = jembatan.Hadiah;
            kebun?.Siapkan(this, pemain, hud.canvas);
            bukit?.Siapkan(this, pemain, hud.canvas);
            if (PunyaBukuStiker)
            {
                audioArena?.SiapkanSuasana(jembatan.Pemandu, kebun.Pemandu, bukit.Gerbang);
            }
            if (tembakan != null)
            {
                tembakan.enabled = false;
            }
        }
        else
        {
            koinArena = FindObjectsByType<Koin>(FindObjectsSortMode.None);
        }
        if (tandaPemandu != null)
        {
            posisiTandaPemandu = new Vector3[tandaPemandu.Length];
            for (int i = 0; i < tandaPemandu.Length; i++)
            {
                posisiTandaPemandu[i] = tandaPemandu[i].localPosition;
            }
        }
        zona = lingkungan.GetComponentsInChildren<ZonaRintangan>();

        foreach (ZonaRintangan rintangan in zona)
        {
            Debug.Log($"Zona {rintangan.name} siap (jarak {rintangan.JarakDeteksi:0.##} m)", rintangan);
        }

        if (musuh != null)
        {
            var navigasi = lingkungan.GetComponent<NavMeshSurface>();
            navigasi.BuildNavMesh();
            musuh.Siapkan(this, pemain);
        }

        MulaiRonde();
        if (PunyaBukuStiker)
        {
            PulihkanProgres(SimpananTupi.AmbilUntukArena());
        }
    }

    private void LateUpdate()
    {
        if (tujuanHud == null || !BisaJeda)
        {
            return;
        }

        string tujuan = bukit != null && KebunSelesai ? bukit.Tujuan
            : kebun != null && JembatanSelesai ? kebun.Tujuan : jembatan.Tujuan;
        if (tujuanHud.text != tujuan)
        {
            tujuanHud.text = tujuan;
        }
        if (posisiTandaPemandu != null)
        {
            for (int i = 0; i < tandaPemandu.Length; i++)
            {
                float ayunan = Mathf.Sin(Time.time * 3.3f + i * .75f) * .10f;
                tandaPemandu[i].localPosition = posisiTandaPemandu[i] + Vector3.up * ayunan;
            }
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        if (!BisaJeda)
        {
            if (status == StatusRonde.Kalah && layarHasil == null && Time.time >= waktuRespawn)
            {
                Respawn();
            }

            return;
        }

        Vector3 posisi = pemain.transform.position;
        if (jembatan != null && (posisi.y < batasJatuh || jembatan.DiAir()))
        {
            TutupPuzzle();
            Vector3 posisiAman = jembatan.PosisiAman(posisiAwal);
            if (kebun != null)
            {
                posisiAman = kebun.PosisiAman(posisiAman);
            }
            Vector3 checkpoint = bukit != null ? bukit.PosisiAman(posisiAman) : posisiAman;
            pemain.KembaliKeAwal(checkpoint, rotasiAwal);
            kameraArena?.TempatkanSegera();
            return;
        }

        if (posisi.y < batasJatuh)
        {
            AkhiriRonde("Pemain jatuh.");
            return;
        }

        foreach (ZonaRintangan rintangan in zona)
        {
            rintangan.Periksa(posisi);
        }

        if (jembatan != null)
        {
            return;
        }

        int detikSekarang = DetikRonde;
        if (detikSekarang != detik)
        {
            detik = detikSekarang;
            PerbaruiHud();
        }
    }

    public bool CobaTambahSkor(KarakterJalan pengambil, Koin koin)
    {
        if (!RondeBerjalan || Time.timeScale == 0f || pengambil != pemain || pemain.transform.position.y < batasJatuh)
        {
            return false;
        }

        skor++;
        if (kebun != null && jembatan != null && skor == jembatan.Hadiah.Length)
        {
            kebun.BukaKebun();
        }

        audioArena?.PutarKoin();
        Debug.Log($"{koin.name} diambil. Skor: {skor}.", koin);
        if (bukit != null)
        {
            if (KebunSelesai && skor == TargetKebun)
            {
                bukit.BukaBukit();
            }

            bukit.CatatPinus(koin);
            if (skor == TargetRonde)
            {
                bukit.IzinkanMasukPesta();
            }
        }
        else
        {
            PeriksaMenang();
        }
        PerbaruiHud();
        if (PunyaBukuStiker)
        {
            if (skor == koinArena.Length)
            {
                SimpananTupi.Simpan(PosPenyimpanan.Jembatan);
            }
            else if (skor == TargetKebun)
            {
                SimpananTupi.Simpan(PosPenyimpanan.Kebun);
            }
            else if (skor == TargetRonde)
            {
                SimpananTupi.Simpan(PosPenyimpanan.Bukit);
            }
        }
        return true;
    }

    public void CobaBeriDamage(MusuhArena penyerang)
    {
        if (!RondeBerjalan || Time.timeScale == 0f || penyerang != musuh || Time.time < waktuDamageBerikutnya
            || pemain.transform.position.y < batasJatuh)
        {
            return;
        }

        hp--;
        audioArena?.PutarPemainTerkena();
        waktuDamageBerikutnya = Time.time + jedaDamage;
        Debug.Log($"Pemain terkena {penyerang.name}. HP: {hp}/{hpMaksimum}.", pemain);

        if (hp == 0)
        {
            AkhiriRonde("HP pemain habis.");
            return;
        }

        PerbaruiHud();
    }

    private void AkhiriRonde(string penyebab)
    {
        HentikanRonde(StatusRonde.Kalah);
        waktuRespawn = Time.time + jedaRespawn;
        Debug.Log($"{penyebab} Kamu kalah. Ronde {ronde}, skor {skor}, waktu {detik} detik.", this);
        PerbaruiHud();
    }

    private void PeriksaMenang()
    {
        if (status != StatusRonde.Bermain || pemain.transform.position.y < batasJatuh
            || layarHasil == null || skor != TargetRonde || bukit != null
            || (jembatan == null && (musuh == null || musuh.HP != 0)))
        {
            return;
        }

        HentikanRonde(StatusRonde.Menang);
        Debug.Log($"Kamu menang. Ronde {ronde}, skor {skor}, waktu {detik} detik.", this);
    }

    public void MainLagi()
    {
        if (status != StatusRonde.Bermain && (!SedangPesta || Time.timeScale > 0f) && navigasi?.SedangMemuat != true)
        {
            Respawn();
        }
    }

    internal void SelesaikanPesta()
    {
        if (bukit != null && RondeBerjalan && skor == TargetRonde)
        {
            detik = DetikRonde;
            status = StatusRonde.Pesta;
            TampilkanPilihanPesta(true);
            audioArena?.AturMusikPesta(true);
            SimpananTupi.Simpan(bukit.TopiDipakai ? PosPenyimpanan.Topi : PosPenyimpanan.Pesta);
            Debug.Log($"Pesta Hutan selesai. Ronde {ronde}, {skor} pinus, {detik} detik. Tupi bisa menjelajah.", this);
        }
    }

    internal void PutarSambutanPesta() => audioArena?.PutarSambutanPesta();
    internal void PutarLetupanPesta() => audioArena?.PutarLetupanPesta();
    internal void BunyiInteraksi() => PutarBunyiMisi(BunyiMisi.Interaksi);
    internal void PutarBunyiMisi(BunyiMisi bunyi) => audioArena?.PutarMisi(bunyi);
    internal void CatatTopiPesta() => SimpananTupi.Simpan(PosPenyimpanan.Topi);

    internal void TampilkanPilihanPesta(bool tampil)
    {
        if (pilihanPesta != null)
        {
            pilihanPesta.SetActive(SedangPesta && tampil);
        }
    }

    internal bool TutupPuzzle()
    {
        bool ditutup = jembatan != null && jembatan.TutupPanel();
        ditutup = (kebun != null && kebun.TutupPanel()) || ditutup;
        return (bukit != null && bukit.TutupPanel()) || ditutup;
    }

    private void HentikanRonde(StatusRonde hasil)
    {
        detik = DetikRonde;
        status = hasil;
        TutupPuzzle();
        if (tujuanHud != null)
        {
            tujuanHud.transform.parent.gameObject.SetActive(false);
        }
        pemain.enabled = false;
        if (tembakan != null)
        {
            tembakan.enabled = false;
        }

        musuh?.Hentikan();

        foreach (ZonaRintangan rintangan in zona)
        {
            rintangan.HapusDeteksi();
        }

        string judulPuzzle = bukit != null ? "Pesta Hutan Dimulai!" : kebun != null ? "Kebun Selesai!" : jembatan != null ? "Jembatan Selesai!" : null;
        string sambutan = bukit != null ? "Selamat datang di pesta, Tupi!" : null;
        layarHasil?.Tampilkan(hasil == StatusRonde.Menang, skor, TargetPesta, FormatWaktu(detik), judulPuzzle, sambutan);
    }

    private void Respawn()
    {
        pemain.KembaliKeAwal(posisiAwal, rotasiAwal);
        if (tembakan != null && jembatan == null)
        {
            tembakan.enabled = true;
        }

        kameraArena?.TempatkanSegera();

        if (jembatan != null)
        {
            jembatan.Ulang();
            kebun?.Ulang();
            bukit?.Ulang();
        }
        else
        {
            foreach (Koin koin in koinArena)
            {
                koin.Pulihkan();
            }
        }

        musuh?.KembaliKeAwal();
        Debug.Log($"Pemain respawn di {posisiAwal}. Buah pinus dipulihkan.", pemain);
        MulaiRonde();
    }

    private void MulaiRonde()
    {
        ronde++;
        status = StatusRonde.Bermain;
        audioArena?.AturMusikPesta(false);
        layarHasil?.Sembunyikan();
        TampilkanPilihanPesta(false);
        if (tujuanHud != null)
        {
            tujuanHud.transform.parent.gameObject.SetActive(true);
        }
        skor = 0;
        detik = 0;
        hp = hpMaksimum;
        waktuMulai = Time.time;
        waktuDamageBerikutnya = waktuMulai;
        Debug.Log($"Ronde {ronde} dimulai. Skor, timer, dan HP direset.", this);
        PerbaruiHud();
    }

    private void PulihkanProgres(PosPenyimpanan pos)
    {
        if (pos == PosPenyimpanan.Awal)
        {
            return;
        }

        jembatan.PulihkanSelesai();
        kebun.BukaKebun();
        skor = koinArena.Length;
        Vector3 tujuan = kebun.TitikAman.position;
        if (pos >= PosPenyimpanan.Kebun)
        {
            kebun.PulihkanSelesai();
            bukit.BukaBukit();
            skor = TargetKebun;
            tujuan = bukit.TitikAman.position;
        }
        if (pos >= PosPenyimpanan.Bukit)
        {
            bool sudahPesta = pos >= PosPenyimpanan.Pesta;
            bukit.PulihkanSelesai(sudahPesta, pos == PosPenyimpanan.Topi);
            skor = TargetRonde;
            // The gate faces the entrance from the west.
            tujuan = bukit.Gerbang.TransformPoint(new Vector3(sudahPesta ? 2.6f : -2f, 0f, 0f));
            tujuan.y = posisiAwal.y;
            if (sudahPesta)
            {
                status = StatusRonde.Pesta;
                TampilkanPilihanPesta(true);
                audioArena?.AturMusikPesta(true);
            }
        }
        pemain.KembaliKeAwal(tujuan, rotasiAwal);
        kameraArena?.TempatkanSegera();
        PerbaruiHud();
    }

    internal void CatatMusuhTerkena()
    {
        audioArena?.PutarMusuhTerkena();
        PeriksaMenang();
        PerbaruiHud();
    }

    private static string FormatWaktu(int durasi)
    {
        return $"{durasi / 60:00}:{durasi % 60:00}";
    }

    private void BuatPilihanPesta()
    {
        var kartu = UiPuzzle.Kotak("Pilihan Pesta Hutan", hud.canvas.transform, UiPuzzle.Kertas,
            new Vector2(362, 58), Vector2.zero);
        kartu.anchorMin = kartu.anchorMax = new Vector2(.5f, 0f);
        kartu.anchoredPosition = new Vector2(0f, 43f);
        kartu.GetComponent<Image>().raycastTarget = false;
        Button ulang = UiPuzzle.Tombol("Main Lagi", kartu, UiPuzzle.Hijau, new Vector2(158, 42), new Vector2(-84, 0), MainLagi);
        UiPuzzle.Teks("Nama", ulang.transform, "Main Lagi", 18, new Vector2(150, 38), Vector2.zero);
        Button menu = UiPuzzle.Tombol("Menu Utama", kartu, UiPuzzle.Putih, new Vector2(158, 42), new Vector2(84, 0), KembaliDariPesta);
        UiPuzzle.Teks("Nama", menu.transform, "Menu Utama", 18, new Vector2(150, 38), Vector2.zero);
        kartu.gameObject.AddComponent<KlikTombolGameView>().AturTombol(ulang, menu);
        pilihanPesta = kartu.gameObject;
        pilihanPesta.SetActive(false);
    }

    private void KembaliDariPesta()
    {
        if (SedangPesta && Time.timeScale > 0f)
        {
            navigasi?.KembaliKeMenu();
        }
    }

    private void BuatTujuanHud()
    {
        const float lebar = 318;
        var kartu = UiPuzzle.Kotak("Tujuan aktif", hud.canvas.transform, UiPuzzle.Kertas,
            new Vector2(lebar, 64), Vector2.zero);
        kartu.SetSiblingIndex(hud.transform.GetSiblingIndex() + 1);
        kartu.anchorMin = kartu.anchorMax = new Vector2(0f, 1f);
        kartu.pivot = new Vector2(0f, 1f);
        kartu.anchoredPosition = new Vector2(20f, -79f);
        kartu.GetComponent<Image>().raycastTarget = false;
        ikonHud = UiPuzzle.Gambar("Ikon tujuan", kartu, new Vector2(48, 48), new Vector2(-124, 0));
        ikonHud.gameObject.SetActive(false);
        UiPuzzle.Teks("Judul", kartu, "TUJUAN SEKARANG", 12, new Vector2(lebar - 76, 18),
            new Vector2(26f, 18f)).alignment = TextAnchor.MiddleLeft;
        tujuanHud = UiPuzzle.Teks("Tujuan", kartu, string.Empty, 17, new Vector2(lebar - 76, 40),
            new Vector2(26f, -9f));
        tujuanHud.alignment = TextAnchor.MiddleLeft;
    }

    private void PerbaruiHud()
    {
        if (hud != null)
        {
            if (jembatan != null)
            {
                int tahapJalur = kebun != null && JembatanSelesai ? 1 : 0;
                string kawasan = tahapJalur == 1 ? "Kebun Kelinci" : "Jembatan Berang-Berang";
                if (bukit != null && KebunSelesai)
                {
                    tahapJalur = skor == TargetRonde ? 3 : 2;
                    kawasan = tahapJalur == 3 ? "Pesta Hutan" : "Bukit Burung Hantu";
                }
                if (penandaJalur != null)
                {
                    for (int i = 0; i < penandaJalur.Length; i++)
                    {
                        penandaJalur[i].SetActive(i == tahapJalur);
                    }
                }
                ikonHud.texture = ikonJalur != null && tahapJalur < ikonJalur.Length ? ikonJalur[tahapJalur] : null;
                ikonHud.gameObject.SetActive(ikonHud.texture != null);
                hud.text = $"{kawasan}\nBuah Pinus  {skor}/{TargetPesta}";
                return;
            }

            string baris = System.Environment.NewLine;
            hud.text = $"HP  {hp}/{hpMaksimum}{baris}Pinus  {skor}/{koinArena.Length}{baris}Waktu  {FormatWaktu(detik)}";
            if (musuh != null)
            {
                hud.text += $"{baris}Musuh  {musuh.HP}/{musuh.HPMaksimum}";
            }

            if (status == StatusRonde.Kalah && layarHasil == null)
            {
                hud.text += baris + "Kamu kalah";
            }
        }
    }
}
