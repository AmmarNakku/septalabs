using UnityEngine;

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

    private AudioSource sumber;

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

    private void Putar(AudioClip klip, float volume)
    {
        if (klip != null)
        {
            sumber.PlayOneShot(klip, volume);
        }
    }
}
