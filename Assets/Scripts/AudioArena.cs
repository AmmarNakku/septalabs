using UnityEngine;

internal enum BunyiMisi { Interaksi, Ambil, Tepat, CobaLagi }

[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public sealed class AudioArena : MonoBehaviour
{
    [SerializeField] private AudioClip tembakan;
    [SerializeField] private AudioClip musuhTerkena;
    [SerializeField] private AudioClip koin;
    [SerializeField] private AudioClip pemainTerkena;
    [SerializeField] private AudioClip sambutanPesta;
    [SerializeField] private AudioClip letupanPesta;
    [SerializeField] private AudioClip suaraSungai;
    [SerializeField] private AudioClip suaraBurung;
    [SerializeField] private AudioClip musikPelataran;
    [SerializeField] private AudioClip interaksiMisi;
    [SerializeField] private AudioClip ambilMisi;
    [SerializeField] private AudioClip jawabanTepat;
    [SerializeField] private AudioClip cobaLagi;

    private AudioSource sumber;
    private AudioSource pelataran;
    private readonly int[] bingkaiBunyiMisi = { -1, -1, -1, -1 };

    private void Awake()
    {
        sumber = GetComponent<AudioSource>();
    }

    public void PutarTembakan() => Putar(tembakan, 0.68f);
    public void PutarMusuhTerkena() => Putar(musuhTerkena, 0.77f);
    public void PutarKoin() => Putar(koin, 0.74f);
    public void PutarPemainTerkena() => Putar(pemainTerkena, 0.8f);
    public void PutarSambutanPesta() => Putar(sambutanPesta, 0.64f);
    public void PutarLetupanPesta() => Putar(letupanPesta, 0.62f);

    internal void PutarMisi(BunyiMisi bunyi)
    {
        int jenis = (int)bunyi;
        if (bingkaiBunyiMisi[jenis] == Time.frameCount)
        {
            return;
        }
        bingkaiBunyiMisi[jenis] = Time.frameCount;
        AudioClip klip = bunyi switch
        {
            BunyiMisi.Interaksi => interaksiMisi,
            BunyiMisi.Ambil => ambilMisi,
            BunyiMisi.Tepat => jawabanTepat,
            BunyiMisi.CobaLagi => cobaLagi,
            _ => null
        };
        Putar(klip, .70f);
    }

    internal void SiapkanSuasana(Transform sungai, Transform kebun, Transform pesta)
    {
        BuatSuasana("Gemericik sungai", sungai, suaraSungai, .30f, 17f)?.Play();
        BuatSuasana("Kicau kebun", kebun, suaraBurung, .26f, 23f)?.Play();
        pelataran = BuatSuasana("Musik pelataran", pesta, musikPelataran, .31f, 18f);
    }

    internal void AturMusikPesta(bool aktif)
    {
        if (pelataran == null)
        {
            return;
        }
        if (aktif)
        {
            pelataran.Play();
        }
        else
        {
            pelataran.Stop();
        }
    }

    private AudioSource BuatSuasana(string nama, Transform lokasi, AudioClip klip, float volume, float jarak)
    {
        if (klip == null)
        {
            return null;
        }
        var audio = new GameObject(nama, typeof(AudioSource)).GetComponent<AudioSource>();
        audio.transform.SetParent(transform, false);
        audio.transform.position = lokasi.position;
        audio.playOnAwake = false;
        audio.loop = true;
        audio.clip = klip;
        audio.volume = volume;
        audio.spatialBlend = 1f;
        audio.dopplerLevel = 0f;
        audio.rolloffMode = AudioRolloffMode.Linear;
        audio.minDistance = 3.5f;
        audio.maxDistance = jarak;
        return audio;
    }

    private void Putar(AudioClip klip, float volume)
    {
        if (klip != null)
        {
            sumber.PlayOneShot(klip, volume);
        }
    }
}
