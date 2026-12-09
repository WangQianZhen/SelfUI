#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class LibraryTestWindow : EditorWindow
{
    private static readonly string[] Names = { "美人樹", "合子草", "土丁桂", "水丁香", "臺灣水龍" };
    [MenuItem("Tools/S4/Collection Test")]
    public static void Open() => GetWindow<LibraryTestWindow>("S4 Collection Test");
    private void OnGUI()
    {
        EditorGUILayout.HelpBox("僅供開發測試。操作會修改本機植物收藏紀錄，不會修改場景或正式 UI。", MessageType.Info);
        int count = 0;
        for (int i = 0; i < LibraryManager.PlantCount; i++)
            if (LibraryManager.IsCollected(i)) count++;
        EditorGUILayout.LabelField("收藏進度", count + "/" + LibraryManager.PlantCount);
        for (int i = 0; i < LibraryManager.PlantCount; i++)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(Names[i], LibraryManager.IsCollected(i) ? "已收藏" : "未收藏");
            using (new EditorGUI.DisabledScope(LibraryManager.IsCollected(i)))
                if (GUILayout.Button("解鎖")) { LibraryManager.CollectScannedPlant(i + 1); RefreshScene(); }
            EditorGUILayout.EndHorizontal();
        }
        if (GUILayout.Button("全部解鎖"))
        {
            for (int i = 0; i < LibraryManager.PlantCount; i++) LibraryManager.CollectScannedPlant(i + 1);
            RefreshScene();
        }
        if (GUILayout.Button("重置收藏") && EditorUtility.DisplayDialog("重置收藏", "清除本機五種植物收藏紀錄？", "重置", "取消"))
        {
            for (int i = 0; i < LibraryManager.PlantCount; i++) PlayerPrefs.DeleteKey("PlantCollected_" + i);
            PlayerPrefs.Save();
            RefreshScene();
        }
    }
    private void RefreshScene()
    {
        if (EditorApplication.isPlaying)
            foreach (var manager in Object.FindObjectsByType<LibraryManager>(FindObjectsSortMode.None)) manager.Refresh();
        Repaint();
    }
    private void OnInspectorUpdate() => Repaint();
}
#endif
