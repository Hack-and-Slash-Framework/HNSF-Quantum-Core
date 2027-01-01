using Quantum;

namespace HnSF.core.GroupControl.Defense
{
    public unsafe partial class DefenseDecisionContext
    {
        public AIThreatBrain* threatBrain;
        public AIThreatMemory workingThreat;
        public byte defenseIndex;
        public DefenseBattleScript currentlyEvaluating;
    }
}