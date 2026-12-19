using UnityEngine;
using TMPro;

public class SoundSpeedSimulation : MonoBehaviour
{
    [Header("Dalga Objeleri (RectTransform)")]
    public Transform waveKati;
    public Transform waveSivi;
    public Transform waveGaz;

    [Header("Dalga Hızları (Piksel/Saniye)")]
    public float speedKati = 1000f;
    public float speedSivi = 300f;
    public float speedGaz = 68f;

    [Header("pos imageleri")] 
    public GameObject solid_pos;
    public GameObject liquid_pos;
    public GameObject gases_pos;

    [Header("Kronometre UI Textleri")]
    public TextMeshProUGUI textKati;
    public TextMeshProUGUI textSivi;
    public TextMeshProUGUI textGaz;


    public GameObject lastScene;
    public GameObject activityScene;

    private bool simülasyonAktif = false;


    private float timerKati, timerSivi, timerGaz;
    private bool isRunningKati, isRunningSivi, isRunningGaz;


    private Vector3 startPosKati, startPosSivi, startPosGaz;

    void Start()
    {
        startPosKati = waveKati.position;
        startPosSivi = waveSivi.position;
        startPosGaz  = waveGaz.position;
    }

    void Update()
    {
        if (!simülasyonAktif) return;


        if (isRunningKati)
        {
            timerKati += Time.deltaTime;
            textKati.text = timerKati.ToString("F2") + " sn";
            waveKati.Translate(Vector3.right * speedKati * Time.deltaTime);
            if (timerKati > 1.8 && timerKati < 2.5) {solid_pos.SetActive(true);} 
            else {solid_pos.SetActive(false);}
        }


        if (isRunningSivi)
        {
            timerSivi += Time.deltaTime;
            textSivi.text = timerSivi.ToString("F2") + " sn";
            waveSivi.Translate(Vector3.right * speedSivi * Time.deltaTime);
            if (timerSivi > 3.0 && timerSivi < 4.0) {liquid_pos.SetActive(true);} 
            else {liquid_pos.SetActive(false);}
        }


        if (isRunningGaz)
        {
            timerGaz += Time.deltaTime;
            textGaz.text = timerGaz.ToString("F2") + " sn";
            waveGaz.Translate(Vector3.right * speedGaz * Time.deltaTime);
            if (timerGaz > 9.5 && timerGaz < 11.0) {gases_pos.SetActive(true);} 
            else {gases_pos.SetActive(false);}
        }
    }


    public void StartSimulation()
    {
        simülasyonAktif = true;
        isRunningKati = true;
        isRunningSivi = false;
        isRunningGaz = false;
        

        timerKati = 0f; timerSivi = 0f; timerGaz = 0f;
    }


    public void StopKati() { isRunningKati = false; isRunningSivi = true; }
    public void StopSivi() { isRunningSivi = false; isRunningGaz = true; }
    public void StopGaz()  { isRunningGaz = false; CheckIfAllStopped(); }


    public void ResetSimulation()
    {
        StartSimulation();
        timerGaz  = 0f;


        textKati.text = "0.00 sn";
        textSivi.text = "0.00 sn";
        textGaz.text  = "0.00 sn";


        waveKati.position = startPosKati;
        waveSivi.position = startPosSivi;
        waveGaz.position  = startPosGaz;
    }

    private void CheckIfAllStopped()
    {
        if (!isRunningKati && !isRunningSivi && !isRunningGaz)
        {
            if (solid_pos.activeSelf && liquid_pos.activeSelf && gases_pos.activeSelf)
            {
                simülasyonAktif = false;
                Debug.Log("simulasyon bitti");
                lastScene.SetActive(true);
                activityScene?.SetActive(false);
            }
        }
    }
}