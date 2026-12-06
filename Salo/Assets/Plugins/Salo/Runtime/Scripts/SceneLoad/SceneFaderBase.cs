using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This base class registers itself to SceneLoadRuntimeData for its FadeOutAsync method to be called
    /// when SceneLoadManager attempts to load a major scene. Subclasses should implement the
    /// actual scene-specific or project-specific fades. Note that fading in is not included
    /// in the base class since it does not affect the scene loading/unloading flow.
    /// </summary>
    public abstract class SceneFaderBase : MonoBehaviour
    {
        protected virtual void OnEnable()
        {
            if (!InfrastructureSOHolder.HasInstance)
            {
                Debug.LogError($"Can't register scene fader {name}: InfrastructureSOHolder isn't loaded. Was the scene played without bootstrapping?");
            }
            else
            {
                var sceneLoadRuntimeData = InfrastructureSOHolder.Instance.SceneLoadRuntimeData;

                // Assign self so SceneLoadManager can call FadeOutAsync
                if (null != sceneLoadRuntimeData.CurrentSceneFader)
                {
                    Debug.LogWarning("sceneLoadRuntimeData.CurrentSceneFader was not null. Replacing fader");
                }

                sceneLoadRuntimeData.CurrentSceneFader = this;
            }
        }

        protected virtual void OnDisable()
        {
            // The holder can be destroyed first when the app quits or Play mode exits
            if (InfrastructureSOHolder.HasInstance)
            {
                InfrastructureSOHolder.Instance.SceneLoadRuntimeData.CurrentSceneFader = null;
            }
        }

        /// <summary>
        /// Should be implemented as an async method. SceneLoadManager awaits
        /// this at the start of every major scene load, even the first.
        /// </summary>
        public abstract UniTask FadeOutAsync();
    }
}
