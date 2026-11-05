using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This is meant to be implemented by RuntimeDataSOBase (and rarely ConfigSOBase - and other types too)
    /// subclasses that have [Persisted] fields. The extension methods on IPersistable allow us to add
    /// extended functionality to classes without affecting inheritance. C# 8+ default interface
    /// methods are not yet supported by IL2CPP.
    /// </summary>
    public interface IPersistable
    {
    }

    public static class PersistableExtensions
    {
        // NOTE: Data types that cannot be serialized can instead be converted and
        // saved to a Serializable field on an overridden Save(). This should be
        // done before calling base.Save(). Similarly on load, those fields can
        // be converted back on overridden Load() after calling base.Load().

        /// <summary>
        /// Save should be called explicitly whenever data on the instance needs to be saved.
        /// It is not called implicitly as part of any data persistence process.
        /// </summary>
        public static void Save(this IPersistable persistable)
        {
            // Get a JSON string with only [Persisted] fields
            var json = PersistenceHelper.GetPersistedJson(persistable);

            DataPersistenceManager.Instance.Save(persistable, json);
        }

        /// <summary>
        /// Load is called on IPersistables assigned (manually) to DataPersistenceConfig.PersistedConfigs
        /// by PersistedDataLoader as part of the bootstrap flow.
        /// </summary>
        public static async UniTask Load(this IPersistable persistable)
        {
            var json = await DataPersistenceManager.Instance.Load(persistable);

            if (string.IsNullOrEmpty(json)) return; // Error/Warning already logged by DataPersistenceManager

            JsonUtility.FromJsonOverwrite(json, persistable);
        }

        /// <summary>
        /// Reset the [Persisted] fields to their type's defaults. Other fields keep their values.
        /// Like Save, a class can "override" this by declaring its own public ResetData(), for
        /// example to also reset a non-Serializable value saved through a [Persisted] field.
        /// Call PersistableExtensions.ResetData(this) from it, like base.ResetData().
        /// This doesn't write to disk: call Save afterwards for that.
        /// </summary>
        public static void ResetData(this IPersistable persistable)
        {
            PersistenceHelper.ResetPersistedFields(persistable);
        }
    }
}
