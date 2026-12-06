using System;
using UnityEngine.SceneManagement;

namespace Salo.Infrastructure
{
    public static class SceneLoadEvents
    {
        /// <summary>
        /// Request to load the first major scene. Invoked by AppBootstrap. Handled by
        /// FirstSceneLoader, which loads SceneLoadConfig's FirstScene, or in Editor
        /// Play, the scene that was open in the Editor (see EditorBootstrapper).
        /// It's separate from MajorSceneLoadRequested, because the code that
        /// requests it shouldn't need to know which scene comes first. Only
        /// FirstSceneLoader decides, which keeps Editor-only logic out of
        /// AppBootstrap and anything else that requests the first scene
        /// </summary>
        public static event Action OnFirstSceneLoadRequested;
        public static void FirstSceneLoadRequested()
            => OnFirstSceneLoadRequested?.Invoke();

        /// <summary>
        /// AppBootstrap.bootstrapAsync() threw, so the first scene may never be requested.
        /// Invoked by AppBootstrap. Salo doesn't handle it: the game decides what
        /// to show, e.g. an error display in BootstrapScene.
        /// </summary>
        public static event Action OnBootstrapFailed;
        public static void BootstrapFailed()
            => OnBootstrapFailed?.Invoke();

        /// <summary>
        /// Request to load a Major scene. Handled by SceneLoadManager
        /// </summary>
        public static event Action<SceneReference> OnMajorSceneLoadRequested;
        public static void MajorSceneLoadRequested(SceneReference sceneReference)
            => OnMajorSceneLoadRequested?.Invoke(sceneReference);

        /// <summary>
        /// Request to reload the currently loaded Major scene. Handled by SceneLoadManager.
        /// </summary>
        public static event Action OnReloadRequested;
        public static void ReloadRequested()
            => OnReloadRequested?.Invoke();

        /// <summary>
        /// Request to reload the scene assigned to SceneLoadConfig.TitleScene.
        /// Handled by SceneLoadManager.
        /// </summary>
        public static event Action OnTitleSceneLoadRequested;
        public static void TitleSceneLoadRequested()
            => OnTitleSceneLoadRequested?.Invoke();

        /// <summary>
        /// Notify start of scene fadeout. Invoked by SceneLoadManager
        /// </summary>
        public static event Action OnFadeOutStarted;
        public static void FadeOutStarted()
            => OnFadeOutStarted?.Invoke();

        /// <summary>
        /// The major scene is changing. Raised after the fade-out, before
        /// the current scene and its resources unload, and the next one
        /// loads. Invoked by SceneLoadManager, on the first load too
        /// </summary>
        public static event Action OnMajorSceneChanging;
        public static void MajorSceneChanging()
            => OnMajorSceneChanging?.Invoke();

        /// <summary>
        /// Notify that Unity has loaded a Major scene. This is invoked
        /// before OnSceneReady, before the SceneResourceLoad.
        /// Invoked by SceneLoadManager.
        /// </summary>
        public static event Action OnMajorSceneLoaded;
        public static void MajorSceneLoaded()
            => OnMajorSceneLoaded?.Invoke();

        /// <summary>
        /// A Major scene has been loaded by SceneLoadManager, and the scenes
        /// resources have been loaded as part of the custom resource load.
        /// Invoked by SceneLoadManager.
        /// </summary>
        public static event Action OnSceneReady;
        public static void SceneReady()
            => OnSceneReady?.Invoke();

        /// <summary>
        /// A Major scene load process has failed. Invoked by SceneLoadManager.
        /// The parameter says why: Addressables' error, or the exception a
        /// fader, loader or event handler threw, as Salo logged it.
        /// </summary>
        public static event Action<string> OnMajorSceneLoadFailed;
        public static void MajorSceneLoadFailed(string failureReason)
            => OnMajorSceneLoadFailed?.Invoke(failureReason);
    }
}
