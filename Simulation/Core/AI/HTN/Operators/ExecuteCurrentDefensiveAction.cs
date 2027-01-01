using System;
using HnSF.core.GroupControl;
using HnSF.core.GroupControl.Actions;
using HnSF.core.GroupControl.Combo;
using HnSF.core.state;
using Photon.Deterministic;
using Quantum;
#if QUANTUM_UNITY
using UnityEngine.Scripting.APIUpdating;
#endif
#if UNITY_EDITOR
using HnSF.core.GroupControl.Nodes;
using Unity.GraphToolkit.Editor;
#endif

namespace HnSF.core.AI.HTN.Operators
{
    [Serializable]
    public unsafe partial class ExecuteCurrentDefensiveAction : HTNOperatorBase
    {
        public override HTNTaskStatus OnEnter(ref HTNAgentContext context)
        {
            if (!context.frame.Unsafe.TryGetPointer(context.agentEntityRef, out BattleActorAI* battleActorAI)
                || !context.frame.Unsafe.TryGetPointer<BattleActorLink>(battleActorAI->aiActorRef,
                    out var battleActorLink)
                || !context.frame.Unsafe.TryGetPointer<AIThreatBrain>(context.agentEntityRef, out var threatBrain))
            {
                Log.Error("Could not find AI threat brain.");
                return HTNTaskStatus.Failure;
            }
            
            context.frame.AddOrGet(context.agentEntityRef, out TaggedEntityMapping* agentTagMapping);
            var agentTagMap = context.frame.ResolveDictionary(agentTagMapping->tagToEntityMap);
            agentTagMap[context.frame.SimulationConfig.tag_self] = battleActorAI->aiActorRef;
            
            var ctx = new BattleScriptContext();
            ctx.SetScriptEntityAndBlackboard(context.frame, battleActorAI->aiActorRef, null);
            
            if (!context.frame.TryFindAsset(threatBrain->combatActionAssetRef, out var defensiveBattleScript))
            {
                Log.Debug($"Could not find defensive asset {threatBrain->combatActionAssetRef}.");
                return HTNTaskStatus.Failure;
            }
            
            var genericControlManager = context.frame.GetOrAddSingleton<GenericGroupControlManager>();

            var infoEntityRef = context.frame.Create();
            
            context.frame.AddOrGet(infoEntityRef, out TaggedEntityMapping* tagMapping);
            var tagMap = context.frame.ResolveDictionary(tagMapping->tagToEntityMap);
            tagMap[context.frame.SimulationConfig.tag_self] = battleActorAI->aiActorRef;
            
            context.frame.AddOrGet(infoEntityRef, out GenericGroupControl* ggc);
            ggc->autoDestroy = true;
            
            var basc = new BattleScriptContext();
            basc.SetScriptEntityAndBlackboard(context.frame, infoEntityRef, null);
            
            ggc->data.SetData(defensiveBattleScript);
            ggc->data.Initialize(context.frame, infoEntityRef, ref basc);

            genericControlManager.Add(context.frame, EntityRef.None, infoEntityRef);
            
            threatBrain->scriptEntityRef = infoEntityRef;
            threatBrain->defendingStatus = ExecutingDefenseStatus.Executing;
            return base.OnEnter(ref context);
        }
        
        public override HTNTaskStatus Tick(ref HTNAgentContext context)
        {
            var frame = context.frame;
            if (!frame.Unsafe.TryGetPointer<AIThreatBrain>(context.agentEntityRef, out var bser))
            {
                Log.Error("Could not find AI threat brain.");
                return HTNTaskStatus.Failure;
            }
            
            return frame.Exists(bser->scriptEntityRef) ? HTNTaskStatus.Executing : HTNTaskStatus.Success;
        }
        
        public override void OnExit(ref HTNAgentContext context)
        {
            if (!context.frame.Unsafe.TryGetPointer<AIThreatBrain>(context.agentEntityRef,
                    out var bser))
            {
                Log.Error("Could not find AI threat brain.");
                return;
            }

            if (context.frame.Exists(bser->scriptEntityRef)
                && context.frame.Unsafe.TryGetPointer<GenericGroupControl>(bser->scriptEntityRef, out var ggc))
            {
                var basc = new BattleScriptContext();
                basc.SetScriptEntityAndBlackboard(context.frame, bser->scriptEntityRef, null);
                
                ggc->data.Terminate(context.frame, bser->scriptEntityRef, BattleScriptResult.Canceled, ref basc);
            }
            
            bser->Cleanup(context.frame, EntityRef.None, true);
            bser->ClearDefensiveAction(context.frame);
        }
    }
}

# if UNITY_EDITOR
namespace HnSF.core.AI.HTN.Nodes
{
    [Serializable]
    [UseWithGraph(typeof(PrimitiveTaskGraph))]
    internal class OperatorExecuteCurrentDefensiveAction : OperatorBase
    {
        public const string InPort_StateAssetRef = "StateAssetRef";
        public const string Option_MaxWaitTime = "MaxWaitTime";

        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            base.OnDefineOptions(context);

            /*
            context.AddOption<int>(Option_MaxWaitTime)
                .WithDisplayName("Max Wait Time")
                .WithDefaultValue(1)
                .Build();*/
        }

        protected override void OnDefinePorts(Node.IPortDefinitionContext context)
        {
            AddInputOutputExecutionPorts(context);

            /*
            context.AddInputPort<AssetRef<HNSFState>>(InPort_StateAssetRef)
                .WithDisplayName("State")
                .Build();*/
        }

        public override HTNOperatorBase Convert()
        {
            //this.GetInputPortByName(InPort_StateAssetRef).TryGetValue(out AssetRef<HNSFState> stateAssetRef);
            //GetNodeOptionByName(Option_MaxWaitTime).TryGetValue(out int maxWaitTime);
            
            return new Operators.ExecuteCurrentDefensiveAction()
            {
                /*
                stateToWaitFor = stateAssetRef,
                maxWaitTime = maxWaitTime*/
            };
        }
    }
}
#endif