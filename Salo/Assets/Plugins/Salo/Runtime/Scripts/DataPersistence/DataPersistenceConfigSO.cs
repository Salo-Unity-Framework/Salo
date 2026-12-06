using UnityEngine;

namespace Salo.Infrastructure
{
    [CreateAssetMenu(fileName = "DataPersistenceConfig", menuName = "Salo/Config/Data Persistence Config")]
    public class DataPersistenceConfigSO : ConfigSOBase
    {
        [Tooltip("The current implementation of DataPersistorSOBase")]
        [SerializeField] private DataPersistorSOBase dataPersistor;
        public DataPersistorSOBase DataPersistor => dataPersistor;

        // DataPersistenceManager.LoadAllAsync loads the [Persisted] fields of members
        // that implement IPersistable during the bootstrap, and skips the others

        [Tooltip("RuntimeDataSOBase subclass assets that need to be persisted. Members must be manually added here.")]
        [SerializeField] private RuntimeDataSOBase[] persistedRuntimeDatas;
        public RuntimeDataSOBase[] PersistedRuntimeDatas => persistedRuntimeDatas;
    }
}

