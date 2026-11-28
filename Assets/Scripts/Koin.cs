using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public sealed class Koin : MonoBehaviour
{
    private const float KecepatanPutar = 45f;

    private SistemGame sistem;
    private Transform visual;
    private bool diambil;

    private void Awake()
    {
        sistem = FindFirstObjectByType<SistemGame>();
        visual = transform.Find("Visual");
    }

    private void Update()
    {
        if (visual != null)
        {
            visual.Rotate(Vector3.up, KecepatanPutar * Time.deltaTime, Space.World);
        }
    }

    public void Pulihkan()
    {
        diambil = false;
        gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider lainnya)
    {
        if (diambil || sistem == null || lainnya.attachedRigidbody == null)
        {
            return;
        }

        Rigidbody badan = lainnya.attachedRigidbody;
        if (badan.CompareTag("Player") && badan.TryGetComponent(out KarakterJalan pemain)
            && sistem.CobaTambahSkor(pemain, this))
        {
            diambil = true;
            gameObject.SetActive(false);
        }
    }
}
