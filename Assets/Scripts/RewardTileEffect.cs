
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RewardTileEffect : MonoBehaviour
{
    [SerializeField] private float effectDuration = 1.5f;
    [SerializeField] private float pulseSpeed = 5f;
    [SerializeField] private float maximumScale = 1.06f;

    private Vector3 originalScale;
    private Graphic panel;
    private Coroutine effectRoutine;

    private void Awake()
    {
        originalScale = transform.localScale;
        panel = GetComponent<Graphic>();
    }

    public void PlayWinEffect()
    {
        if (effectRoutine != null)
            StopCoroutine(effectRoutine);

        effectRoutine = StartCoroutine(WinEffect());
    }

    private IEnumerator WinEffect()
    {
        float elapsed = 0f;

        Color gold = new Color32(255, 210, 100, 255);

        while (elapsed < effectDuration)
        {
            elapsed += Time.deltaTime;

            float pulse = Mathf.Sin(
                elapsed * pulseSpeed * Mathf.PI
            );

            pulse = (pulse + 1f) * 0.5f;

            transform.localScale = originalScale *
                Mathf.Lerp(1f, maximumScale, pulse);

            panel.canvasRenderer.SetColor(
                Color.Lerp(Color.white, gold, pulse)
            );

            yield return null;
        }

        transform.localScale = originalScale;
        panel.canvasRenderer.SetColor(Color.white);

        effectRoutine = null;
    }
}
