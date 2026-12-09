using Photon.Deterministic;
using System;
using System.Collections.Generic;
using System.Linq;
using HnSF.core.state.actions;
using HnSF.core.state.decisions;
using Quantum;
using Quantum.Addons.GameTags;
#if QUANTUM_UNITY
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
#endif

namespace HnSF.core.state
{
    [System.Serializable]
    public unsafe partial class HNSFState : AssetObject
    {
        [Header("General")]
        public string Label;
        public string displayName;
        public AssetRef<Tag>[] tags = Array.Empty<AssetRef<Tag>>();
        public GameTagCollection gameTags = new GameTagCollection();
        public bool useBaseState;
        public bool processBaseStateFirst;
        public AssetRef<HNSFState> baseState;
        public int totalFrames = 10;
        public bool autoIncrement = true;
        public bool autoLoop = true;
        public int autoLoopFrame = 1;
        public bool clearInputBuffer;
        public bool dontClearHitEntities;
        public AssetRef<Tag> stateType;
        public int moveHitCounter = 1;
        public bool applyToAllMovesets = true;
        [DrawIf(nameof(applyToAllMovesets), false)]
        public AssetRef<Tag>[] movesetTags = new AssetRef<Tag>[1];
        public AssetRef<Tag> sharedStateTag;
        public StateGroundedType initialGroundedState;
#if QUANTUM_UNITY
        [SerializeReference, SubclassSelector]
#endif
        public HNSFStateAction[] data = Array.Empty<HNSFStateAction>();
#if QUANTUM_UNITY
        [SerializeField]
#endif
        public Dictionary<StateActionGroupTyping, StateActionGrouping> actionGroupings = new Dictionary<StateActionGroupTyping, StateActionGrouping>();
        
        
        [Header("Combo Decay")] 
        public AssetRef<HNSFState> countsAsStateForDecay;
        public bool incrementStateCounter = true;
        
        [Header("Conditions")]
#if QUANTUM_UNITY
        [SerializeReference, SubclassSelector]
#endif
        public HNSFStateDecision[] conditions = Array.Empty<HNSFStateDecision>();

        public AssetRef<InputConditionListAsset>[] defaultInputConditions = Array.Empty<AssetRef<InputConditionListAsset>>();

        public List<HNSFStateIgnoredAction> ignoredActions = new List<HNSFStateIgnoredAction>();

        // Realtime Data
        [NonSerialized] public Dictionary<AssetRef<HNSFState>, HashSet<int>> ignoredActionsDictionary = new Dictionary<AssetRef<HNSFState>, HashSet<int>>();
        [NonSerialized] public HashSet<AssetRef<Tag>> allTags = new HashSet<AssetRef<Tag>>();
        [NonSerialized] public GameTagCollection allGameTags = new GameTagCollection();
        [NonSerialized] public AssetRef<Tag> realSharedStateTag;
        [NonSerialized] public Dictionary<StateActionGroupTyping, StateActionGrouping> allActionGroupings = new Dictionary<StateActionGroupTyping, StateActionGrouping>();

        #if UNITY_EDITOR
        public void CheckForErrors()
        {
            if (data == null)
                return;

            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] == null)
                {
                    Debug.Log($"{name}({displayName}): Index {i} is null.", this);
                    continue;
                }

