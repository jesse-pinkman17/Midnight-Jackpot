
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlotMachineManager : MonoBehaviour
{
    [Header("Reel References")]
    [SerializeField] private SlotReel[] reels;

    [Header("UI References")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button leverButton;
    [SerializeField] private TMP_Text creditsText;
    [SerializeField] private TMP_Text betText;
    [SerializeField] private TMP_Text resultText;

    [Header("Lever Reference")]
    [SerializeField] private SlotLever slotLever;

    [Header("Audio Reference")]
    [SerializeField] private SlotAudioManager audioManager;

    [Header("Winning Effects")]
    [SerializeField] private RewardTileEffect[] rewardTiles;

    [Header("Spin Settings")]
    [SerializeField] private float baseSpinDuration = 1.5f;
    [SerializeField] private float reelStopDelay = 0.5f;

    [Header("Game Economy")]
    [SerializeField] private int startingCredits = 1000;
    [SerializeField] private int betAmount = 50;

    [Header("Animation Settings")]
    [SerializeField] private float creditAnimationDuration = 0.8f;

    private int credits;
    private bool isSpinning;

    private readonly Color gold =
        new Color32(255, 224, 160, 255);

    private readonly Color purple =
        new Color32(203, 178, 237, 255);

    // Symbol order: Seven, Cherry, Bell, BAR.
    private readonly int[] payoutMultipliers =
    {
        20, 5, 10, 15
    };

    private void Start()
    {
        credits = startingCredits;

        SetResult("GOOD LUCK!", gold);
        UpdateUI();
    }

    public void Spin()
    {
        // Prevent overlapping spins and insufficient bets.
        if (isSpinning || credits < betAmount)
            return;

        audioManager?.PlayButtonClick();

        StartCoroutine(SpinRoutine());
    }

    private IEnumerator SpinRoutine()
    {
        isSpinning = true;

        // Deduct the bet before spinning.
        credits -= betAmount;

        SetResult("SPINNING...", purple);
        UpdateUI();

        // Animate the lever and play mechanical sounds.
        slotLever.PlayAnimation();

        audioManager?.PlayLeverPull();
        audioManager?.StartReelSound();

        int[] results = new int[reels.Length];

        // Generate independent random outcomes.
        for (int i = 0; i < reels.Length; i++)
        {
            results[i] = Random.Range(
                0, payoutMultipliers.Length
            );
        }

        // Start all reels with staggered stopping times.
        for (int i = 0; i < reels.Length; i++)
        {
            float duration =
                baseSpinDuration + i * reelStopDelay;

            StartCoroutine(
                SpinReelWithSound(
                    reels[i], duration, results[i]
                )
            );
        }

        // Wait for all reels to finish.
        yield return new WaitUntil(() =>
        {
            foreach (SlotReel reel in reels)
            {
                if (reel.IsSpinning)
                    return false;
            }

            return true;
        });

        audioManager?.StopReelSound();

        int payout = CalculatePayout(results);

        if (payout > 0)
        {
            int winningSymbol = results[0];

            // Play the victory sound.
            audioManager?.PlayWinSound();

            // Highlight the corresponding reward tile.
            if (rewardTiles != null &&
                winningSymbol < rewardTiles.Length &&
                rewardTiles[winningSymbol] != null)
            {
                rewardTiles[winningSymbol].PlayWinEffect();
            }

            int previousCredits = credits;

            credits += payout;

            string message = winningSymbol == 0
                ? "JACKPOT! +"
                : "YOU WIN! +";

            SetResult(
                message + payout.ToString("N0"),
                gold
            );

            yield return StartCoroutine(
                AnimateCredits(previousCredits, credits)
            );
        }
        else
        {
            SetResult("NO MATCH", purple);
        }

        isSpinning = false;

        if (credits < betAmount)
        {
            SetResult("OUT OF CREDITS", gold);
        }

        UpdateUI();
    }

    // Play a mechanical snap when each reel finishes.
    private IEnumerator SpinReelWithSound(
        SlotReel reel,
        float duration,
        int finalSymbol)
    {
        yield return StartCoroutine(
            reel.Spin(duration, finalSymbol)
        );

        audioManager?.PlayReelStop();
    }

    private int CalculatePayout(int[] results)
    {
        // All reels must contain the same symbol.
        for (int i = 1; i < results.Length; i++)
        {
            if (results[i] != results[0])
                return 0;
        }

        return betAmount * payoutMultipliers[results[0]];
    }

    private IEnumerator AnimateCredits(int from, int to)
    {
        float elapsed = 0f;

        while (elapsed < creditAnimationDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / creditAnimationDuration
            );

            int displayedCredits = Mathf.RoundToInt(
                Mathf.Lerp(from, to, t)
            );

            creditsText.text =
                displayedCredits.ToString("N0");

            yield return null;
        }

        creditsText.text = to.ToString("N0");
    }

    private void SetResult(string message, Color color)
    {
        resultText.text = message;
        resultText.color = color;
    }

    private void UpdateUI()
    {
        creditsText.text = credits.ToString("N0");
        betText.text = betAmount.ToString("N0");

        bool canSpin =
            !isSpinning && credits >= betAmount;

        spinButton.interactable = canSpin;
        leverButton.interactable = canSpin;
    }

    public void ResetGame()
    {
        if (isSpinning)
            return;

        audioManager?.PlayButtonClick();

        credits = startingCredits;

        SetResult("GOOD LUCK!", gold);
        UpdateUI();
    }
}
