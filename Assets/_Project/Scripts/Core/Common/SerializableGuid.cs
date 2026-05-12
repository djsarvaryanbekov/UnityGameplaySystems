using System;
using UnityEngine;

namespace Project.Core.Common
{
    /// <summary>
    /// Unity can't serialize System.Guid. This wraps one as two longs for inspector serialization.
    /// Used by ScriptableObject assets that need a stable identity across renames (saves reference these).
    /// </summary>
    [Serializable]
    public struct SerializableGuid : IEquatable<SerializableGuid>
    {
        [SerializeField] private long _hi;
        [SerializeField] private long _lo;

        public static SerializableGuid NewGuid()
        {
            var bytes = Guid.NewGuid().ToByteArray();
            return new SerializableGuid
            {
                _hi = BitConverter.ToInt64(bytes, 0),
                _lo = BitConverter.ToInt64(bytes, 8)
            };
        }

        public Guid ToGuid()
        {
            var bytes = new byte[16];
            Buffer.BlockCopy(BitConverter.GetBytes(_hi), 0, bytes, 0, 8);
            Buffer.BlockCopy(BitConverter.GetBytes(_lo), 0, bytes, 8, 8);
            return new Guid(bytes);
        }

        public override string ToString() => ToGuid().ToString();
        public bool Equals(SerializableGuid other) => _hi == other._hi && _lo == other._lo;
        public override bool Equals(object obj) => obj is SerializableGuid g && Equals(g);
        public override int GetHashCode() => HashCode.Combine(_hi, _lo);
    }
}
