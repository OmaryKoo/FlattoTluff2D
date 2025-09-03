using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButtonHandler : MonoBehaviour
{
    public void LoadStage2DScene()
    {
        SceneManager.LoadScene("Stage2DScene");
    }
}
