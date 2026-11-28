using UnityEngine;
using UnityEngine.UI;

public sealed class LayarHasilRonde : MonoBehaviour
{
    [SerializeField] private Text judul;
    [SerializeField] private Text ringkasan;
    [SerializeField] private Button tombolMainLagi;

    public void Tampilkan(bool menang, int skor, int jumlahPinus, string waktu, string judulPuzzle = null, string sambutan = null)
    {
        judul.text = judulPuzzle ?? (menang ? "Kamu Menang" : "Kamu Kalah");
        ringkasan.text = judulPuzzle != null
            ? $"Buah Pinus  {skor}/{jumlahPinus}\n{sambutan ?? "Terima kasih sudah membantu!"}"
            : $"Buah Pinus  {skor}/{jumlahPinus}\nWaktu  {waktu}";
        gameObject.SetActive(true);
        tombolMainLagi.Select();
    }

    public void Sembunyikan()
    {
        gameObject.SetActive(false);
    }
}
