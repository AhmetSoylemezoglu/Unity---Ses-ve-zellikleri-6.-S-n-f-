using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[System.Serializable]
public class StudioMaterial
{
    public string name;
    public GameObject studioBackground;
    public GameObject waveImage;
    public float needleAngle;
    public Image buttonImage;

    [HideInInspector]
    public bool isTested = false;
}

public class StudioTestManager : MonoBehaviour
{
    [Header("Stüdyo Durumları")]
    public GameObject normalStudio;
    public GameObject normalWaveImage;
    public StudioMaterial[] materials;

    [Header("Yankımetre")]
    public RectTransform needle;
    public float normalNeedleAngle;

    [Header("Ses")]
    public float waveDuration = 2f;

    [Header("İlerleme")]
    public GameObject notebookActivity;

    private int currentMaterialIndex = -1;
    private bool isPlayingSound = false;

    void Start()
    {
        ResetStudios();
        normalStudio.SetActive(true);
        notebookActivity.SetActive(false);
        needle.localRotation = Quaternion.Euler(0, 0, 0);
    }


    public void SelectMaterial(int index)
    {
        if (isPlayingSound) return;

        currentMaterialIndex = index;
        ResetStudios();

        materials[index].studioBackground.SetActive(true);
    }


    public void TestSound()
    {
        if (isPlayingSound) return;

        if (currentMaterialIndex == -1)
            StartCoroutine(NormalSoundRoutine());
        else
            StartCoroutine(SoundRoutine(currentMaterialIndex));
    }

    private IEnumerator NormalSoundRoutine()
    {
        isPlayingSound = true;

        needle.localRotation = Quaternion.Euler(0, 0, normalNeedleAngle);
        normalWaveImage.SetActive(true);
        yield return new WaitForSeconds(waveDuration);
        normalWaveImage.SetActive(false);
        needle.localRotation = Quaternion.Euler(0, 0, 0);
        isPlayingSound = false;
    }

    private IEnumerator SoundRoutine(int index)
    {
        isPlayingSound = true;
        StudioMaterial currentMat = materials[index];

        needle.localRotation = Quaternion.Euler(0, 0, currentMat.needleAngle);
        currentMat.waveImage.SetActive(true);
        yield return new WaitForSeconds(waveDuration);
        currentMat.waveImage.SetActive(false);
        needle.localRotation = Quaternion.Euler(0, 0, 0);
        currentMat.isTested = true;
        currentMat.buttonImage.color = new Color(0.4f, 0.8f, 0.4f);
        isPlayingSound = false;

        CheckAllTested();
    }

    private void ResetStudios()
    {

        for (int i = 0; i < materials.Length; i++)
        {
            materials[i].studioBackground.SetActive(false);
            materials[i].waveImage.SetActive(false);
        }
    }

    private void CheckAllTested()
    {
        for (int i = 0; i < materials.Length; i++)
        {
            if (!materials[i].isTested) return;
        }

        StartCoroutine(OpenNotebookDelay());
    }

    private IEnumerator OpenNotebookDelay()
    {
        yield return new WaitForSeconds(1f);
        notebookActivity.SetActive(true);
    }
}
