using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// One loading budget per frame, shared by all resource loaders. Loaders await
    /// YieldIfSpentAsync between units of work, and the resource managers await
    /// it before each loader. The budget is set on SceneLoadConfig
    /// </summary>
    public static class FrameLoadBudgeter
    {
        // The frame the current batch started in, and when
        private static int batchFrame = -1;
        private static double batchStartTimeSeconds;

        /// <summary>
        /// Await between units of loading work. Once loading has used up
        /// this frame's budget, it continues in the next frame instead.
        /// To be used by loader subclasses.
        /// </summary>
        public static async UniTask YieldIfSpentAsync()
        {
            var budgetSeconds = InfrastructureSOHolder.Instance.SceneLoadConfig.FrameLoadBudgetSeconds;

            // If different frame from last frame. Simply start a new batch/budget
            if (Time.frameCount != batchFrame) startBatch();

            // Else continue using the same budget
            else if (Time.realtimeSinceStartupAsDouble - batchStartTimeSeconds >= budgetSeconds)
            {
                // Not Yield, which can resume later in this same frame
                await UniTask.NextFrame();
                startBatch();
            }
        }

        private static void startBatch()
        {
            batchFrame = Time.frameCount;
            batchStartTimeSeconds = Time.realtimeSinceStartupAsDouble;
        }
    }
}
