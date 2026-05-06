using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace DungeonRunner.Editor
{
    [InitializeOnLoad]
    public static class PrototypeSceneAutoOpen
    {
        private const string ScenePath = "Assets/Scenes/Prototype_Run.unity";
        private const string SessionKey = "DungeonRunner.PrototypeSceneAutoOpen";

        static PrototypeSceneAutoOpen()
        {
            EditorApplication.delayCall += OpenPrototypeSceneIfNeeded;
        }

        private static void OpenPrototypeSceneIfNeeded()
        {
            if (SessionState.GetBool(SessionKey, false))
            {
                return;
            }

            SessionState.SetBool(SessionKey, true);

            var activeScene = SceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(activeScene.path) || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }
    }
}

