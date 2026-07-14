using System;
using UnityEngine;

namespace Client.Data
{
    [Serializable]
    public class CurrencyRequirement : Requirement
    {
        [SerializeField] private float _amount;

        public float Amount => _amount;
    }
}