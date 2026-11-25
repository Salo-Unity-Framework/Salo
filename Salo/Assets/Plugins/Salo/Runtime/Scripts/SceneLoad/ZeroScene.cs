using System.Collections;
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

        private IEnumerator Start()
        {
#if UNITY_EDITOR
            // Unity 6.6's Hierarchy window logs 'manager != NULL' errors if
            // BootstrapScene is still loading when the window restores its
            // view state. Builds have no Hierarchy, so they skip the wait
            yield return null;
#endif
            bootstrapScene.LoadSceneAsync();

            // Builds skip the yield above and need one to compile
            yield break;
        }
    }
}
