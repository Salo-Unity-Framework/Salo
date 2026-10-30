using Salo.Infrastructure;
using UnityEngine;

[CreateAssetMenu(fileName = "SmokeTestRuntimeData", menuName = "Salo/Runtime Data/SmokeTestRuntimeDataSO")]
public class SmokeTestRuntimeDataSO : RuntimeDataSOBase
{
    public GameObject BootstrapLoadedObject;
    public GameObject SceneLoadedObject;
}
