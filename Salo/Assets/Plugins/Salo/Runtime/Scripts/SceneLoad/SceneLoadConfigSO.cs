using UnityEngine;

namespace Salo.Infrastructure
{
    [CreateAssetMenu(fileName = "SceneLoadConfig", menuName = "Salo/Config/Scene Load Config")]
    public class SceneLoadConfigSO : ConfigSOBase
    {
        [Tooltip("The bootstrap scene")]
        [SerializeField] private SceneReference bootstrapScene;
        public SceneReference BootstrapScene => bootstrapScene;

        [Tooltip("The first scene to load after bootstrapping")]
        [SerializeField] private SceneReference firstScene;
        public SceneReference FirstScene => firstScene;

        [Tooltip("Seconds of loading work allowed in one frame, shared by all bootstrap and scene " +
            "resource loaders that check FrameLoadBudgeter. Once a frame's budget is used up, " +
            "loading continues in the next frame. Lower keeps the frame rate smoother while " +
            "loading; higher finishes loading sooner. 0.04 gives roughly 25 fps while loading.")]
        [Min(0f)]
        [SerializeField] private float frameLoadBudgetSeconds = 0.04f;
        public float FrameLoadBudgetSeconds => frameLoadBudgetSeconds;

        [Header("(Optional)")]

        [Tooltip("The scene to load when calling SceneLoadEvents.TitleSceneLoadRequested")]
        [SerializeField] private SceneReference titleScene;
        public SceneReference TitleScene => titleScene;
    }
}
