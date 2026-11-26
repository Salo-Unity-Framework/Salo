using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using System;
using System.Globalization;
using UnityEngine;

[CreateAssetMenu(fileName = "SmokeTestRuntimeData", menuName = "Salo/Runtime Data/SmokeTestRuntimeDataSO")]
public class SmokeTestRuntimeDataSO : RuntimeDataSOBase, IPersistable
{
    public GameObject BootstrapLoadedObject;
    public GameObject SceneLoadedObject;

    [Persisted] public string PersistedString;

    // Non-Serializable type data with Serializable backing field.
    // Handle in "overridden" Save, LoadAsync and ResetData.
    public DateTime PersistedDateTime;
    [Persisted, InspectorReadOnly, SerializeField] private string persistedDateTimeString;

    // "Override" of IPersistable's default to run custom code before saving.
    public void Save()
    {
        // Convert and assign value of non-Serializable type to Serializable type so it gets saved.
        // ISO 8601 format. Any format works as long as you use the same one when converting back.
        persistedDateTimeString = PersistedDateTime.ToString("o");
        PersistableExtensions.Save(this); // like base.Save() but for interface defaults
    }

    public async UniTask LoadAsync()
    {
        // Load data and then convert and assign back the non-Serializable value
        await PersistableExtensions.LoadAsync(this); // like base.LoadAsync() but for interface defaults

        if (string.IsNullOrEmpty(persistedDateTimeString))
        {
            PersistedDateTime = default;
        }
        else if (!DateTime.TryParse(persistedDateTimeString, null, DateTimeStyles.RoundtripKind, out PersistedDateTime))
        {
            SmokeTestLogger.LogFailed($"Parsing DateTime from: {persistedDateTimeString}");

            // Parse failed. Assign default
            PersistedDateTime = DateTime.MinValue;
        }
    }

    // "Override" of IPersistable's default. Reset the non-Serializable value too,
    // or the next Save converts the old DateTime back into the string field.
    public void ResetData()
    {
        PersistableExtensions.ResetData(this); // like base.ResetData() but for interface defaults
        PersistedDateTime = default;
    }
}
