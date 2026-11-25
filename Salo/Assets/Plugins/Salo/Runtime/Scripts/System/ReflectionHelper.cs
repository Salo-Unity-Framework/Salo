using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Salo.Infrastructure
{
    public static class ReflectionHelper
    {
        /// <summary>
        /// Get every instance field of a type, including the private fields declared on its
        /// base classes. Type.GetFields leaves those out, so walk the hierarchy one level at a
        /// time. Stop at ScriptableObject and MonoBehaviour: fields declared by Unity's own
        /// classes belong to the engine and must never be touched.
        /// </summary>
        public static List<FieldInfo> GetInstanceFields(Type type)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            var fields = new List<FieldInfo>();
            for (var t = type; null != t && t != typeof(ScriptableObject) && t != typeof(MonoBehaviour); t = t.BaseType)
            {
                fields.AddRange(t.GetFields(flags));
            }

            return fields;
        }

        /// <summary>
        /// Set a field to its type's default: a new instance for value types, null for others.
        /// Field initializers are ignored.
        /// </summary>
        public static void SetToTypeDefault(object obj, FieldInfo field)
        {
            var defaultValue = field.FieldType.IsValueType ? Activator.CreateInstance(field.FieldType) : null;
            field.SetValue(obj, defaultValue);
        }
    }
}
