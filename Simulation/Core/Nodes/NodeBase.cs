#if UNITY_EDITOR
using System;
using Unity.GraphToolkit.Editor;

namespace HnSF.Nodes
{
    [Serializable]
    public abstract class NodeBase : ContextNode
    {
        public const string IN_PORT_DEFAULT_NAME = "DefaultInPort";
        
        protected virtual void AddInputOutputExecutionPorts(Unity.GraphToolkit.Editor.Node.IPortDefinitionContext context)
        {
            
        }
    }
}
#endif