using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// Base class for Config SOs. Subclass SOs hold design-time values, which change only
    /// when they're edited on the asset. Game logic doesn't change them at runtime, so
    /// they're never reset or persisted. Values that change go in Runtime Data SOs
    /// </summary>
    public abstract class ConfigSOBase : ScriptableObject
    {
    }
}
