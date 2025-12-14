using UnityEngine;

public class FrameByFrameAnimator : MonoBehaviour
{
    public Sprite[] frames;          // Массив кадров (заполняется в инспекторе)
    public float framesPerSecond = 12f; // Скорость анимации

    private SpriteRenderer spriteRenderer;
    private int currentFrame = 0;
    private float timer = 0f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (frames.Length == 0)
        {
            Debug.LogError("Frames array is empty!");
            enabled = false; // отключаем скрипт, если нет кадров
        }
    }

    void Update()
    {
        // Считаем, когда менять кадр
        timer += Time.deltaTime;
        float frameDuration = 1f / framesPerSecond;

        if (timer >= frameDuration)
        {
            currentFrame = (currentFrame + 1) % frames.Length; // зацикливаем
            spriteRenderer.sprite = frames[currentFrame];
            timer = 0f;
        }
    }
}