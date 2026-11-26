using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using UnityEngine;

/// <summary>
/// Placed on the bootstrapped SmokeTestManager prefab, this fades the screen to
/// black before a major scene unloads, and back in once the next scene is ready
/// </summary>
public class SmokeTestSceneFader : SceneFaderBase
{
    [SerializeField] private Canvas canvasUI;
    [SerializeField] private CanvasGroup canvasGroupUI;

    // Ideally, values like this should be on a ConfigSO asset for easy edit
    private const float FADE_SECONDS = 0.5f;

    // Caps each frame's step, so a long frame, such as the one after
    // a scene activates, doesn't skip most of the fade in one go
    private const float MAX_STEP_SECONDS = 0.05f;

    // Lets a newer fade take over from one that's still running
    private int currentFadeId;

    private void Awake()
    {
        // Start black so the boot shows a clean screen. The first SceneReady fades in
        canvasUI.enabled = true;
        canvasGroupUI.alpha = 1f;
    }

    protected override void OnEnable()
    {
        base.OnEnable(); // Registers this as the current scene fader
        SceneLoadEvents.OnSceneReady += handleSceneReady;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        SceneLoadEvents.OnSceneReady -= handleSceneReady;
    }

    public override UniTask FadeOutAsync()
    {
        return fadeToAsync(1f);
    }

    private void handleSceneReady()
    {
        fadeToAsync(0f).Forget();
    }

    private async UniTask fadeToAsync(float targetAlpha)
    {
        int fadeId = ++currentFadeId;

        // The enabled canvas's Image blocks clicks for the whole fade
        canvasUI.enabled = true;

        // Move from the current alpha at a constant speed, so an interrupted fade
        // doesn't jump, and fading to the alpha it already has ends at once.
        // Unscaled time keeps it running when Time.timeScale is 0.
        while (!Mathf.Approximately(canvasGroupUI.alpha, targetAlpha))
        {
            await UniTask.Yield(PlayerLoopTiming.Update, destroyCancellationToken);

            if (fadeId != currentFadeId) return; // A newer fade took over

            float step = Mathf.Min(Time.unscaledDeltaTime, MAX_STEP_SECONDS) / FADE_SECONDS;
            canvasGroupUI.alpha = Mathf.MoveTowards(canvasGroupUI.alpha, targetAlpha, step);
        }

        canvasGroupUI.alpha = targetAlpha;

        // Turn the canvas off once it's fully transparent, so it
        // costs nothing and stops blocking clicks between fades
        canvasUI.enabled = targetAlpha > 0f;
    }
}
