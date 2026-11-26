using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Salo.Infrastructure
{
    /// <summary>
    /// Base class for Runtime Data SOs. Subclass SOs hold data that game logic changes during
    /// runtime. When Editor Play ends, every field is reset to its type's default, so values
    /// set during Play don't carry over. To persist fields across sessions, implement
    /// IPersistable and mark them [Persisted]. Fields are only temporary holders, so
    /// set one before reading it. Don't rely on an initializer or Inspector value:
    /// put initial values in a Config SO.
    /// </summary>
    public abstract class RuntimeDataSOBase : ScriptableObject
    {
        protected virtual void OnEnable()
        {

#if UNITY_EDITOR
            EditorApplication.playModeStateChanged += handlePlayModeStateChanged;
#endif
        }

        protected virtual void OnDisable()
        {
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= handlePlayModeStateChanged;
#endif
        }

#if UNITY_EDITOR
        private void handlePlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                // Note: "this" can be null for in-memory SO assets (for instance)
                if (null != this) resetToTypeDefaults();
            }
        }

        // Reset every field to its type's default, including private fields declared on
        // base classes. Fields marked [NonSerialized] are skipped. Field initializers
        // are ignored, so `int lives = 3` becomes 0, for example.
        private void resetToTypeDefaults()
        {
            foreach (var field in ReflectionHelper.GetInstanceFields(GetType()))
            {
                // Skip fields marked with [NonSerialized]
                if (field.IsNotSerialized) continue;

                ReflectionHelper.SetToTypeDefault(this, field);
            }
        }
#endif
    }
}
