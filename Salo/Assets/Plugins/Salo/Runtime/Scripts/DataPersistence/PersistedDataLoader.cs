using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

namespace Salo.Infrastructure
{
    public class PersistedDataLoader : BootstrapResourceLoaderBase
    {
        public async override UniTask Load()
        {
            Debug.Log("Loading persisted data");

            // Get the list of persisted runtime data and load the ones that are actually IPersistables
            var runtimeDatas = InfrastructureSOHolder.Instance.DataPersistenceConfig.PersistedRuntimeDatas;
            foreach (var runtimeData in runtimeDatas)
            {
                await tryLoad(runtimeData);
            }

            // Get the list of persisted configs and load the ones that are actually IPersistables
            var configs = InfrastructureSOHolder.Instance.DataPersistenceConfig.PersistedConfigs;
            foreach (var config in configs)
            {
                await tryLoad(config);
            }
        }

        // A failed load is reported instead of thrown. Otherwise one SO's bad saved data would
        // stop the rest from loading, and fail the bootstrap on every launch from then on
        private async UniTask tryLoad(ScriptableObject so)
        {
            if (so is not IPersistable persistable) return;

            try
            {
                // persistable.Load calls the extension method and not the concrete "override"
                // on the implmenetor class. Use this to call that concrete method.
                await PersistenceHelper.CallConcreteLoad(persistable);
            }
            catch (Exception exception)
            {
                // The saved data is left as it is. The game decides what to do about it
                Debug.LogException(exception, so);
                DataPersistenceEvents.DataLoadFailed(so.name);
            }
        }
    }
}
