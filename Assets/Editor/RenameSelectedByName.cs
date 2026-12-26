using System.Linq;
using UnityEditor;
using UnityEngine;

public static class RenameSelectedByName
{
    [MenuItem("Tools/Rename/Selected (From Top Name)")]
    private static void Rename()
    {
        var selected = Selection.gameObjects;
        if (selected.Length == 0) return;

        // Hierarchyの上から順に並べる
        var ordered = selected
            .OrderBy(go => GetHierarchyPath(go.transform))
            .ToArray();

        // 一番上のオブジェクト名を基準にする
        string baseName = ordered[0].name;

        Undo.RecordObjects(ordered, "Rename Selected Objects");

        for (int i = 0; i < ordered.Length; i++)
        {
            ordered[i].name = $"{baseName}_{i + 1}";
            EditorUtility.SetDirty(ordered[i]);
        }
    }

    private static string GetHierarchyPath(Transform t)
    {
        string path = t.GetSiblingIndex().ToString("D6");
        while (t.parent != null)
        {
            t = t.parent;
            path = t.GetSiblingIndex().ToString("D6") + "/" + path;
        }
        return path;
    }
}