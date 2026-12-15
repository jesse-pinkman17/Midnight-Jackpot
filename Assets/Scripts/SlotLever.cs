
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SlotLever : MonoBehaviour
{
    [Header("Lever References")]
    [SerializeField] private Image leverImage;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite pulledSprite;

    [Header("Animation Settings")]
    [SerializeField] private float pullDuration = 0.25f;

    private bool isAnimating;

    public void PlayAnimation()
    {
        if (!isAnimating)
            StartCoroutine(AnimateLever());
    }

    private IEnumerator AnimateLever()
    {
        isAnimating = true;

        // Show the pulled lever.
        leverImage.sprite = pulledSprite;

        yield return new WaitForSeconds(pullDuration);

        // Return to the upright position.
        leverImage.sprite = idleSprite;

        isAnimating = false;
    }
}
