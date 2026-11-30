using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PestaHutan : MonoBehaviour
{
    [SerializeField] private Material kain;
    [SerializeField] private Material pita;
    [SerializeField] private Material emas;
    [SerializeField] private Material kertasWarna;

    private const float JarakAmbil = 1.65f;
    private static readonly Color32[] WarnaConfetti =
    {
        new Color32(255, 202, 77, 255),
        new Color32(245, 121, 150, 255),
        new Color32(95, 191, 236, 255),
        new Color32(144, 221, 140, 255),
        new Color32(204, 151, 239, 255),
        new Color32(255, 244, 202, 255)
    };

    private GameObject kotakHadiah;
    private GameObject topi;
    private ParticleSystem confetti;
    private Mesh meshKertas;
    private Mesh meshTopi;

    internal bool HadiahTersedia => kotakHadiah != null && kotakHadiah.activeSelf;
    internal bool TopiDipakai => topi != null && topi.activeSelf;

    internal void PulihkanHadiah(bool dipakai)
    {
        kotakHadiah.SetActive(!dipakai);
        topi.SetActive(dipakai);
    }

    internal void Siapkan(KarakterJalan pemain)
    {
        kotakHadiah = new GameObject("Hadiah topi pesta");
        kotakHadiah.transform.SetParent(transform, false);
        var kotak = kotakHadiah.transform;
        Bagian("Kotak", PrimitiveType.Cube, kotak, new Vector3(0, .205f, 0), new Vector3(.49f, .40f, .49f), kain);
        Bagian("Tutup", PrimitiveType.Cube, kotak, new Vector3(0, .405f, 0), new Vector3(.54f, .095f, .54f), pita);
        Bagian("Pita depan", PrimitiveType.Cube, kotak, new Vector3(0, .20f, 0), new Vector3(.09f, .4f, .505f), emas);
        Bagian("Pita samping", PrimitiveType.Cube, kotak, new Vector3(0, .20f, 0), new Vector3(.505f, .4f, .09f), emas);
        Bagian("Pita atas", PrimitiveType.Cube, kotak, new Vector3(0, .458f, 0), new Vector3(.09f, .025f, .54f), emas);
        for (int arah = -1; arah <= 1; arah += 2)
        {
            Transform simpul = Bagian("Simpul", PrimitiveType.Sphere, kotak, new Vector3(arah * .08f, .502f, 0),
                new Vector3(.17f, .065f, .09f), emas);
            simpul.localRotation = Quaternion.Euler(0, 0, arah * 18f);
        }

        BuatTopi(pemain);
        BuatConfetti();
    }

    internal void Mulai()
    {
        kotakHadiah.SetActive(true);
        confetti.Play();
        var acak = new System.Random(71);
        for (int sisi = -1; sisi <= 1; sisi += 2)
        {
            Vector3 titik = transform.TransformPoint(new Vector3(.86f, .42f, sisi * 1.88f));
            for (int i = 0; i < 54; i++)
            {
                var potongan = new ParticleSystem.EmitParams
                {
                    position = titik,
                    velocity = transform.TransformDirection(new Vector3(Acak(acak, -2.7f, 2.1f), Acak(acak, 3.1f, 5.8f),
                        -sisi * Acak(acak, -.55f, 2.7f))),
                    rotation3D = new Vector3(Acak(acak, 0f, 360f), Acak(acak, 0f, 360f), Acak(acak, 0f, 360f)),
                    startSize = Acak(acak, .075f, .155f),
                    startLifetime = Acak(acak, 1.65f, 2.65f),
                    startColor = WarnaConfetti[acak.Next(WarnaConfetti.Length)]
                };
                confetti.Emit(potongan, 1);
            }
        }
    }

    internal bool DekatHadiah(Vector3 posisi) =>
        HadiahTersedia && (posisi - transform.position).sqrMagnitude <= JarakAmbil * JarakAmbil;

    internal bool Ambil(Vector3 posisi)
    {
        if (!DekatHadiah(posisi))
        {
            return false;
        }

        PulihkanHadiah(true);
        Debug.Log("Tupi mengambil dan memakai Topi Pesta.", this);
        return true;
    }

    internal void Ulang()
    {
        kotakHadiah.SetActive(false);
        topi.SetActive(false);
        confetti.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private void BuatTopi(KarakterJalan pemain)
    {
        Transform visual = pemain.Visual != null ? pemain.Visual : pemain.transform;
        Transform kepala = visual.GetComponentsInChildren<Transform>(true).FirstOrDefault(tulang => tulang.name == "head");
        topi = new GameObject("Topi Pesta", typeof(MeshFilter), typeof(MeshRenderer));
        Vector3 posisi = kepala != null
            ? kepala.position + visual.up * .31f + visual.forward * .035f
            : visual.position + visual.up * .85f;
        topi.transform.SetPositionAndRotation(posisi, visual.rotation);
        topi.transform.SetParent(kepala != null ? kepala : visual, true);

        meshTopi = new Mesh { name = "Kerucut topi pesta" };
        const int sisi = 10;
        var vertices = new Vector3[sisi * 3];
        var triangles = new int[vertices.Length];
        for (int i = 0; i < sisi; i++)
        {
            float a = i * Mathf.PI * 2 / sisi;
            float b = (i + 1) * Mathf.PI * 2 / sisi;
            int j = i * 3;
            vertices[j] = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * .157f;
            vertices[j + 1] = new Vector3(.016f, .26f, 0);
            vertices[j + 2] = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)) * .157f;
            triangles[j] = j;
            triangles[j + 1] = j + 1;
            triangles[j + 2] = j + 2;
        }
        meshTopi.vertices = vertices;
        meshTopi.triangles = triangles;
        meshTopi.RecalculateNormals();
        topi.GetComponent<MeshFilter>().sharedMesh = meshTopi;
        topi.GetComponent<MeshRenderer>().sharedMaterial = pita;
        Bagian("Tepi emas", PrimitiveType.Cylinder, topi.transform, Vector3.zero, new Vector3(.32f, .014f, .32f), emas);
        Bagian("Pom-pom", PrimitiveType.Sphere, topi.transform, new Vector3(.016f, .26f, 0), Vector3.one * .092f, emas);
    }

    private void BuatConfetti()
    {
        confetti = new GameObject("Confetti pesta").AddComponent<ParticleSystem>();
        confetti.transform.SetParent(transform, false);
        confetti.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = confetti.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = 3f;
        main.maxParticles = 116;
        main.gravityModifier = .37f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startRotation3D = true;
        var emission = confetti.emission;
        emission.enabled = false;
        var rotasi = confetti.rotationOverLifetime;
        rotasi.enabled = true;
        rotasi.separateAxes = true;
        rotasi.x = new ParticleSystem.MinMaxCurve(-2.2f, 3.8f);
        rotasi.y = new ParticleSystem.MinMaxCurve(-3.4f, 2.8f);
        rotasi.z = new ParticleSystem.MinMaxCurve(-2.7f, 3.4f);

        meshKertas = new Mesh { name = "Potongan kertas" };
        meshKertas.vertices = new[]
        {
            new Vector3(-.5f, -.29f, 0), new Vector3(.5f, -.29f, 0),
            new Vector3(.5f, .29f, 0), new Vector3(-.5f, .29f, 0)
        };
        meshKertas.triangles = new[] { 0, 1, 2, 0, 2, 3 };
        var renderer = confetti.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Mesh;
        renderer.mesh = meshKertas;
        renderer.sharedMaterial = kertasWarna;
        renderer.SetActiveVertexStreams(new List<ParticleSystemVertexStream>
        {
            ParticleSystemVertexStream.Position,
            ParticleSystemVertexStream.Color
        });
    }

    private static Transform Bagian(string nama, PrimitiveType tipe, Transform induk, Vector3 posisi, Vector3 ukuran, Material bahan)
    {
        GameObject objek = GameObject.CreatePrimitive(tipe);
        objek.name = nama;
        var collider = objek.GetComponent<Collider>();
        collider.enabled = false;
        Destroy(collider);
        objek.transform.SetParent(induk, false);
        objek.transform.localPosition = posisi;
        objek.transform.localScale = ukuran;
        objek.GetComponent<Renderer>().sharedMaterial = bahan;
        return objek.transform;
    }

    private static float Acak(System.Random acak, float min, float max) => Mathf.Lerp(min, max, (float)acak.NextDouble());

    private void OnDestroy()
    {
        Destroy(meshKertas);
        Destroy(meshTopi);
    }
}
