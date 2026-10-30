using Salo.Infrastructure;
using UnityEngine;

public class SmokeTestSceneManager : MonoBehaviour
{
    [SerializeField] private SmokeTestRuntimeDataSO smokeTestRuntimeData;

    private void OnEnable()
    {
        SceneLoadEvents.OnSceneReady += handleSceneReady;
    }

    private void OnDisable()
    {
        SceneLoadEvents.OnSceneReady -= handleSceneReady;
    }

    private void Start()
    {
        SmokeTestLogger.LogPassed("SmokeTestScene Start called");
    }

    private void handleSceneReady()
    {
        // Check if bootstrap resource loaded
        if (null == smokeTestRuntimeData.BootstrapLoadedObject)
        {
            SmokeTestLogger.LogFailed("Bootstrap prefab missing in SmokeTestScene");
        }
        else
        {
            SmokeTestLogger.LogPassed($"Bootstrap prefab available in SmokeTestScene: {smokeTestRuntimeData.BootstrapLoadedObject.name}");
        }
    }
}
