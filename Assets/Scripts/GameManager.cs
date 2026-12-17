using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    public static GameManager Instance
    {
        get
        {
            if (instance == null)
                instance = FindObjectOfType<GameManager>();

            return instance;
        }
    }

    private int score;
    public bool isGameover { get; private set; }

    private int savedDefense = 0;
    private float savedAttackPower = 25f;

    private void Awake()
    {
        if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject); // 씬 넘어가도 유지됨
    }

    public void AddScore(int newScore)
    {
        if (!isGameover)
        {
            score += newScore;
            UIManager.Instance.UpdateScoreText(score);
            Debug.Log($"점수 +{newScore}점! 현재 점수: {score}");
        }
    }

    public void EndGame()
    {
        isGameover = true;
        UIManager.Instance.SetActiveGameoverUI(true);
    }

    // 방어력 저장/불러오기
    public void SaveDefense(int value) => savedDefense = value;
    public int LoadDefense() => savedDefense;
    public void ResetDefense() => savedDefense = 0;

    // 공격력 저장/불러오기
    public void SaveAttack(float value) => savedAttackPower = value;
    public float LoadAttack() => savedAttackPower;
    public void ResetAttack() => savedAttackPower = 25f;
}
