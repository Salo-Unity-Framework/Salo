using Salo.SimpleJSON;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Salo.Infrastructure
{
    public static partial class PersistenceHelper
    {
        // For each persistable type, cache the list of non-[Persisted] fields
        // to avoid using reflection every time to get the fields.
        private static readonly Dictionary<Type, string[]> nonPersistedFields = new();

        // Get a JSON string of only the [Persisted] fields
        public static string GetPersistedJson(IPersistable persistable)
        {
            // Convert all to JSON to leverage Unity's JSON coversion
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

    //public static partial class PersistenceHelper
    //{
    //    // Obsolete code is moved here

    //    // Store dynamically created wrapper types so they can be reused. These
    //    // are classes with only the [Persisted] fields from the original.
    //    [Obsolete("Used by the obsolete GetPersistedObject method")]
    //    private static Dictionary<Type, Type> wrapperTypes = new();

    //    // Get an instance (of a dynamically created type) with only [Persisted] fields
    //    [Obsolete("Use GetPersistedJson instead. This uses System.Reflection.Emit which is unsupooreted on IL2CPP")]
    //    public static object GetPersistedObject(IPersistable persistable)
    //    {
    //        var wrapperType = getWrapperType(persistable.GetType());
    //        var persistedObject = Activator.CreateInstance(wrapperType);

    //        // Copy the values of [Persisted] fields
    //        var fieldInfos = persistable.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

    //        foreach (FieldInfo fieldInfo in fieldInfos)
    //        {
    //            // Process only [Persisted] fields
    //            if (!Attribute.IsDefined(fieldInfo, typeof(PersistedAttribute))) continue;

    //            var wrapperFieldInfo = wrapperType.GetField(fieldInfo.Name);
    //            wrapperFieldInfo.SetValue(persistedObject, fieldInfo.GetValue(persistable));
    //        }

    //        return persistedObject;
    //    }

    //    // Get the dynamically created wrapper Type. Create a new one if needed
    //    [Obsolete("Used by the obsolete GetPersistedObject method")]
    //    private static Type getWrapperType(Type persistableType)
    //    {
    //        if (wrapperTypes.ContainsKey(persistableType))
    //        {
    //            return wrapperTypes[persistableType];
    //        }

    //        var typeName = persistableType.Name + "Wrapper";

    //        var typeBuilder = AssemblyBuilder
    //            .DefineDynamicAssembly(new AssemblyName("RuntimePersistence"), AssemblyBuilderAccess.Run)
    //            .DefineDynamicModule("PersistenceModule")
    //            .DefineType(typeName, TypeAttributes.Public | TypeAttributes.Class);

    //        var fieldInfos = persistableType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
    //        foreach (FieldInfo fieldInfo in fieldInfos)
    //        {
    //            if (Attribute.IsDefined(fieldInfo, typeof(PersistedAttribute)))
    //            {
    //                typeBuilder.DefineField(fieldInfo.Name, fieldInfo.FieldType, FieldAttributes.Public);
    //            }
    //        }

    //        var wrapperType = typeBuilder.CreateType();
    //        wrapperTypes[persistableType] = wrapperType;

    //        return wrapperType;
    //    }
    //}
}
