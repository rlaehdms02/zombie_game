using UnityEngine;

public class ExitOnESC : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // 에디터일 경우 실행 종료
#else
            Application.Quit(); // 빌드된 게임일 경우 종료
#endif
        }
    }
}
