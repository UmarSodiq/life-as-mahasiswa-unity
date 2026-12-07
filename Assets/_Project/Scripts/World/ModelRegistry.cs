using System;
using System.Collections.Generic;
using UnityEngine;

namespace LifeAsMahasiswa.World
{
    [Serializable]
    public struct ModelRegistryEntry
    {
        public string key;
        public GameObject prefab;
    }

    public class ModelRegistry : ScriptableObject
    {
        public List<ModelRegistryEntry> entries = new List<ModelRegistryEntry>();
    }
}
