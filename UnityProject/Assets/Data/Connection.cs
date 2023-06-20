using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DatabaseSystem.ScriptableObjects
{
    [CreateAssetMenu]
    public class Connection : ScriptableObject
    {
        public string dataSource;
        public string userID;
        public string password;
        public string initialCatalog;
    }
}
