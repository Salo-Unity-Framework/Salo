using Salo.Infrastructure;

/// <summary>
/// Placed in SmokeTestScene, this StaticInstanceOf subclass sets no execution order, so it
/// should get -100 from the base class. It's outside Salo's assembly, like a game's own
/// systems. ExecutionOrderSmokeTest checks it awakes between the Early and Late ones
/// </summary>
public class SmokeTestStaticInstance : StaticInstanceOf<SmokeTestStaticInstance>
{
    private const int EXPECTED_ORDER = -100; // From StaticInstanceOf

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
