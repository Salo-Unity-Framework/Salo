using System;
using UnityEngine;

namespace Salo.Infrastructure
{
    /// <summary>
    /// Static access to the single instance of a MonoBehaviour: a bootstrapped
    /// system, or a component in a scene that other scripts need. It saves
    /// assigning the component or calling a FindObject method. It lasts
    /// as long as its scene. A duplicate instance throws in Awake.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public abstract class StaticInstanceOf<T> : MonoBehaviour
        where T : MonoBehaviour
    {
        private static T instance;

        /// <summary>
        /// Null when there's no instance, such as when its scene isn't
        /// loaded. Check HasInstance first wherever that can happen
        /// </summary>
        public static T Instance => instance;

        /// <summary>
        /// Whether the instance exists, so a script can check that a
        /// system is available and report it clearly if it isn't
        /// </summary>
        public static bool HasInstance => null != instance;

        protected virtual void Awake()
        {
            if (null != instance)
            {
                // Duplicate instances are not expected at all and are not
                // part of the architecture design. So no Destroys
                throw new Exception($"Duplicate instance of {typeof(T).Name} encountered");
            }

            instance = this as T;
        }
    }
}
