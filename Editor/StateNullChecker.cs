using HnSF.core.state;
using UnityEditor;

namespace HnSF
{
    public class StateNullChecker: EditorWindow
    {
        [MenuItem("Tools/HnSF/State Null Checker")]
        public static void UpdateStates()
        {
            var assetGuids = AssetDatabase.FindAssets($"t:{nameof(HNSFState)}");

            foreach (var guid in assetGuids)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<HNSFState>(assetPath);
                if(asset == null)
                    continue;
                
                asset.CheckForErrors();
            }
        }
    }
}