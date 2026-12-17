using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    private static Score instance;
    private Text waveText;
    private Text scoreText;

    public static void SetWave(int wave)
    {
        Get().waveText.text = "Wave " + wave;
    }

    public static void SetScore(int score)
    {
        Get().scoreText.text = "Score: " + score;
    }

    private static Score Get()
    {
        if (instance != null) return instance;

        GameObject root = new GameObject("GameUI");
        instance = root.AddComponent<Score>();
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        instance.waveText = instance.MakeText("WaveText", 56, -30);
        instance.scoreText = instance.MakeText("ScoreText", 34, -100);
        return instance;
    }

    private Text MakeText(string name, int size, float y)
    {
        Text text = new GameObject(name).AddComponent<Text>();
        text.transform.SetParent(transform, false);
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.color = Color.white;
        RectTransform rect = text.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(40, y);
        rect.sizeDelta = new Vector2(600, size + 16);
        return text;
    }
}