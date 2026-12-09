#if UNITY_EDITOR
using System;
using HnSF.core.AI.HTN;
using HnSF.core.AI.HTN.Nodes;
using HnSF.core.GroupControl;
using Quantum;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace HnSF.Nodes
{
    [Serializable]
    [UseWithGraph(typeof(PrimitiveTaskGraph), typeof(ActorGroupScriptGraph), typeof(HTNDomainGraph))]
    public class AssetRefToUntypedNode : Node, IUntypedConversionNode
    {
        public const string inVariable = "var";

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            base.OnDefinePorts(context);
            
            context.AddInputPort<AssetRef>(inVariable)
                .WithDisplayName("In")
                .Build();

            context.AddOutputPort(inVariable)
                .WithDisplayName("Out")
                .Build();
        }
        
        public bool TryGetValue<T>(out T value)
        {
            value = NodeHelper.GetInputPortValue<T>(GetInputPortByName(inVariable));
            return true;
        }
    }
}
#endif