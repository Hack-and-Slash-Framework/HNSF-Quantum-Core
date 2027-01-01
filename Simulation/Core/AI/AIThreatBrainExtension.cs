namespace Quantum
{
    public unsafe partial struct AIThreatBrain
    {
        public void Cleanup(Frame frame, EntityRef groupKey, bool destroyEntity)
        {
            var genericControlManager = frame.GetOrAddSingleton<GenericGroupControlManager>();
            genericControlManager.Remove(frame, groupKey, scriptEntityRef, destroyEntity);
        }
        
        public void ClearDefensiveAction(Frame frame)
        {
            combatActionAssetRef = default;
            comboIndex = -1;
            defendingStatus = ExecutingDefenseStatus.None;
        }
    }
}