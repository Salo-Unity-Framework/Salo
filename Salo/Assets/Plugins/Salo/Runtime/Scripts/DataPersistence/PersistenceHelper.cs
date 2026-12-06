using Salo.SimpleJSON;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Salo.Infrastructure
{
    public static class PersistenceHelper
    {
        // For each persistable type, cache the list of non-[Persisted] fields
        // to avoid using reflection every time to get the fields.
        private static readonly Dictionary<Type, string[]> nonPersistedFields = new();

        // Get a JSON string of only the [Persisted] fields
        public static string GetPersistedJson(IPersistable persistable)
        {
            // Convert all to JSON to leverage Unity's JSON conversion
            var fullJson = JsonUtility.ToJson(persistable);

            // Parse into SimpleJSON's JSONObject so it can be operated on
            var jsonObject = JSON.Parse(fullJson) as JSONObject;

            // Remove the non-[Persisted] fields
            var nonPersistedFieldNames = getNonPersistedFields(persistable.GetType());
            foreach (var key in nonPersistedFieldNames)
            {
                jsonObject.Remove(key);
            }

            return jsonObject.ToString();
        }

        private static string[] getNonPersistedFields(Type type)
        {
            if (nonPersistedFields.ContainsKey(type))
            {
                return nonPersistedFields[type];
            }

            var list = new List<string>();

            foreach (var fieldInfo in ReflectionHelper.GetInstanceFields(type))
            {
                // Get fields without the [Persisted] attribute
                if (!Attribute.IsDefined(fieldInfo, typeof(PersistedAttribute)))
                {
                    list.Add(fieldInfo.Name);
                }
            }

            nonPersistedFields[type] = list.ToArray();
            return nonPersistedFields[type];
        }

        // Reset only the [Persisted] fields to their type defaults, including private
        // ones declared on base classes. Other fields keep their values.
        public static void ResetPersistedFields(IPersistable persistable)
        {
            foreach (var fieldInfo in ReflectionHelper.GetInstanceFields(persistable.GetType()))
            {
                if (Attribute.IsDefined(fieldInfo, typeof(PersistedAttribute)))
                {
                    ReflectionHelper.SetToTypeDefault(persistable, fieldInfo);
                }
            }
        }
    }
}
