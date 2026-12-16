using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public class Stage2FoliageColliderFix
{
    private const float MinimumRadius = 3.0f;

    private static List<CapsuleCollider> FindColliders()
    {
        List<CapsuleCollider> results =
            new List<CapsuleCollider>();

        GameObject[] roots =
            EditorSceneManager.GetActiveScene().GetRootGameObjects();

        GameObject stage2 = null;

        foreach (GameObject root in roots)
        {
            if (root.name == "Scene_03")
            {
                stage2 = root;
                break;
            }
        }

        if (stage2 == null)
        {
            Debug.LogError("Stage 2: Scene_03 not found.");
            return results;
        }

        Transform trees = stage2.transform.Find("MEP_Trees");

        if (trees == null)
        {
            Debug.LogError("Stage 2: MEP_Trees not found.");
            return results;
        }

        CapsuleCollider[] colliders =
            trees.GetComponentsInChildren<CapsuleCollider>(true);

        foreach (CapsuleCollider collider in colliders)
        {
            if (!collider.enabled || collider.isTrigger)
                continue;

            MeshFilter meshFilter =
                collider.GetComponent<MeshFilter>();

            if (meshFilter == null || meshFilter.sharedMesh == null)
                continue;

            string meshName =
                meshFilter.sharedMesh.name.ToLowerInvariant();

            bool isFoliage =
                meshName.Contains("leaf") ||
                meshName.Contains("foliage") ||
                meshName.Contains("leaves");

            if (isFoliage && collider.radius >= MinimumRadius)
            {
                results.Add(collider);
            }
        }

        return results;
    }

    [MenuItem("Dark Tools/Stage 2/Preview Foliage Colliders")]
    public static void Preview()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode first.");
            return;
        }

        List<CapsuleCollider> colliders = FindColliders();

        foreach (CapsuleCollider collider in colliders)
        {
            Debug.Log(
                "Candidate: " + collider.gameObject.name +
                " | Radius: " + collider.radius +
                " | Height: " + collider.height,
                collider.gameObject);
        }

        Debug.Log(
            "STAGE 2 PREVIEW: " + colliders.Count +
            " oversized foliage colliders found. " +
            "No changes made.");
    }

    [MenuItem("Dark Tools/Stage 2/Disable Foliage Colliders")]
    public static void DisableColliders()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Exit Play Mode first.");
            return;
        }

        List<CapsuleCollider> colliders = FindColliders();

        if (colliders.Count == 0)
        {
            Debug.Log("No matching enabled colliders found.");
            return;
        }

        bool confirmed = EditorUtility.DisplayDialog(
            "Stage 2 Foliage Correction",
            "Disable " + colliders.Count +
            " oversized foliage colliders in Scene_03?",
            "Disable",
            "Cancel");

        if (!confirmed)
            return;

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();

        Undo.SetCurrentGroupName(
            "Disable Stage 2 Foliage Colliders");

        foreach (CapsuleCollider collider in colliders)
        {
            Undo.RecordObject(
                collider, "Disable Foliage Collider");

            collider.enabled = false;

            PrefabUtility.RecordPrefabInstancePropertyModifications(
                collider);

            EditorUtility.SetDirty(collider);
        }

        Undo.CollapseUndoOperations(undoGroup);

        EditorSceneManager.MarkSceneDirty(
            EditorSceneManager.GetActiveScene());

        Debug.Log(
            "STAGE 2 COMPLETE: " + colliders.Count +
            " oversized foliage colliders disabled.");
    }
}