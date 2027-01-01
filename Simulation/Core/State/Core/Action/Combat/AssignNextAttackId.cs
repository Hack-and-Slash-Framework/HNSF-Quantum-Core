using System;
using Photon.Deterministic;
using Quantum;

namespace HnSF.core.state.actions
{
    [Serializable]
    public unsafe partial class AssignNextAttackId : HNSFStateAction
    {
        public override bool ExecuteAction(Frame frame, EntityRef entity, FP rangePercent,
            ref HNSFStateContext stateContext)
        {
            var gaic = frame.Unsafe.GetOrAddSingletonPointer<GlobalAttackInstanceCounter>();
            
            frame.AddOrGet<WithAttackInstanceId>(entity, out var withAttackInstanceId);
            withAttackInstanceId->id.attackId = gaic->nextAttackId;
            withAttackInstanceId->id.hitId = 0;

            if (gaic->nextAttackId >= uint.MaxValue)
                gaic->nextAttackId = 0;
            gaic->nextAttackId++;
            return false;
        }

        public override HNSFStateAction Copy()
        {
            return CopyTo(new AssignNextAttackId());
        }

        public override HNSFStateAction CopyTo(HNSFStateAction target)
        {
            var t = target as AssignNextAttackId;
            return base.CopyTo(target);
        }
    }
}