                CheckForErrorsRecursive(data[i], $"{i}");
            }
        }

        private void CheckForErrorsRecursive(HNSFStateAction hnsfStateAction, string history)
        {
            if (hnsfStateAction.children == null)
                return;

            for (var index = 0; index < hnsfStateAction.children.Length; index++)
            {
                var child = hnsfStateAction.children[index];
                if (child == null)
                {
                    Debug.Log($"{name}({displayName}): {history}: {index} is null.", this);
                    continue;
                }

                CheckForErrorsRecursive(child, history + $",{index}");
            }
        }
        #endif

        public void RebuildGroups()
        {
            actionGroupings.Clear();

            if (data == null)
                return;
            
            for (int i = 0; i < data.Length; i++)
            {
                if(data[i] == null)
                    continue;

                FillGroupFromActionRecursive(data[i], actionGroupings);
            }
            
            #if UNITY_EDITOR
            EditorUtility.SetDirty(this);
            #endif
        }

        private void FillGroupFromActionRecursive(HNSFStateAction hnsfStateAction, Dictionary<StateActionGroupTyping, StateActionGrouping> groupingDict)
        {
            foreach (StateActionGroupTyping flag in Enum.GetValues(typeof(StateActionGroupTyping)))
            {
                if (flag == StateActionGroupTyping.None || (hnsfStateAction.GroupType & flag) != flag)
                    continue;

                if (!groupingDict.TryGetValue(flag, out var grouping))
                {
                    grouping = new StateActionGrouping();
                    groupingDict.Add(flag, grouping);
                }

                grouping.data.Add(hnsfStateAction);
            }
            
            if (hnsfStateAction.children == null)
                return;
            
            foreach (var child in hnsfStateAction.children)
                FillGroupFromActionRecursive(child, groupingDict);
        }

        public override void Loaded(IResourceManager resourceManager)
        {
            base.Loaded(resourceManager);
            ignoredActionsDictionary.Clear();
            BuildIgnoreDictionary(resourceManager, ignoredActionsDictionary);
            allTags.Clear();
            allGameTags = new GameTagCollection();
            CollectAllTags(resourceManager, allTags);
            CollectAllGameTags(resourceManager, allGameTags);
            GetRealSharedStateTagRecursive(resourceManager, out realSharedStateTag);
            CollectAllActionGroupsRecursive(resourceManager, this, allActionGroupings);
        }

        private void CollectAllActionGroupsRecursive(IResourceManager resourceManager, HNSFState state, Dictionary<StateActionGroupTyping, StateActionGrouping> allGroupings)
        {
            foreach (var t in state.actionGroupings)
            {
                if (!allGroupings.TryGetValue(t.Key, out var sag))
                {
                    sag = new StateActionGrouping();
                    allGroupings.Add(t.Key, sag);
                }

                foreach (var v in t.Value.data)
                {
                    sag.data.Add(v);
                }
            }

            if (state.useBaseState && resourceManager.TryGetAsset(state.baseState, out var baseStateAsset))
            {
                CollectAllActionGroupsRecursive(resourceManager, baseStateAsset, allGroupings);
            }
        }

        private void GetRealSharedStateTagRecursive(IResourceManager resourceManager, out AssetRef<Tag> gotRealSharedStateTag)
        {
            gotRealSharedStateTag = sharedStateTag;
            
            if (gotRealSharedStateTag != default || useBaseState == false || baseState == default)
                return;
            
            if (resourceManager.TryGetAsset(baseState, out var baseStateAsset))
            {
                baseStateAsset.GetRealSharedStateTagRecursive(resourceManager, out gotRealSharedStateTag);
            }
        }

        protected virtual void CollectAllTags(IResourceManager resourceManager, HashSet<AssetRef<Tag>> tagSet)
        {
            foreach(var t in tags) tagSet.Add(t);
            if(useBaseState && resourceManager.TryGetAsset(baseState, out var baseStateAsset)) baseStateAsset.CollectAllTags(resourceManager, tagSet);
        }
        
        private void CollectAllGameTags(IResourceManager resourceManager, GameTagCollection gameTagCollection)
        {
            foreach (var t in gameTags.Tags)
            {
                if(!gameTagCollection.Tags.Contains(t)) 
                    gameTagCollection.Tags.Add(t);
            }
            if(useBaseState && resourceManager.TryGetAsset(baseState, out var baseStateAsset)) baseStateAsset.CollectAllGameTags(resourceManager, gameTagCollection);
        }
        
        protected virtual void BuildIgnoreDictionary(IResourceManager resourceManager, Dictionary<AssetRef<HNSFState>, HashSet<int>> dict)
        {
            foreach (var ia in ignoredActions)
            {
                if(!dict.ContainsKey(ia.stateRef)) dict.Add(ia.stateRef, new HashSet<int>());
                dict[ia.stateRef].Add(ia.actionId);
            }
            
            if(useBaseState && resourceManager.TryGetAsset(baseState, out var baseStateAsset)) baseStateAsset.BuildIgnoreDictionary(resourceManager, dict);
        }

        /// <summary>
        /// Executes the state with the information given.
        /// </summary>
        /// <param name="frame"></param>
        /// <param name="deltaTime"></param>
        /// <param name="hfsmData"></param>
        /// <param name="entity"></param>
        /// <param name="whitelist"></param>
        /// <param name="blacklist"></param>
        /// <returns>If a transition occurs, returns True.</returns>
        public virtual Boolean Execute(ref FrameThreadSafe frame, FP deltaTime, HNSFStateAgentData* hnsfData, EntityRef entity,
            ref HNSFStateContext context)
        {
            return Execute(ref frame, deltaTime, hnsfData, entity, ref context, ignoredActionsDictionary);
        }
        
        public virtual Boolean Execute(ref FrameThreadSafe frame, FP deltaTime, HNSFStateAgentData* hnsfData, EntityRef entity, ref HNSFStateContext context, Dictionary<AssetRef<HNSFState>, HashSet<int>> ignored)
        {
            if (useBaseState && processBaseStateFirst)
            {
                var bs = frame.FindAsset<HNSFState>(this.baseState.Id);
                bs.Execute(ref frame, deltaTime, hnsfData, entity, ref context, ignored);
            }
            
            for (int i = 0; i < data.Length; i++)
            {
                if(ignored != null && ignored.ContainsKey(this) && ignored[this].Contains(data[i].id)) continue;
                data[i].Execute(ref frame, entity, hnsfData, ref context);
            }
            
            if (useBaseState && !processBaseStateFirst)
            {
                var bs = frame.FindAsset<HNSFState>(this.baseState.Id);
                bs.Execute(ref frame, deltaTime, hnsfData, entity, ref context, ignored);
            }
            return false;
        }

        public virtual bool CheckConditions(Frame frame, EntityRef entity, ref HNSFStateContext stateContext)
        {
            if (conditions == null || conditions.Length == 0) return true;
            foreach (var d in conditions)
            {
                if (d.Decide(frame, entity, ref stateContext) == false) return false;
            }
            return true;
        }
        
        public virtual HNSFStateAction GetStateActionById(int id)
        {
            foreach (var t in data)
            {
                if (t.id == id) return t;
            }

            return default;
        }

        public virtual int GetStateActionIndexById(int id)
        {
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i].id == id) return i;
            }
            return -1;
        }

        public virtual int GenerateValidActionId()
        {
            int validId = 0;

            for (int i = 0; i < data.Length; i++)
            {
                validId = Math.Max(validId, data[i].GetHighestId());
            }
            
            return validId+1;
        }

        public virtual void CopyTo(HNSFState target)
        {
            target.Label = Label;
            target.displayName = displayName;
            target.tags = new AssetRef<Tag>[tags.Length];
            Array.Copy(tags, target.tags, tags.Length);
            target.gameTags = new GameTagCollection
            {
                Tags = gameTags.Tags.ToList()
            };
            target.useBaseState = useBaseState;
            target.processBaseStateFirst = processBaseStateFirst;
            target.baseState = baseState;
            target.totalFrames = totalFrames;
            target.autoIncrement = autoIncrement;
            target.autoLoop = autoLoop;
            target.autoLoopFrame = autoLoopFrame;
            target.clearInputBuffer = clearInputBuffer;
            target.dontClearHitEntities = dontClearHitEntities;
            target.stateType = stateType;
            target.moveHitCounter = moveHitCounter;
            target.applyToAllMovesets = applyToAllMovesets;
            target.movesetTags = new AssetRef<Tag>[movesetTags.Length];
            Array.Copy(movesetTags, target.movesetTags, movesetTags.Length);
            target.sharedStateTag = sharedStateTag;

            target.defaultInputConditions = new AssetRef<InputConditionListAsset>[defaultInputConditions.Length];
            Array.Copy(defaultInputConditions, target.defaultInputConditions, defaultInputConditions.Length);
            target.ignoredActions = ignoredActions.ToList();
        }

        public virtual void CopyDataTo(HNSFState target)
        {
            target.data = new HNSFStateAction[data.Length];
            target.conditions = new HNSFStateDecision[conditions.Length];
            
            for (int i = 0; i < data.Length; i++)
            {
                target.data[i] = data[i].Copy();
            }

            for (int i = 0; i < conditions.Length; i++)
            {
                target.conditions[i] = conditions[i].Copy();
            }
        }
    }
}