using Salo.Infrastructure;
using UnityEngine;

/// <summary>
/// Placed in SmokeTestScene, this StaticInstanceOf subclass sets its own execution order
/// of -90, so it should awake after the default -100. ExecutionOrderSmokeTest checks
/// that a subclass's own order replaces the one it would get from the base class
/// </summary>
[DefaultExecutionOrder(-90)]
public class SmokeTestStaticInstanceLate : StaticInstanceOf<SmokeTestStaticInstanceLate>
{
    private const int EXPECTED_ORDER = -90; // Same as the attribute

    protected override void Awake()
    {
        base.Awake();
        ExecutionOrderSmokeTest.HandleAwake(EXPECTED_ORDER);
    }

    private void OnDestroy()
    {
        ExecutionOrderSmokeTest.HandleDestroy(EXPECTED_ORDER);
    }
}
