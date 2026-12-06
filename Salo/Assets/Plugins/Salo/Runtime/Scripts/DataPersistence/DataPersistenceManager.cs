using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.Assertions;

namespace Salo.Infrastructure
{
    /// <summary>
    /// This bootstrapped system handles data persistence for IPersistable classes.
    /// It saves and loads them through the persistor on DataPersistenceConfig.
    /// LoadAllAsync loads every listed one; BootstrapResourceManager runs
    /// it during the bootstrap, before the bootstrap resource loaders.
    /// </summary>
    public class DataPersistenceManager : StaticInstanceOf<DataPersistenceManager>
    {
        private void OnEnable()
        {
            DataPersistenceEvents.OnResetAllAndSaveRequested += handleResetAllRequested;
        }

        private void OnDisable()
        {
            DataPersistenceEvents.OnResetAllAndSaveRequested -= handleResetAllRequested;
        }

        // Keeping IPersistable as the parameter so the data persistence
        // process is more robust. The instance is used to get the key.
        public void Save(IPersistable persistable, string data)
        {
            var persistor = getPersistor();

            var key = persistable.GetType().Name; // class name

            var isSuccess = persistor.TryWriteString(key, data);
            if (!isSuccess)
            {
                Debug.LogError($"Error writing data for {key}");
            }
        }

        public async UniTask<string> LoadAsync(IPersistable persistable)
        {
            var persistor = getPersistor();

            var key = persistable.GetType().Name; // class name
            if (!persistor.HasKey(key))
            {
                Debug.LogWarning($"Persisted data not found for key: {key}");
                return null; // No data saved
            }

            // Get the json string
            var (isSuccess, json) = await persistor.TryReadStringAsync(key);
            if (!isSuccess)
            {
                Debug.LogError($"Error reading persisted data with key: {key}");
                return null;
            }

            return json;
        }

        /// <summary>
        /// Load every IPersistable listed on DataPersistenceConfig
        /// </summary>
        public async UniTask LoadAllAsync()
        {
            Debug.Log("Loading persisted data");

            // Get the list of persisted runtime data and load the ones that are actually IPersistables
            var runtimeDatas = InfrastructureSOHolder.Instance.DataPersistenceConfig.PersistedRuntimeDatas;
            foreach (var runtimeData in runtimeDatas)
            {
                await tryLoadAsync(runtimeData);
            }
        }

        // A failed load is reported instead of thrown. Otherwise one SO's bad saved data would
        // stop the rest from loading, and fail the bootstrap on every launch from then on
        private async UniTask tryLoadAsync(ScriptableObject so)
        {
            if (so is not IPersistable persistable) return;

            try
            {
                await persistable.LoadAsync();
            }
            catch (Exception exception)
            {
                // The saved data is left as it is. The game decides what to do about it
                Debug.LogException(exception, so);
                DataPersistenceEvents.DataLoadFailed(so.name);
            }
        }

        private void handleResetAllRequested()
        {
            // Get the list of persisted runtime data and process the ones that are actually IPersistables
            var runtimeDatas = InfrastructureSOHolder.Instance.DataPersistenceConfig.PersistedRuntimeDatas;
            foreach (var runtimeData in runtimeDatas)
            {
                if (runtimeData is IPersistable persistable)
                {
                    persistable.ResetData();
                    persistable.Save();
                }
            }
        }

        // Cannot get and store persistor on Awake since this is a StaticInstanceOf too. Which mean it shares
        // the same execution order as other StaticInstanceOf, like InfrastructureSOHolder. We cannot be sure
        // whether this class's Awake or InfrastructureSOHolder's Awake runs first.
        private DataPersistorSOBase getPersistor()
        {
            var persistor = InfrastructureSOHolder.Instance.DataPersistenceConfig.DataPersistor;
            Assert.IsNotNull(persistor);

            return persistor;
        }
    }
}
