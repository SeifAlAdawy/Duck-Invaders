using UnityEngine;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    private static GameOver instance;

    public static void Show()
    {
        if (instance != null) return;

        GameObject root = new GameObject("GameOverScreen");
        instance = root.AddComponent<GameOver>();
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        Image background = new GameObject("Background").AddComponent<Image>();
        background.color = Color.black;
        Stretch(background.rectTransform, root.transform);

        Text text = new GameObject("Message").AddComponent<Text>();
        text.text = "you lost";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 120;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        Stretch(text.rectTransform, root.transform);

        Time.timeScale = 0f;
    }

    private static void Stretch(RectTransform rect, Transform parent)
    {
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}