using System;
using System.Collections.Generic;
using HnSF.core.GroupControl;
using HnSF.core.GroupControl.Defense;
using Photon.Deterministic;
using Quantum;

namespace Quantum.Core.Combat.Defense
{
    public static unsafe partial class AIDefenseSelector
    {
        private static List<AIDefenseCandidate> defenseCandidates = new();
        
        private static List<AIDefenseCandidate> readyDefenseCandidates = new();

        public static int SelectDefense(Frame frame, EntityRef agentEntityRef, ref BattleScriptContext context,
            AssetRef<DefenseBattleScript>[] scriptList, AIThreatMemory threatInfo,
            Func<Frame, FP, List<AIDefenseCandidate>, int> SelectorAction)
        {
            defenseCandidates.Clear();
            readyDefenseCandidates.Clear();

            FP totalWeight = FP._0;
            
            DefenseDecisionContext cdc = new DefenseDecisionContext();
            cdc.threatBrain = frame.Unsafe.GetPointer<AIThreatBrain>(agentEntityRef);
            cdc.workingThreat = threatInfo;
            
            for (int i = 0; i < scriptList.Length; i++)
            {
                var defenseAssetRef = scriptList[i];
                
                if (!frame.TryFindAsset(defenseAssetRef, out var defenseScript))
                {
                    Log.Error($"Could not find {defenseAssetRef}");
                    continue;
                }
                
                cdc.currentlyEvaluating = defenseScript;
                cdc.defenseIndex = (byte)i;
                
                if(!defenseScript.CanSelect(frame, agentEntityRef, ref context, ref cdc))
                    continue;
                
                var weight = defenseScript.CalculateWeight(frame, agentEntityRef, ref context, ref cdc);

                if (weight <= FP._0)
                    continue;
                
                var cIndex = i;
                
                totalWeight += weight;
                    
                readyDefenseCandidates.Add(new AIDefenseCandidate()
                {
                    scriptIndex = cIndex,
                    defenseScript = defenseScript,
                    weight = weight
                });
            }
            
            if (readyDefenseCandidates.Count > 0)
            {
                return SelectorAction.Invoke(frame, totalWeight, readyDefenseCandidates);
            }
            
            return -1;
        }
        
        public static unsafe int SelectWeighted(Frame frame, FP totalWeight,
            List<AIDefenseCandidate> candidates)
        {
            if (candidates.Count <= 0 || totalWeight <= 0)
                return -1;

            if (candidates.Count == 1)
                return candidates[0].scriptIndex;
            
            FP roll = frame.RNG->NextInclusive(0, totalWeight);

            FP accumulatedWeight = 0;

            for (int i = 0; i < candidates.Count; ++i)
            {
                FP weight = candidates[i].weight;

                if (weight <= 0)
                    continue;

                accumulatedWeight += weight;

                if (roll < accumulatedWeight)
                    return candidates[i].scriptIndex;
            }
            
            return -1;
        }
    }
}