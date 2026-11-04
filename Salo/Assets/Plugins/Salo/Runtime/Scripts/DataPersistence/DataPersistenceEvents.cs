using System;

namespace Salo.Infrastructure
{
    public static class DataPersistenceEvents
    {
        /// <summary>
        /// Request to reset all persisted data. Handled by DataPersistenceManager
        /// </summary>
        public static event Action OnResetAllAndSaveRequested;
        public static void ResetAllAndSaveRequested()
            => OnResetAllAndSaveRequested?.Invoke();

        /// <summary>
        /// Loading the persisted data of the named SO threw. Its saved data is left as it is.
        /// Invoked by PersistedDataLoader during bootstrap, so subscribe from BootstrapScene.
        /// Salo doesn't handle it: the game decides what to do, e.g. tell the player.
        /// </summary>
        public static event Action<string> OnDataLoadFailed;
        public static void DataLoadFailed(string soName)
            => OnDataLoadFailed?.Invoke(soName);
    }
}
