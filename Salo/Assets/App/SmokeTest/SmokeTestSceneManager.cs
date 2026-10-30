using Salo.Infrastructure;
using TMPro;
using UnityEngine;

public class SmokeTestSceneManager : MonoBehaviour
{
    [SerializeField] private SmokeTestRuntimeDataSO smokeTestRuntimeData;
    [SerializeField] private SceneReference nextSceneReference;

    [SerializeField] private TMP_InputField persistedInputUI;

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

        // Update PersistedInput value from persisted data when the scene starts.
        // The persisted data is restored in BootstrapScene.
        if (null != smokeTestRuntimeData.PersistedString)
        {
            persistedInputUI.SetTextWithoutNotify(smokeTestRuntimeData.PersistedString);
        }
    }

    private void handleSceneReady()
    {
        // Check if bootstrap resource loaded
        if (null == smokeTestRuntimeData.BootstrapLoadedObject)
        {
            SmokeTestLogger.LogFailed("Bootstrap loaded object missing in SmokeTestScene");
        }
        else
        {
            SmokeTestLogger.LogPassed($"Bootstrap loaded object available in SmokeTestScene: {smokeTestRuntimeData.BootstrapLoadedObject.name}");
        }

        // Check if scene resource loaded
        if (null == smokeTestRuntimeData.SceneLoadedObject)
        {
            SmokeTestLogger.LogFailed("Scene loaded object missing in SmokeTestScene");
        }
        else
        {
            SmokeTestLogger.LogPassed($"Scene loaded object available in SmokeTestScene: {smokeTestRuntimeData.SceneLoadedObject.name}");
        }
    }

    public void HandleLoadNextSceneClicked()
    {
        SceneLoadEvents.MajorSceneLoadRequested(nextSceneReference);
    }

    public void HandlePersistedInputValueChanged(string value)
    {
        smokeTestRuntimeData.PersistedString = value;
    }

    public void HandlePersistClicked()
    {
        smokeTestRuntimeData.Save();
    }
}
