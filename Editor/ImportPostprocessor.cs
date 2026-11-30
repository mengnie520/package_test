using UnityEditor;

namespace com.company.test.editor
{
    public class ImportPostprocessor : AssetPostprocessor
    {
        // 注意这是 static 方法，不能访问 assetImporter
        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (importedAssets.Length > 0)
            {
                UnityEngine.Debug.Log("本次导入 " + importedAssets.Length + " 个资产");
            }
        }
    }
}