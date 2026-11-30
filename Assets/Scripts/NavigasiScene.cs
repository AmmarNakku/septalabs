using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class NavigasiScene : MonoBehaviour
{
    public const string Menu = "Assets/ArenaKetangkasan/MenuUtama.unity";
    public const string Arena = "Assets/ArenaKetangkasan/ArenaKetangkasan.unity";

    private AsyncOperation pemuatan;
    [SerializeField] private Button tombolMulai;
    internal bool SedangMemuat => pemuatan != null;

    private void Start()
    {
        if (tombolMulai == null)
        {
            return;
        }

        var rect = (RectTransform)tombolMulai.transform;
        UiPuzzle.AturTombol(tombolMulai, UiPuzzle.Hijau);
        Transform kontrol = rect.parent.Find("Panel Kontrol");
        if (kontrol != null)
        {
            UiPuzzle.AturPanel(kontrol);
        }
        if (SimpananTupi.Terakhir == PosPenyimpanan.Awal)
        {
            return;
        }
        UiPuzzle.AturTombol(tombolMulai, UiPuzzle.Putih);
        Vector2 posisi = rect.anchoredPosition;
        float lebar = rect.sizeDelta.x * .5f - 6f;
        rect.sizeDelta = new Vector2(lebar, rect.sizeDelta.y);
        rect.anchoredPosition = posisi + Vector2.right * (lebar * .5f + 6f);
        tombolMulai.GetComponentInChildren<Text>().text = "Mulai Baru";
        Button lanjut = UiPuzzle.Tombol("Lanjutkan", rect.parent, UiPuzzle.Hijau, rect.sizeDelta,
            posisi - Vector2.right * (lebar * .5f + 6f), Lanjut);
        UiPuzzle.Teks("Nama", lanjut.transform, "Lanjutkan", 22, rect.sizeDelta, Vector2.zero);
        if (TryGetComponent(out KlikTombolGameView klik))
        {
            klik.AturTombol(lanjut, tombolMulai);
        }
        lanjut.Select();
    }

    public void Mulai()
    {
        if (!SedangMemuat)
        {
            SimpananTupi.PilihLanjut(false);
            Buka(Arena);
        }
    }

    private void Lanjut()
    {
        if (!SedangMemuat)
        {
            SimpananTupi.PilihLanjut(true);
            Buka(Arena);
        }
    }

    public void KembaliKeMenu() => Buka(Menu);

    private void Buka(string scene)
    {
        if (SedangMemuat)
        {
            return;
        }

        pemuatan = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
    }
}
