#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SandboxVR.Editor
{
    public static class XRSceneBootstrap
    {
        [MenuItem("Tools/Sandbox VR/Create Initial XR Scene")]
        public static void CreateInitialXRScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var origin = new GameObject("XR Player");
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(origin.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.03f;
            cameraObject.AddComponent<AudioListener>();

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Floor";
            floor.transform.position = new Vector3(0f, -0.1f, 1f);
            floor.transform.localScale = new Vector3(5f, 0.2f, 5f);

            var runtime = origin.AddComponent<SandboxVR.SandboxXRScene>();
            var serialized = new SerializedObject(runtime);
            serialized.FindProperty("xrCamera").objectReferenceValue = camera;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/InitialXRScene.unity");
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/InitialXRScene.unity", true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Initial XR scene created. Configure Android OpenXR + PICO support and import the FAB hand rig before device testing.");
        }
    }
}
#endif