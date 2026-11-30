using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class JembatanBerang : MonoBehaviour
{
    [SerializeField] private Transform berangBerang;
    [SerializeField] private BoxCollider air;
    [SerializeField] private Transform tepianSeberang;
    [SerializeField] private GameObject[] papan;
    [SerializeField] private Koin[] hadiah;
    [SerializeField] private Texture2D[] gambarPilihan;
    [SerializeField] private MeshCollider pijakan;
    [SerializeField] private Vector3[] profilPijakan;
    [SerializeField] private float lebarPijakan = 2.85f;
    [SerializeField] private GameObject rampSeberang;

    private const float JarakBicara = 3.4f;
    private const float JarakPanduanBicara = 2f;
    private SistemGame sistem;
    private KarakterJalan pemain;
    private KameraOrbit kamera;
    private BoxCollider badanPemain;
    private PanelPolaJembatan panel;
    private Mesh meshPijakan;
    private int tahap;
    private int frameInteraksi = -1;
    private bool amanDiSeberang;
    private bool pernahBicara;
    private Vector3 awalPanduan;
    private Vector2 sudutAwalPanduan;
    private bool sudahBerjalan;
    private bool sudahMemutarKamera;
    private bool SedangBermain => sistem != null && sistem.RondeBerjalan && Time.timeScale > 0f;

    internal Koin[] Hadiah => hadiah;
    internal Transform Pemandu => berangBerang;
    internal string Tujuan => tahap == papan.Length
        ? "Seberangi jembatan dan ambil pinus"
        : pernahBicara ? "Lengkapi pola jembatan" : "Temui Berang-Berang";

    internal void Siapkan(SistemGame pengelola, KarakterJalan karakter, Canvas canvas, KameraOrbit kameraOrbit)
    {
        sistem = pengelola;
        pemain = karakter;
        kamera = kameraOrbit;
        badanPemain = karakter.GetComponent<BoxCollider>();
        panel = new PanelPolaJembatan(canvas, gambarPilihan, Jawab, Berikutnya, () => TutupPanel(), sistem.BunyiInteraksi);
        Ulang();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Keyboard.current?.eKey.wasPressedThisFrame == true)
        {
            Interaksi();
        }

        if (panel == null)
        {
            return;
        }

        Vector3 posisi = pemain.transform.position;
        if (SedangBermain && tahap == papan.Length && Mathf.Abs(posisi.x - tepianSeberang.position.x) < 2f
            && posisi.y > 0.35f)
        {
            if (posisi.z >= tepianSeberang.position.z - 0.3f)
            {
                amanDiSeberang = true;
            }
            else if (posisi.z <= air.bounds.min.z - 0.4f)
            {
                amanDiSeberang = false;
            }
        }

        bool tampil = SedangBermain && !sistem.JembatanSelesai && !panel.Terbuka;
        panel.AturPetunjuk(tampil ? Panduan(posisi) : string.Empty);
    }

    private string Panduan(Vector3 posisi)
    {
        if (tahap == papan.Length)
        {
            return "Seberangi jembatan dan ambil buah pinus.";
        }

        if (pernahBicara)
        {
            return DekatTeman() ? "E   Lanjutkan pola bersama Berang-Berang" : "Kembali ke Berang-Berang untuk melanjutkan pola.";
        }
        sudahBerjalan |= Vector3.ProjectOnPlane(posisi - awalPanduan, Vector3.up).sqrMagnitude >= .64f;
        if (kamera != null)
        {
            Vector2 sudut = kamera.SudutPandang;
            sudahMemutarKamera |= Mathf.Abs(Mathf.DeltaAngle(sudutAwalPanduan.x, sudut.x)) >= 8f
                || Mathf.Abs(sudutAwalPanduan.y - sudut.y) >= 5f;
        }

        if (DekatTeman(JarakPanduanBicara))
        {
            return "E   Bicara dengan Berang-Berang";
        }
        if (!sudahBerjalan)
        {
            return "W A S D   Gerakkan Tupi ke arah penanda.";
        }
        if (kamera != null && !sudahMemutarKamera)
        {
            return "Tahan klik kanan dan geser mouse untuk melihat sekitar.";
        }
        return DekatTeman() ? "E   Bicara dengan Berang-Berang" : "Ikuti jejak kuning ke tepi sungai.";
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

    internal bool DiAir()
    {
        Bounds batas = badanPemain.bounds;
        Vector3 kaki = batas.center;
        kaki.y = batas.min.y + 0.025f;
        return air.bounds.Contains(kaki);
    }

    internal Vector3 PosisiAman(Vector3 awal) => amanDiSeberang ? tepianSeberang.position : awal;

    internal void PulihkanSelesai()
    {
        tahap = papan.Length;
        pernahBicara = amanDiSeberang = true;
        foreach (GameObject bagian in papan)
        {
            bagian.SetActive(true);
        }
        PerbaruiPijakan();
    }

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

    internal void Ulang()
    {
        TutupPanel();
        panel.AturUlangBantuan();
        awalPanduan = pemain.transform.position;
        sudutAwalPanduan = kamera != null ? kamera.SudutPandang : Vector2.zero;
        sudahBerjalan = sudahMemutarKamera = false;
        tahap = 0;
        amanDiSeberang = pernahBicara = false;
        for (int i = 0; i < papan.Length; i++)
        {
            papan[i].SetActive(false);
            hadiah[i].gameObject.SetActive(false);
        }
        PerbaruiPijakan();
    }

    private bool DekatTeman(float jarak = JarakBicara) =>
        (pemain.transform.position - berangBerang.position).sqrMagnitude < jarak * jarak;

    private void Interaksi()
    {
        if (SedangBermain && !panel.Terbuka && tahap < papan.Length && DekatTeman() && frameInteraksi != Time.frameCount)
        {
            frameInteraksi = Time.frameCount;
            pernahBicara = true;
            pemain.AturInteraksi(true);
            panel.Buka(tahap);
            sistem.BunyiInteraksi();
        }
    }

    private void Jawab(int pilihan)
    {
        if (!SedangBermain || !panel.Terbuka || panel.MenungguLanjut || tahap >= papan.Length)
        {
            return;
        }

        if (!panel.JawabanBenar(tahap, pilihan))
        {
            panel.BeriPetunjuk();
            sistem.PutarBunyiMisi(BunyiMisi.CobaLagi);
            return;
        }

        papan[tahap].SetActive(true);
        hadiah[tahap].Pulihkan();
        tahap++;
        PerbaruiPijakan();
        panel.BeriUmpanBalik(tahap == papan.Length);
        sistem.PutarBunyiMisi(BunyiMisi.Tepat);
    }

    private void PerbaruiPijakan()
    {
        if (pijakan == null)
        {
            return;
        }

        bool lengkap = tahap == papan.Length;
        if (rampSeberang != null)
        {
            rampSeberang.SetActive(lengkap);
        }

        // Every unlocked board shares its edge with the preceding surface.
        int jumlahBaris = tahap + (lengkap ? 3 : 2);
        var simpul = new Vector3[jumlahBaris * 2];
        var segitiga = new int[(jumlahBaris - 1) * 6];
        Vector3 setengahLebar = Vector3.right * (lebarPijakan * 0.5f);
        for (int baris = 0; baris < jumlahBaris; baris++)
        {
            int kiri = baris * 2;
            simpul[kiri] = profilPijakan[baris] - setengahLebar;
            simpul[kiri + 1] = profilPijakan[baris] + setengahLebar;
            if (baris == jumlahBaris - 1)
            {
                break;
            }

            int i = baris * 6;
            segitiga[i] = kiri;
            segitiga[i + 1] = kiri + 2;
            segitiga[i + 2] = kiri + 1;
            segitiga[i + 3] = kiri + 1;
            segitiga[i + 4] = kiri + 2;
            segitiga[i + 5] = kiri + 3;
        }

        meshPijakan ??= new Mesh { name = "Pijakan Jembatan Tupi" };
        pijakan.sharedMesh = null;
        meshPijakan.Clear();
        meshPijakan.vertices = simpul;
        meshPijakan.triangles = segitiga;
        meshPijakan.RecalculateBounds();
        pijakan.sharedMesh = meshPijakan;
    }

    private void OnDestroy()
    {
        if (meshPijakan != null)
        {
            Destroy(meshPijakan);
        }
    }

    private void Berikutnya()
    {
        if (!SedangBermain || !panel.MenungguLanjut)
        {
            return;
        }

        if (tahap == papan.Length)
        {
            TutupPanel();
        }
        else
        {
            panel.Buka(tahap);
        }
    }
}
