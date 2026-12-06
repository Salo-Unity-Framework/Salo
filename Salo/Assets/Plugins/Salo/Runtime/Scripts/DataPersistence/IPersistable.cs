using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This is meant to be implemented by RuntimeDataSOBase subclasses (and other types too)
    /// that have [Persisted] fields. Being an interface, it doesn't affect inheritance.
    ///
    /// Save, LoadAsync and ResetData are default interface methods, so a call through an IPersistable
    /// reference (as the framework makes) reaches a class's own version. A class "overrides"
    /// one by declaring a public method with the exact same signature. The defaults only
    /// forward to PersistableExtensions, which explains why.
    /// </summary>
    public interface IPersistable
    {
        void Save() => PersistableExtensions.Save(this);
        UniTask LoadAsync() => PersistableExtensions.LoadAsync(this);
        void ResetData() => PersistableExtensions.ResetData(this);
    }

    /// <summary>
    /// The default implementations of IPersistable's methods. They live here rather than in the interface for two reasons:
    /// - For IPersistables to call the base interface methods. A class's Save() can't call its interface default - C# has
    ///   no base call for interface methods. So a class's Save() calls PersistableExtensions.Save(this) instead.
    /// - IPersistables don't automatically inherit interface default methods (think multiple interfaces with
    ///   same method names - which to inherit?). An IPersistable that doesn't declare its own Save()
    ///   needs these extension methods so Save() can be called on a variable of its own type
    /// </summary>
    public static class PersistableExtensions
    {
        // NOTE: Data types that cannot be serialized can instead be converted and saved to
        // a Serializable field on an overridden Save(). This should be done before calling
        // PersistableExtensions.Save(this). On load, those fields can be converted back
        // on an overridden LoadAsync() after PersistableExtensions.LoadAsync(this).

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
        /// LoadAsync is called on IPersistables assigned (manually) to DataPersistenceConfig's
        /// PersistedRuntimeDatas by DataPersistenceManager.LoadAllAsync during the bootstrap.
        /// </summary>
        public static async UniTask LoadAsync(this IPersistable persistable)
        {
            var json = await DataPersistenceManager.Instance.LoadAsync(persistable);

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
