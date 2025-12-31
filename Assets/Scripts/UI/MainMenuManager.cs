using UnityEngine;
using UnityEngine.SceneManagement;

namespace DrillFragn.UI
{
    public class MainMenuManager : MonoBehaviour
    {
        public string gameSceneName = "GameScene";

        public void OnStartMissionClicked()
        {
            SceneManager.LoadScene(gameSceneName);
        }

        public void OnQuitClicked()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        public void OnOptionsClicked()
        {
            Debug.Log("Options menu not implemented yet.");
        }
    }
}
