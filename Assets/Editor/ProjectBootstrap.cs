#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SandboxVR.Editor
{
    /// <summary>
    /// Creates a simple desktop-preview room. This is not yet the final XR player scene.
    /// Run via Tools > Sandbox VR > Create Preview Room.
    /// </summary>
    public static class ProjectBootstrap
    {
        [MenuItem("Tools/Sandbox VR/Create Preview Room")]
        public static void CreatePreviewRoom()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Preview Floor";
            floor.transform.position = new Vector3(0f, -0.1f, 0f);
            floor.transform.localScale = new Vector3(6f, 0.2f, 6f);

            CreateWall("Back Wall", new Vector3(0f, 1.5f, 3f), new Vector3(6f, 3f, 0.2f));
            CreateWall("Left Wall", new Vector3(-3f, 1.5f, 0f), new Vector3(0.2f, 3f, 6f));
            CreateWall("Right Wall", new Vector3(3f, 1.5f, 0f), new Vector3(0.2f, 3f, 6f));

            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "Test Table";
            table.transform.position = new Vector3(0f, 0.75f, 1f);
            table.transform.localScale = new Vector3(1.6f, 0.15f, 1f);

            CreatePhysicsCube("Red Test Cube", new Vector3(-0.35f, 1.25f, 1f), Color.red);
            CreatePhysicsCube("Blue Test Cube", new Vector3(0.35f, 1.25f, 1f), Color.blue);

            var marker = new GameObject("Project Info");
            marker.AddComponent<SandboxVR.ProjectInfo>();

            EditorSceneManager.MarkSceneDirty(scene);
            const string path = "Assets/Scenes/PreviewRoom.unity";
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, path);
            AssetDatabase.Refresh();
            Debug.Log($"Sandbox VR preview room created at {path}");
        }

        private static void CreateWall(string name, Vector3 position, Vector3 scale)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = position;
            wall.transform.localScale = scale;
        }

        private static void CreatePhysicsCube(string name, Vector3 position, Color color)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.position = position;
            var renderer = cube.GetComponent<Renderer>();
            var material = new Material(Shader.Find("Standard"));
            material.color = color;
            renderer.sharedMaterial = material;
            cube.AddComponent<Rigidbody>();
        }
    }
}
#endif
