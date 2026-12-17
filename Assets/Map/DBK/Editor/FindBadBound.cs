using UnityEditor;
using UnityEngine;

public static class FindBadBounds
{
    [MenuItem("Tools/범위 벗어나는 오브젝트 검색")]
    static void CheckBounds()
    {
        int count = 0;
        foreach (var go in Object.FindObjectsOfType<GameObject>())
        {
            Vector3 pos = go.transform.position;
            Vector3 scale = go.transform.lossyScale;
            if (pos.sqrMagnitude > 1e10f
                || scale.x > 1e4f || scale.y > 1e4f || scale.z > 1e4f)
            {
                Debug.LogWarning($"[{++count}] {go.name} ▶ 위치 {pos}, 스케일 {scale}", go);
            }
        }
        if (count == 0)
            Debug.Log("✔️ 모든 오브젝트 범위 정상");
    }
}
