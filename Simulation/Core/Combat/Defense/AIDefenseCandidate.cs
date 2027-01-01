using HnSF.core.GroupControl.Defense;
using Photon.Deterministic;

namespace Quantum.Core.Combat.Defense
{
    public struct AIDefenseCandidate
    {
        public int scriptIndex;
        public DefenseBattleScript defenseScript;
        public FP weight;
    }
}