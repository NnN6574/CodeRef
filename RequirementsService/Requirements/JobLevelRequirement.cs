using System;
using Identifier;
using UnityEngine;

namespace Client.Data
{
    [Serializable]
    public class JobLevelRequirement : Requirement
    {
        [SerializeField] private IDReference _iDReference;
        [SerializeField] private int _jobLevel;

        public string JobId => _iDReference.ID;
        public int JobLevel => _jobLevel;

#if UNITY_EDITOR
        public void SetJobId(string id)
        {
            if (_iDReference == null)
                _iDReference = new IDReference();
            _iDReference.SetID(id);
        }
#endif
    }
}