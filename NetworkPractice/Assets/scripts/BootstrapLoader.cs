using UnityEngine;
using UnityEngine.SceneManagement;

public class BootstrapLoader : MonoBehaviour
{
    private const string WAITING_ROOM_SCENE = "WaitingRoom";

    private void Start()
    {
        // 네트워크를 시작하기 전이므로 Unity의 SceneManager로 넘어감
        SceneManager.LoadScene(WAITING_ROOM_SCENE);
    }
}
