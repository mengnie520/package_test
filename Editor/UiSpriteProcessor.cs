using UnityEditor;

namespace com.company.test.editor
{
    public class UiSpriteProcessor : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            // 只处理 UI 目录下的贴图，别的直接跳过
            if (!assetPath.Contains("/UI/"))
            {
                return;
            }

            // assetImporter 在纹理阶段一定是 TextureImporter
            TextureImporter importer = (TextureImporter)assetImporter;

            // UI 图片统一设成 Sprite，省去每张手动切换
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;

            // UI 贴图一般不需要 mipmap，关掉可省约 33% 显存
            importer.mipmapEnabled = false;
        }
    }
}