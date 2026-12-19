using UnityEngine;

public class SoundWave : MonoBehaviour
{
    [Header("Dalga Ayarları")]
    public float maxScale   = 3f;
    public float pulseSpeed = 0.5f;
    public int   waveCount  = 3;


    bool isWaveCopy = false;

    SpriteRenderer[] waveRenderers;
    Vector3          baseScale;
    Color            baseColor;

    void Start()
    {
        if (isWaveCopy) return;

        var sr  = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        baseColor = sr.color;

        waveRenderers = new SpriteRenderer[waveCount];

        for (int i = 0; i < waveCount; i++)
        {

            GameObject copy = Instantiate(gameObject, transform.parent);
            copy.name = "WaveRing_" + i;
            copy.transform.position   = transform.position;
            copy.transform.localScale = baseScale;


            SoundWave copyScript = copy.GetComponent<SoundWave>();
            copyScript.isWaveCopy = true;
            copyScript.enabled = false;


            SpriteRenderer copySR = copy.GetComponent<SpriteRenderer>();
            copySR.sortingOrder = sr.sortingOrder - 1;

            waveRenderers[i] = copySR;
        }
    }

    void Update()
    {
        if (isWaveCopy || waveRenderers == null) return;

        for (int i = 0; i < waveCount; i++)
        {
            if (waveRenderers[i] == null) continue;


            float phase = (Time.time * pulseSpeed + (float)i / waveCount) % 1f;

            float scale = Mathf.Lerp(1f, maxScale, phase);
            float alpha = 1f - phase;

            waveRenderers[i].transform.position = transform.position;
            waveRenderers[i].transform.localScale = new Vector3(
                baseScale.x * scale,
                baseScale.y * scale,
                1f
            );
            waveRenderers[i].color = new Color(
                baseColor.r, baseColor.g, baseColor.b, alpha
            );
        }
    }

    void OnDestroy()
    {
        if (waveRenderers == null) return;
        foreach (var wr in waveRenderers)
            if (wr != null) Destroy(wr.gameObject);
    }
}
