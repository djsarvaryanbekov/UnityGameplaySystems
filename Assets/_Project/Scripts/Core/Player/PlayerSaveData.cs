using System;
using UnityEngine;

namespace Project.Core.Player
{
    [Serializable]
    public sealed class PlayerSaveData
    {
        public Vector3 Position;
        public Vector3 EulerAngles;
    }
}
