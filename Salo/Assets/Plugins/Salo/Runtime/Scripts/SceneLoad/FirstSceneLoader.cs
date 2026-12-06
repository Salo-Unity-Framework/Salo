using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This bootstrapped system handles the request to load the first scene. It
    /// loads FirstScene, except that in Editor Play its first request may load
    /// the scene that was open in the Editor (see EditorFirstSceneOverride)
    /// </summary>
    public class FirstSceneLoader : MonoBehaviour
    {
#if UNITY_EDITOR
        /// <summary>
        /// Editor only. EditorBootstrapper sets this on every Editor Play: to the
        /// open scene if that isn't ZeroScene or BootstrapScene, else to null.
        /// The next request loads it instead of FirstScene, then clears it.
        /// Static, so it's set before BootstrapScene loads, and stays
        /// cleared if a game restart reloads BootstrapScene
        /// </summary>
        public static SceneReference EditorFirstSceneOverride { get; set; }
#endif

        private void OnEnable()
        {
            SceneLoadEvents.OnFirstSceneLoadRequested += handleFirstSceneLoadRequested;
        }

        private void OnDisable()
        {
            SceneLoadEvents.OnFirstSceneLoadRequested -= handleFirstSceneLoadRequested;
        }

        private void handleFirstSceneLoadRequested()
        {
            var firstScene = InfrastructureSOHolder.Instance.SceneLoadConfig.FirstScene;

#if UNITY_EDITOR
            // Used once, so a later request, such as a game restart, loads FirstScene
            if (null != EditorFirstSceneOverride)
            {
                firstScene = EditorFirstSceneOverride;
                EditorFirstSceneOverride = null;
            }
#endif

            SceneLoadEvents.MajorSceneLoadRequested(firstScene);
        }
    }
}
