using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Checks that StaticInstanceOf subclasses awake in execution order: -100 from the base class,
/// and -110 and -90 set by the subclasses themselves. The SmokeTestStaticInstance classes in
/// SmokeTestScene report their Awake here. A FAILED line means an order didn't apply
/// </summary>
public static class ExecutionOrderSmokeTest
{
    // Ascending, the order they should awake in
    private static readonly int[] testedOrders = { -110, -100, -90 };

    // The orders that have awoken so far, in the order they did
    private static readonly List<int> awokenOrders = new();

    // Every lower order should have awoken already, and no higher one.
    // Not using Instance for this since it logs a warning when null
    public static void HandleAwake(int order)
    {
        var expectedOrders = testedOrders.Where(testedOrder => testedOrder < order);

        if (awokenOrders.SequenceEqual(expectedOrders))
        {
            SmokeTestLogger.LogPassed($"StaticInstanceOf order {order} awoke after: {format(awokenOrders)}");
        }
        else
        {
            SmokeTestLogger.LogFailed($"StaticInstanceOf order {order} awoke after: {format(awokenOrders)}. Expected: {format(expectedOrders)}");
        }

        awokenOrders.Add(order);
    }

    // So the test runs again when SmokeTestScene reloads, or on the next Play
    public static void HandleDestroy(int order)
    {
        awokenOrders.Remove(order);
    }

    private static string format(IEnumerable<int> orders)
    {
        return orders.Any() ? string.Join(", ", orders) : "none";
    }
}
