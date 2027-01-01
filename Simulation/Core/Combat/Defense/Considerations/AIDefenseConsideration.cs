using Photon.Deterministic;
using Quantum;
#if QUANTUM_UNITY
using UnityEngine;
#endif

namespace HnSF.core.GroupControl.Defense.Considerations
{
    [System.Serializable]
    public class AIDefenseConsideration
    {
        public virtual FP Calculate(Frame frame, EntityRef aiEntity, ref BattleScriptContext context, ref DefenseDecisionContext comboContext)
        {
            return 1;
        }
    }
}