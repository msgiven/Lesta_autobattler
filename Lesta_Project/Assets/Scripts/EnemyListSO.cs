using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu()]
public class EnemyListSO : ScriptableObject
{
    public List<EnemySO> EnemySOList;
}
