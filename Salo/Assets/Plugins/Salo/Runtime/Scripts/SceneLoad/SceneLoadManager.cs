using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This bootstrapped system handles scene loads
    /// </summary>
    public class SceneLoadManager : MonoBehaviour
    {
        private bool isLoadingMajorScene = false;

        private SceneInstance loadedMajorSceneInstance;

        private void OnEnable()
        {
            SceneLoadEvents.OnMajorSceneLoadRequested += handleMajorSceneLoadRequested;
            SceneLoadEvents.OnReloadRequested += handleReloadRequested;
            SceneLoadEvents.OnTitleSceneLoadRequested += handleTitleSceneLoadRequested;
        }

        private void OnDisable()
        {
            SceneLoadEvents.OnMajorSceneLoadRequested -= handleMajorSceneLoadRequested;
            SceneLoadEvents.OnReloadRequested -= handleReloadRequested;
            SceneLoadEvents.OnTitleSceneLoadRequested -= handleTitleSceneLoadRequested;
        }

        private void handleMajorSceneLoadRequested(SceneReference sceneReference)
        {
            if (isLoadingMajorScene)
            {
                Debug.LogError($"Attempting to load another Major scene while already loading one");
                return;
            }

            if (!sceneReference.RuntimeKeyIsValid())
            {
                Debug.LogError("Attempted to load unassigned SceneReference");
                return;
            }

            loadMajorSceneAndResourcesAsync(sceneReference).Forget();
        }

        private async UniTaskVoid loadMajorSceneAndResourcesAsync(SceneReference sceneReference)
        {
            isLoadingMajorScene = true;

            // Set when a step fails, and passed to OnMajorSceneLoadFailed
            string failureReason = null;

            try
            {
                // Fade out if fader is assigned
                var sceneLoadRuntimeData = InfrastructureSOHolder.Instance.SceneLoadRuntimeData;
                if (null != sceneLoadRuntimeData.CurrentSceneFader)
                {
                    SceneLoadEvents.FadeOutStarted();
                    await sceneLoadRuntimeData.CurrentSceneFader.FadeOutAsync();
                }

                SceneLoadEvents.MajorSceneChanging();

                // Unload current major scene and its resources if any
                await unloadCurrentSceneAndResourcesAsync();

                failureReason = await loadMajorSceneAsync(sceneReference);

                if (null == failureReason)
                {
                    SceneLoadEvents.MajorSceneLoaded();
                    await SceneResourceManager.Instance.LoadAsync();
                }
            }
            catch (Exception exception)
            {
                // A fader, loader or event handler threw. Treat it as a failed
                // load, so isLoadingMajorScene is cleared and loads can resume
                Debug.LogException(exception);
                failureReason = $"{exception.GetType().Name}: {exception.Message}";
            }

            // Cleared before the events, so their handlers can request another load
            isLoadingMajorScene = false;

            if (null == failureReason)
            {
                SceneLoadEvents.SceneReady();

                // Note: SceneFaders may implement their own fade-in logic. If they do, they
                // should start the logic - it will not be started from here as there isn't
                // anything that waits for the fade-in to finish here (yet).
            }
            else
            {
                SceneLoadEvents.MajorSceneLoadFailed(failureReason);
            }
        }

        private void handleReloadRequested()
        {
            var sceneReference = InfrastructureSOHolder.Instance.SceneLoadRuntimeData.LoadedSceneReference;

            // In a build, or a fresh Editor session, the field is read from the asset as an unassigned
            // SceneReference, which isn't null. Hence the RuntimeKeyIsValid check
            if (null == sceneReference || !sceneReference.RuntimeKeyIsValid())
            {
                Debug.LogError("Attempted to reload with no valid Major scene loaded");
                return;
            }

            SceneLoadEvents.MajorSceneLoadRequested(sceneReference);
        }

        private void handleTitleSceneLoadRequested()
        {
            var sceneReference = InfrastructureSOHolder.Instance.SceneLoadConfig.TitleScene;
            SceneLoadEvents.MajorSceneLoadRequested(sceneReference);
        }

        private async UniTask unloadCurrentSceneAndResourcesAsync()
        {
            await SceneResourceManager.Instance.UnloadAsync();

            if (!loadedMajorSceneInstance.Scene.IsValid())
            {
                // loadedMajorSceneInstance is not assigned until the SceneLoadManager loads
                // the first Major scene. It will be invalid on the first Major scene load.
                //Debug.LogError("Attempted to unload invalid Scene");
                return;
            }

            var unloadedSceneName = loadedMajorSceneInstance.Scene.name; // Store while still valid
            var handle = Addressables.UnloadSceneAsync(loadedMajorSceneInstance, autoReleaseHandle: false);
            await handle.Task.AsUniTask();

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                Debug.Log($"Scene unloaded: {unloadedSceneName}");
            }
            else if (handle.Status == AsyncOperationStatus.Failed)
            {
                Debug.LogError($"Failed to unload scene: {unloadedSceneName}");
            }

            Addressables.Release(handle);
        }

        // Returns null once the scene is loaded and active, or why it failed
        private async UniTask<string> loadMajorSceneAsync(SceneReference sceneReference)
        {
            // Load the scene without activating to avoid calls to Start
            // before the scene is set as the active scene.
            var handle = sceneReference.LoadSceneAsync(LoadSceneMode.Additive, activateOnLoad: false);
            await handle.Task.AsUniTask();

            // Process load result
            if (handle.Status != AsyncOperationStatus.Succeeded)
            {
                var operationError = handle.OperationException?.Message ?? "Addressables gave no exception";
                var failureReason = $"Failed to load major scene. RuntimeKey: {sceneReference.RuntimeKey}. {operationError}";
                Debug.LogError(failureReason);

                // Release it even though it failed, or the operation and any
                // bundles it loaded before failing stay in memory
                if (handle.IsValid()) Addressables.Release(handle);

                return failureReason;
            }

            // Load successful

            var sceneLoadRuntimeData = InfrastructureSOHolder.Instance.SceneLoadRuntimeData;
            sceneLoadRuntimeData.LoadedSceneReference = sceneReference;
            sceneLoadRuntimeData.LoadedScene = handle.Result.Scene;
            loadedMajorSceneInstance = handle.Result;

            // Manually activate the scene since it was loaded using activateOnLoad = false
            // HACK: Setting activateOnLoad = false and manually activating the scene here
            // somehow fixes the issue with Start being called on the loaded scene's
            // script before it was set active - this resulted in objects being
            // instantiated in other scenes if instantiated in Start.
            await handle.Result.ActivateAsync();

            Debug.Log($"Major scene loaded: {loadedMajorSceneInstance.Scene.name}");

            // Note: Loaded major scene. Set it active
            SceneManager.SetActiveScene(loadedMajorSceneInstance.Scene);

            return null;
        }
    }
}
