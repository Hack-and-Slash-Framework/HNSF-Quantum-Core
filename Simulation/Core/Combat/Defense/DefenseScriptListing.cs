using System;
using HnSF.core.GroupControl.Defense;
using Quantum;
#if QUANTUM_UNITY
using UnityEngine;
#endif

namespace HnSF
{
    public class DefenseScriptListing : AssetObject
    {
#if QUANTUM_UNITY
        [Header("General")]
#endif
        public AssetRef<Tag> tag;
        public AssetRef<Tag>[] infoTags = Array.Empty<AssetRef<Tag>>();
        public AssetRef<DefenseBattleScript>[] scripts = Array.Empty<AssetRef<DefenseBattleScript>>();
    }
}