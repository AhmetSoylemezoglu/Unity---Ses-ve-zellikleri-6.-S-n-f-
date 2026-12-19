using UnityEngine;
using UnityEngine.UI;

public class MeteorMiniGame : MonoBehaviour
{
    public GameObject failScreen;
    public GameObject bg_end;
    public Button btn_next;

    [Header("UI Referansları (RectTransform)")]
    public RectTransform astronaut;
    public RectTransform meteor;

    [Header("Oyun Ayarları")]
    public int winScore = 5;
    public float meteorSpeed = 300f;
    public float astronautSpeed = 400f;

    [Header("Ekran Sınırları (Kendi Canvas'ına göre uyarla)")]
    public float topY = 500f;
    public float bottomY = -500f;
    public float minX = -800f;
    public float maxX = 800f;

    private int score = 0;
    private bool isPlaying = false;
    private int moveDir = 0;
    private Vector2 startPosAstro;

    void Start()
    {
        startPosAstro = astronaut.anchoredPosition;
        meteor.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!isPlaying) return;

        HandleAstronautMovement();
        HandleMeteorMovement();
        CheckCollisions();
    }


    public void StartMiniGame()
    {
        score = 0;
        moveDir = 0;
        astronaut.anchoredPosition = startPosAstro;
        meteor.gameObject.SetActive(true);
        ResetMeteor();
        isPlaying = true;
    }


    public void RestartMiniGame()
    {
        StartMiniGame();
    }

    private void HandleAstronautMovement()
    {
        if (moveDir != 0)
        {
            Vector2 pos = astronaut.anchoredPosition;
            pos.x += moveDir * astronautSpeed * Time.deltaTime;
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            astronaut.anchoredPosition = pos;
        }
    }

    private void HandleMeteorMovement()
    {
        Vector2 pos = meteor.anchoredPosition;
        pos.y -= meteorSpeed * Time.deltaTime;
        

        if (pos.y <= bottomY)
        {
            score++;
            if (score >= winScore)
            {
                WinGame();
            }
            else
            {

                ResetMeteor();
            }
        }
        else
        {
            meteor.anchoredPosition = pos;
        }
    }

    private void ResetMeteor()
    {
        float randomX = Random.Range(minX, maxX);
        meteor.anchoredPosition = new Vector2(randomX, topY);
    }

    private void CheckCollisions()
    {

        Rect astroRect = ShrinkRect(GetScreenRect(astronaut), 0.9f);
        Rect meteorRect = ShrinkRect(GetScreenRect(meteor), 0.9f);
        float halfW = meteorRect.width * 0.5f;
        meteorRect = new Rect(meteorRect.x + halfW * 0.5f, meteorRect.y, halfW, meteorRect.height);




        if (astroRect.Overlaps(meteorRect))
        {
            FailGame();
        }
    }


    private Rect ShrinkRect(Rect rect, float scale)
    {
        float newWidth = rect.width * scale;
        float newHeight = rect.height * scale;
        float offsetX = (rect.width - newWidth) / 2f;
        float offsetY = (rect.height - newHeight) / 2f;
        return new Rect(rect.x + offsetX, rect.y + offsetY, newWidth, newHeight);
    }


    private Rect GetScreenRect(RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);
        float width = corners[2].x - corners[0].x;
        float height = corners[1].y - corners[0].y;
        return new Rect(corners[0].x, corners[0].y, width, height);
    }

    private void FailGame()
    {
        isPlaying = false;
        Debug.Log("Meteor Çarptı! Oyun Başarısız.");
        
        failScreen.SetActive(true);

    }


    private void WinGame()
    {
        isPlaying = false;
        meteor.gameObject.SetActive(false);
        bg_end.SetActive(true);
        btn_next.interactable = true;
        Debug.Log("Tebrikler, tüm meteorlar atlatıldı!");
        


    }


    public void OnPointerDownLeft() { moveDir = -1; }
    public void OnPointerDownRight() { moveDir = 1; }
    public void OnPointerUp() { moveDir = 0; }
}