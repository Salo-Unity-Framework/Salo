using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// The purpose of the ZeroScene scene is to act as the only scene in
    /// the build list and to load up BootstrapScene. BootstrapScene
    /// cannot be in the build list since it contains Addressables
    /// and therefore must be an Addressable too to avoid
    /// asset duplication.
    /// </summary>
    public class ZeroScene : MonoBehaviour
    {
        [SerializeField] private SceneReference bootstrapScene;

        private void Start()
        {
            loadBootstrapSceneAsync().Forget();
        }

        private async UniTaskVoid loadBootstrapSceneAsync()
        {
            // Unity 6.6's Hierarchy window logs 'manager != NULL' errors if
            // BootstrapScene is still loading when the window restores its
            // view state. Builds have no Hierarchy, so they skip the wait
            if (Application.isEditor) await UniTask.NextFrame();

            bootstrapScene.LoadSceneAsync();
        }
    }
}
