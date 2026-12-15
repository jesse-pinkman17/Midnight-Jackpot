
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SlotReel : MonoBehaviour
{
    [Header("Reel Settings")]
    [SerializeField] private Image symbolImage;
    [SerializeField] private Sprite[] symbols;
    [SerializeField] private float symbolSpacing = 235f;
    [SerializeField] private float spinSpeed = 1880f;

    public int CurrentSymbol { get; private set; }
    public bool IsSpinning { get; private set; }

    private Image upperSymbol;
    private Image lowerSymbol;

    private const float AccelerationTime = 0.2f;
    private const float DecelerationTime = 0.4f;

    private void Awake()
    {
        // Create extra images for continuous scrolling.
        upperSymbol = Instantiate(symbolImage, transform);
        lowerSymbol = Instantiate(symbolImage, transform);

        upperSymbol.name = "UpperSymbol";
        lowerSymbol.name = "LowerSymbol";

        upperSymbol.raycastTarget = false;
        lowerSymbol.raycastTarget = false;

        SetPositions(0f);
    }

    private void Start()
    {
        CurrentSymbol = Random.Range(0, symbols.Length);

        symbolImage.sprite = symbols[CurrentSymbol];
        upperSymbol.sprite = GetRandomSprite();
        lowerSymbol.sprite = GetRandomSprite();
    }

    public IEnumerator Spin(float duration, int finalSymbol)
    {
        if (IsSpinning)
            yield break;

        IsSpinning = true;

        // Calculate complete symbol steps so the reel
        // stops exactly at the center of a symbol.
        float rampTime =
            (AccelerationTime + DecelerationTime) * 0.5f;

        int totalSteps = Mathf.Max(1, Mathf.RoundToInt(
            (duration - rampTime) * spinSpeed / symbolSpacing
        ));

        float totalDistance = totalSteps * symbolSpacing;

        float cruiseTime =
            totalDistance / spinSpeed - rampTime;

        float totalDuration =
            AccelerationTime + cruiseTime + DecelerationTime;

        // Prepare the symbol sequence before animation.
        Sprite[] strip = new Sprite[totalSteps + 3];

        for (int i = 0; i < strip.Length; i++)
        {
            strip[i] = GetRandomSprite();
        }

        strip[0] = lowerSymbol.sprite;
        strip[1] = symbolImage.sprite;
        strip[2] = upperSymbol.sprite;

        // The manager determines the winning outcome.
        strip[totalSteps + 1] = symbols[finalSymbol];

        float elapsed = 0f;

        while (elapsed < totalDuration)
        {
            elapsed = Mathf.Min(
                elapsed + Time.deltaTime, totalDuration
            );

            float distance;

            if (elapsed < AccelerationTime)
            {
                // Smooth acceleration.
                distance = 0.5f * spinSpeed *
                    elapsed * elapsed / AccelerationTime;
            }
            else if (elapsed < AccelerationTime + cruiseTime)
            {
                // Consistent full-speed spinning.
                distance = 0.5f * spinSpeed * AccelerationTime
                    + spinSpeed * (elapsed - AccelerationTime);
            }
            else
            {
                // Smooth deceleration towards the final symbol.
                float remaining = totalDuration - elapsed;

                distance = totalDistance -
                    0.5f * spinSpeed * remaining * remaining
                    / DecelerationTime;
            }

            distance = Mathf.Clamp(distance, 0f, totalDistance);

            int step = Mathf.Min(
                Mathf.FloorToInt(distance / symbolSpacing),
                totalSteps
            );

            float offset = distance - step * symbolSpacing;

            lowerSymbol.sprite = strip[step];
            symbolImage.sprite = strip[step + 1];
            upperSymbol.sprite = strip[step + 2];

            SetPositions(offset);

            yield return null;
        }

        // Finish with the selected symbol precisely centered.
        lowerSymbol.sprite = strip[totalSteps];
        symbolImage.sprite = symbols[finalSymbol];
        upperSymbol.sprite = strip[totalSteps + 2];

        SetPositions(0f);

        CurrentSymbol = finalSymbol;
        IsSpinning = false;
    }

    private void SetPositions(float offset)
    {
        symbolImage.rectTransform.anchoredPosition =
            new Vector2(0f, -offset);

        upperSymbol.rectTransform.anchoredPosition =
            new Vector2(0f, symbolSpacing - offset);

        lowerSymbol.rectTransform.anchoredPosition =
            new Vector2(0f, -symbolSpacing - offset);
    }

    private Sprite GetRandomSprite()
    {
        return symbols[Random.Range(0, symbols.Length)];
    }
}
