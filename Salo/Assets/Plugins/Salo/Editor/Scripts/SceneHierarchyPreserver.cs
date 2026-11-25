using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Hierarchy;
using Unity.Hierarchy.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Salo.Infrastructure.EditorExtensions
{
    /// <summary>
    /// This class is used by EditorBootstrapper to save and restore the scene objects' expanded and selected states
    /// Object paths are saved instead of EntityIds since scenes will be reloaded as part of bootstrapping. Paths
    /// are saved with index numbers to differentiate them from siblings with the same name.
    /// </summary>
    public static class SceneHierarchyPreserver
    {
        // Get the View of first open Hierarchy window, or null if none is open or Legacy Hierarchy is enabled.
        // Hierarchy windows were changed in Unity 6.6. This works for 6.6+ only. NOTE: No caching.
        private static HierarchyView getHierarchyView()
        {
            var window = Resources.FindObjectsOfTypeAll<HierarchyWindow>().FirstOrDefault();
            return window?.View;
        }

        // Hierarchy state is the closed/expanded states of scenes and objects in the Hierarchy window.
        // Failures are logged instead of thrown so they never interrupt bootstrapping.
        public static void SaveHierarchyState()
        {
            try
            {
                saveHierarchyState();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not save the Hierarchy state: {exception}");
            }
        }

        public static void RestoreHierarchyState()
        {
            try
            {
                restoreHierarchyState();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Could not restore the Hierarchy state: {exception}");
            }
        }

        private static void saveHierarchyState()
        {
            var sceneLoadRuntimeData = SOLoaderEditor.GetUniqueAsset<SceneLoadRuntimeDataSO>();

            // Save expanded objects
            sceneLoadRuntimeData.ExpandedObjectPaths = getExpandedPaths();

            // Save selected object
            if (null != Selection.activeGameObject)
            {
                sceneLoadRuntimeData.SelectedObjectPath = getSceneRelativePath(Selection.activeGameObject);
            }
            else
            {
                sceneLoadRuntimeData.SelectedObjectPath = "";
            }
        }

        private static void restoreHierarchyState()
        {
            var sceneLoadRuntimeData = SOLoaderEditor.GetUniqueAsset<SceneLoadRuntimeDataSO>();

            var view = getHierarchyView();
            if (null != view)
            {
                // Make sure the view has nodes for the scenes that were just loaded
                view.Update();

                // Restore scene and object expanded states
                foreach (var path in sceneLoadRuntimeData.ExpandedObjectPaths)
                {
                    var node = findNodeByPath(view, path);
                    if (node == HierarchyNode.Null) continue;

                    view.Expand(node);
                }
            }

            restoreSelection(sceneLoadRuntimeData.SelectedObjectPath);

            EditorApplication.RepaintHierarchyWindow();
        }

        private static string[] getExpandedPaths()
        {
            var view = getHierarchyView();
            if (null == view) return Array.Empty<string>();

            // Convert expanded nodes to scene and GameObject paths. Other nodes are skipped
            var expandedNodes = view.ViewModel.EnumerateNodesWithFlags(HierarchyNodeFlags.Expanded);
            var expandedPaths = new List<string>();
            foreach (var node in expandedNodes)
            {
                // A scene's path is just its name. Eg: TestScene
                if (view.Source.GetNodeTypeHandlerBase(node) is HierarchySceneHandler sceneHandler)
                {
                    expandedPaths.Add(sceneHandler.GetScene(node).name);
                    continue;
                }

                // The node is a game object and not a scene
                GameObject gameObject = EditorUtility.EntityIdToObject(view.Source.GetEntityIdFromNode(node)) as GameObject;
                if (null != gameObject)
                {
                    expandedPaths.Add(getSceneRelativePath(gameObject));
                }
            }

            return expandedPaths.ToArray();
        }

        private static void restoreSelection(string selectedObjectPath)
        {
            if (string.IsNullOrEmpty(selectedObjectPath)) return;

            var selectedObject = findObjectByPath(selectedObjectPath);
            if (null == selectedObject) return;

            Selection.activeGameObject = selectedObject;
            EditorGUIUtility.PingObject(selectedObject);
        }

        private static string getSceneRelativePath(GameObject gameObject)
        {
            var pathParts = new List<string>();
            var currentTransform = gameObject.transform;

            while (null != currentTransform)
            {
                // Assign index to same name objects so they can be identified correctly
                var index = getSiblingIndex(currentTransform, currentTransform.parent);

                // Always add the index, so a name that ends in brackets
                // isn't read as one. Eg: Cube[0], Cube[1], Item[a][0]
                pathParts.Insert(0, $"{currentTransform.name}[{index}]");

                // Continue up till scene root object
                currentTransform = currentTransform.parent;
            }

            // Add Scene name at the top level
            return gameObject.scene.name + "/" + string.Join("/", pathParts); 
        }

        private static int getSiblingIndex(Transform target, Transform parent)
        {
            if (parent == null) // Root objects in scene
            {
                Scene scene = target.gameObject.scene;
                if (!scene.IsValid()) return 0;

                int index = 0;
                foreach (var rootObject in scene.GetRootGameObjects())
                {
                    if (rootObject == target.gameObject) return index; // Object found

                    // Increment index for same name root objects
                    if (rootObject.name == target.name) index++;
                }

                throw new ArgumentException($"Scene root object named {target.name} not found in Scene {target.gameObject.scene.name}");
            }
            else // Non-root objects
            {
                int index = 0;
                foreach (Transform sibling in parent)
                {
                    if (sibling == target) return index; // Object found

                    // Increment index for same name siblings
                    if (sibling.name == target.name) index++;
                }

                throw new ArgumentException($"Object named {target.name} not found in parent named {parent.name}");
            }
        }

        private static GameObject findObjectByPath(string path)
        {
            string[] pathParts = path.Split('/');
            if (pathParts.Length < 2) return null; // Should have scene + object name at least

            Scene scene = SceneManager.GetSceneByName(pathParts[0]); // Path starts with scene name
            if (!scene.IsValid()) return null;

            // Start with the root object and then traverse down its children as long as there are path parts
            var gameObject = findChildFromNameWithIndex(scene.GetRootGameObjects(), pathParts[1]);

            // Continue from the third path part (i = 2) until a part has no matching object
            for (int i = 2; i < pathParts.Length && null != gameObject; i++)
            {
                gameObject = findChildFromNameFromIndex(gameObject.transform, pathParts[i]);
            }

            return gameObject;
        }

        // Get the Hierarchy node for a path saved by getExpandedPaths, or HierarchyNode.Null if not found
        private static HierarchyNode findNodeByPath(HierarchyView view, string path)
        {
            // Scene paths have no '/'. Eg: TestScene
            if (!path.Contains('/'))
            {
                var scene = SceneManager.GetSceneByName(path);
                if (!scene.IsValid()) return HierarchyNode.Null;

                return view.Source.GetNodeTypeHandler<HierarchySceneHandler>().GetOrCreateNode(scene);
            }

            // Object paths. Eg: TestScene/Cube[1]
            var gameObject = findObjectByPath(path);
            if (null == gameObject) return HierarchyNode.Null;

            return view.Source.GetNodeFromEntityId(gameObject.GetEntityId());
        }

        // Cube[1] -> (Cube, 1). Returns false if the index is missing or invalid
        private static bool tryParseNameWithIndex(string nameWithIndex, out string name, out int index)
        {
            name = null;
            index = 0;

            // The index is in the last brackets, since a name can end in brackets too. Eg: Item[a][0]
            int bracketIndex = nameWithIndex.LastIndexOf('[');
            if (bracketIndex == -1 || !nameWithIndex.EndsWith("]")) return false;

            name = nameWithIndex.Substring(0, bracketIndex);
            var indexText = nameWithIndex.Substring(bracketIndex + 1, nameWithIndex.Length - bracketIndex - 2);
            return int.TryParse(indexText, out index);
        }

        private static GameObject findChildFromNameWithIndex(IEnumerable<GameObject> gameObjects, string nameWithIndex)
        {
            if (!tryParseNameWithIndex(nameWithIndex, out var name, out var index)) return null;

            int currentIndex = 0;
            foreach (GameObject gameObject in gameObjects)
            {
                if (gameObject.name != name) continue; // Ignore other objects
                if (currentIndex == index) return gameObject; // Object at the correct index
                currentIndex++; // Object with same name found but index not reached yet. Increment.
            }

            return null; // No match. Eg: game code renamed, destroyed or moved the object
        }

        private static GameObject findChildFromNameFromIndex(Transform parent, string nameWithIndex)
        {
            if (!tryParseNameWithIndex(nameWithIndex, out var name, out var index)) return null;

            int currentIndex = 0;
            foreach (Transform childTransform in parent)
            {
                if (childTransform.name != name) continue; // Ignore other objects
                if (currentIndex == index) return childTransform.gameObject; // Object at the correct index
                currentIndex++; // Object with same name found but index not reached yet. Increment.
            }

            return null; // No match. Eg: game code renamed, destroyed or moved the object
        }
    }
}
