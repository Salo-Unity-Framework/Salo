using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using UnityEngine;

namespace Salo.Infrastructure
{
    public static class ReflectionHelper
    {
        public static void SetPrivateBackingField<T, TValue>(T obj, Expression<Func<T, TValue>> propertySelector, TValue value)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));
            if (propertySelector.Body is not MemberExpression memberExpr || memberExpr.Member is not PropertyInfo propertyInfo)
            {
                throw new ArgumentException("Expression must target a property.", nameof(propertySelector));
            }

            // Get all private fields in the type
            FieldInfo[] privateFields = typeof(T).GetFields(BindingFlags.NonPublic | BindingFlags.Instance);

            // Find the one that is actually used by the getter of the selected property
            FieldInfo backingField = privateFields.FirstOrDefault(field =>
                propertyInfo.DeclaringType
                    .GetMethod(propertyInfo.GetMethod.Name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)
                    ?.GetMethodBody()?.GetILAsByteArray()
                    ?.Contains(GetFieldToken(field)) == true
            );

            if (backingField == null)
            {
                throw new MissingFieldException($"Could not find a backing field for property '{propertyInfo.Name}' in {typeof(T)}.");
            }

            // Set the value
            backingField.SetValue(obj, value);
        }

        private static byte GetFieldToken(FieldInfo field)
        {
            return (byte)(field.MetadataToken & 0xFF);
        }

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
