using System;
using UnityEngine;

namespace SimpleSlots
{
    [Serializable]
    public class SlotSymbol
    {
        public string displayName;
        public Sprite sprite;
        [Min(1)] public int payoutMultiplier = 5;
    }
}
