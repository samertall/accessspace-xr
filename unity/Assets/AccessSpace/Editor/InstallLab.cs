using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace AccessSpace {
public static class InstallLab {
    [MenuItem("AccessSpace/Install lab in current scene")]
    public static void Install() {
        if(Object.FindFirstObjectByType<AccessSpaceLab>()) { Debug.Log("AccessSpace lab already installed."); return; }
        var root=new GameObject("AccessSpace Lab"); Undo.RegisterCreatedObjectUndo(root,"Install AccessSpace Lab");
        var lab=root.AddComponent<AccessSpaceLab>(); lab.viewCamera=Camera.main;
        Selection.activeGameObject=root; EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("Lab installed. Assign the PICO XR camera if MainCamera is not tagged, then save the scene.");
    }
}
}
