using UnityEngine;
using UnityEngine.SceneManagement;
// 네임스페이스(namespace, 이름 공간)

public class GameFlow2D : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float damageInterval = 1.0f;
    [SerializeField] private float survivalTime = 30.0f;

    [SerializeField] private EnemySpawner enemySpawner;

    private int health;
    private float nextDamageTime;
    private float remainingTime;

    private bool gameEnded; // 게임이 끝났는지의 여부를 저장할 변수.
    private string resultText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1.0f;

        health = maxHealth;
        nextDamageTime = Time.time; // 현재 시간.

        remainingTime = survivalTime;
        gameEnded = false;
        resultText = string.Empty;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryContactDamage(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TryContactDamage(collision);
    }

    private void TryContactDamage(Collision2D collision)
    {
        if(gameEnded == true)
        {
            return;
        }

        if(collision.gameObject.layer != LayerMask.NameToLayer("Enemy"))
        {
            return;
        }

        if(Time.time < nextDamageTime)
        {
            return;
        }

        health = Mathf.Max(0, health - contactDamage);
        nextDamageTime = Time.time + damageInterval;

        if (health <= 0)
        {
            // 사망했으므로 게임 오버 처리.            
            EndGame("You Lose!!!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(gameEnded == true)
        {
            // R 키를 누르면 게임 재시작 (게임이 종료 상태일때만)
            if (Input.GetKeyDown(KeyCode.R) == true)
            {
                // 게임 재시작 (현재 씬을 재로딩)
                RestartGame();
            }

            return;
        }

        remainingTime = Mathf.Max(0, remainingTime - Time.deltaTime);
        if(remainingTime <= 0.0f)
        {
            // 승리 처리.
            EndGame("You Win!!!");
        }
    }

    private void EndGame(string result)
    {
        if(gameEnded == true)
        {
            return;
        }

        gameEnded = true;
        resultText = result;

        // 플레이어의 이동, 자동 공격, 적 생성 기능을 비활성화.
        //GetComponent<PlayerMovement2D>().enabled = false;
        PlayerMovement2D movement = GetComponent<PlayerMovement2D>();
        //GetComponent<PlayerAutoAttack>().enabled = false;
        PlayerAutoAttack attack = GetComponent<PlayerAutoAttack>();
        if(movement != null)
        {
            movement.enabled = false;
        }
        else
        {
            Debug.LogWarning("PlayerMovement2D 컴포넌트 참조 연결 실패");
        }

        if(attack != null)
        {
            attack.enabled = false;
        }
        else
        {
            Debug.LogWarning("PlayerAutoAttack 컴포넌트 참조 연결 실패");
        }

        if(enemySpawner != null)
        {
            enemySpawner.enabled = false;
        }
        else
        {
            Debug.LogWarning("EnemySpawner 컴포넌트 참조 연결 실패");
        }

        // 게임 시간을 멈춘다.
        Time.timeScale = 0.0f;
    }

    void RestartGame()
    {
        Time.timeScale = 1.0f;

        // 씬의 이름 또는 씬의 번호로 로딩할 수 있다.
        // SceneManager.GetActiveScene() - 현재 활성화 되어 있는 씬의 정보를 가져오는 메서드.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        // SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnGUI()
    {
        GUI.Box(new Rect(12, 12, 220, 60), "HP: " + health + " / " + maxHealth + "\nTime: " + Mathf.CeilToInt(remainingTime));

        if(gameEnded == true)
        {
            GUI.Box(new Rect(12, 80, 220, 48), resultText + "\nPress R to restart");
        }
    }
}
