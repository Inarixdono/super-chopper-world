using TMPro;
using UnityEngine;

public class HudUI : MonoBehaviour
{
    private GameObject gameplayRoot;
    private TextMeshProUGUI livesText;
    private TextMeshProUGUI timeText;
    private GameObject messageRoot;
    private UnityEngine.UI.Image panelImage;
    private TextMeshProUGUI messageText;

    private void Awake()
    {
        var font = TMP_Settings.defaultFontAsset;

        var canvasGo = new GameObject("HUDCanvas");
        canvasGo.transform.SetParent(transform);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        gameplayRoot = new GameObject("Gameplay");
        gameplayRoot.transform.SetParent(canvasGo.transform, false);
        var gameplayRt = gameplayRoot.AddComponent<RectTransform>();
        gameplayRt.anchorMin = Vector2.zero;
        gameplayRt.anchorMax = Vector2.one;
        gameplayRt.offsetMin = Vector2.zero;
        gameplayRt.offsetMax = Vector2.zero;

        livesText = CreateText("LivesText", canvasGo.transform, font, 34, TextAlignmentOptions.TopLeft);
        var livesRt = livesText.GetComponent<RectTransform>();
        livesRt.SetParent(gameplayRoot.transform, false);
        livesRt.anchorMin = new Vector2(0f, 1f);
        livesRt.anchorMax = new Vector2(0f, 1f);
        livesRt.pivot = new Vector2(0f, 1f);
        livesRt.anchoredPosition = new Vector2(30f, -20f);
        livesRt.sizeDelta = new Vector2(300f, 60f);

        timeText = CreateText("TimeText", canvasGo.transform, font, 34, TextAlignmentOptions.TopRight);
        var timeRt = timeText.GetComponent<RectTransform>();
        timeRt.SetParent(gameplayRoot.transform, false);
        timeRt.anchorMin = new Vector2(1f, 1f);
        timeRt.anchorMax = new Vector2(1f, 1f);
        timeRt.pivot = new Vector2(1f, 1f);
        timeRt.anchoredPosition = new Vector2(-30f, -20f);
        timeRt.sizeDelta = new Vector2(300f, 60f);

        messageRoot = new GameObject("MessagePanel");
        messageRoot.transform.SetParent(canvasGo.transform, false);
        panelImage = messageRoot.AddComponent<UnityEngine.UI.Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.6f);
        panelImage.raycastTarget = false;
        var messageRt = messageRoot.GetComponent<RectTransform>();
        messageRt.anchorMin = Vector2.zero;
        messageRt.anchorMax = Vector2.one;
        messageRt.offsetMin = Vector2.zero;
        messageRt.offsetMax = Vector2.zero;

        messageText = CreateText("MessageText", messageRoot.transform, font, 72, TextAlignmentOptions.Center);
        var msgTextRt = messageText.GetComponent<RectTransform>();
        msgTextRt.anchorMin = Vector2.zero;
        msgTextRt.anchorMax = Vector2.one;
        msgTextRt.offsetMin = Vector2.zero;
        msgTextRt.offsetMax = Vector2.zero;

        messageRoot.SetActive(false);
    }

    private TextMeshProUGUI CreateText(string name, Transform parent, TMP_FontAsset font, float size, TextAlignmentOptions alignment)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.fontSize = size;
        tmp.alignment = alignment;
        tmp.color = Color.white;
        return tmp;
    }

    public void ShowGameplay()
    {
        gameplayRoot.SetActive(true);
    }

    public void HideGameplay()
    {
        gameplayRoot.SetActive(false);
    }

    public void SetLives(int lives)
    {
        livesText.text = "Vidas: x" + lives;
    }

    public void SetTime(float time)
    {
        timeText.text = "Tiempo: " + Mathf.CeilToInt(time);
    }

    public void ShowMessage(string message, Color color)
    {
        panelImage.enabled = true;
        messageText.text = message;
        messageText.color = color;
        messageRoot.SetActive(true);
    }

    public void ShowLabel(string message, Color color)
    {
        panelImage.enabled = false;
        messageText.text = message;
        messageText.color = color;
        messageRoot.SetActive(true);
    }

    public void HideMessage()
    {
        messageRoot.SetActive(false);
    }
}
