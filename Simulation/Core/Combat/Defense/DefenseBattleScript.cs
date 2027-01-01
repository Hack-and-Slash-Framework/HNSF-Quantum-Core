using System;
using HnSF.core.GroupControl.Defense.Considerations;
using Photon.Deterministic;
using Quantum;
#if QUANTUM_UNITY
using UnityEngine;
#endif

namespace HnSF.core.GroupControl.Defense
{
    public unsafe partial class DefenseBattleScript : BattleActorGroupControlScript
    {
#if QUANTUM_UNITY
        [Header("Defense Info")]
#endif
        public FP baseWeight = 1;
        
#if QUANTUM_UNITY
        [SerializeReference, SubclassSelector]
#endif
        public AIDefenseConsideration[] considerations = Array.Empty<AIDefenseConsideration>();
        
#if QUANTUM_UNITY
        [Header("Distance Requirements")]
#endif
        public FP minConsiderationDistance;
        public FP maxConsiderationDistance;
        public FP minExecuteRange;
        public FP maxExecuteRange;
        public FP idealValidRange;
        public int maxFramesToGetIntoProperRange;
        
        public virtual bool CanSelect(Frame frame, EntityRef aiEntity, ref BattleScriptContext context, ref DefenseDecisionContext defenseContext)
        {
            return RulesValid(frame, aiEntity, ref context);
        }
        
        public virtual FP CalculateWeight(Frame frame, EntityRef aiEntity, ref BattleScriptContext context, ref DefenseDecisionContext comboContext)
        {
            if (!CanSelect(frame, aiEntity, ref context, ref comboContext))
                return FP._0;
            
            FP score = baseWeight;

            if (score <= FP._0)
                return FP._0;
            
            foreach (var consideration in considerations)
            {
                score *= FPMath.Clamp01(consideration.Calculate(frame, aiEntity, ref context, ref comboContext));

                if (score <= FP._0)
                    break;
            }

            return FPMath.Max(FP._0, score);
        }

    }
}
