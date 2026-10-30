using Salo.Infrastructure;
using UnityEngine;

public class SmokeTestScene2Manager : MonoBehaviour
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

    private void handleSceneReady()
    {
        // Check if scene resource unloaded in last scene
        if (null != smokeTestRuntimeData.SceneLoadedObject)
        {
            SmokeTestLogger.LogFailed("Scene loaded object still available in SmokeTestScene2");
        }
        else
        {
            SmokeTestLogger.LogPassed("Scene loaded object cleared in SmokeTestScene2");
        }
    }
}
