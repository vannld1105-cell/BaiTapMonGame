using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GoblinGame
{
    /// <summary>Điều khiển trận đánh: thả goblin theo từng đợt, theo dõi thắng thua, rồi chuyển sang scene GameOver.</summary>
    public class BattleManager : MonoBehaviour
    {
        public PlayerController player;
        public GoblinAI goblinPrefab;
        public Transform[] spawnPoints;
        public BattleHUD hud;

        [Tooltip("Số goblin của mỗi đợt")]
        public int[] waves = { 3, 5, 8 };
        public float timeBetweenWaves = 2.5f;
        public float healBetweenWaves = 25f;

        public string gameOverScene = "GameOver";
        public string mainMenuScene = "MainMenu";

        Health playerHealth;
        int currentWave;
        int alive;
        int kills;
        float startTime;
        bool ended;

        void Start()
        {
            startTime = Time.time;
            playerHealth = player.GetComponent<Health>();
            playerHealth.Died += _ => EndBattle(false);
            playerHealth.Changed += (c, m) => { if (hud) hud.SetHealth(c, m); };

            if (hud)
            {
                hud.SetHealth(playerHealth.Current, playerHealth.maxHealth);
                hud.SetKills(0);
            }
            StartCoroutine(RunWaves());
        }

        void Update()
        {
            if (GameInput.BackPressed()) SceneManager.LoadScene(mainMenuScene);
        }

        IEnumerator RunWaves()
        {
            for (currentWave = 0; currentWave < waves.Length; currentWave++)
            {
                if (hud)
                {
                    hud.SetWave(currentWave + 1, waves.Length);
                    hud.ShowBanner($"Đợt {currentWave + 1}/{waves.Length}");
                }
                yield return new WaitForSeconds(1.5f);
                if (ended) yield break;

                yield return SpawnWave(waves[currentWave]);
                while (alive > 0 && !ended) yield return null;
                if (ended) yield break;

                if (currentWave < waves.Length - 1)
                {
                    playerHealth.Heal(healBetweenWaves);
                    if (hud) hud.ShowBanner("Hoàn thành đợt! (+máu)");
                    yield return new WaitForSeconds(timeBetweenWaves);
                }
            }
            EndBattle(true);
        }

        IEnumerator SpawnWave(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (ended) yield break;
                var point = spawnPoints[Random.Range(0, spawnPoints.Length)];
                Vector3 pos = point.position + new Vector3(Random.Range(-1.5f, 1.5f), 0f, Random.Range(-1.5f, 1.5f));
                Vector3 look = player.transform.position - pos;
                look.y = 0f;
                var goblin = Instantiate(goblinPrefab, pos, look.sqrMagnitude > 0.01f ? Quaternion.LookRotation(look) : Quaternion.identity);
                goblin.SetTarget(playerHealth);
                goblin.Killed += OnGoblinKilled;
                alive++;
                yield return new WaitForSeconds(0.4f);
            }
        }

        void OnGoblinKilled(GoblinAI goblin)
        {
            alive--;
            kills++;
            if (hud) hud.SetKills(kills);
        }

        void EndBattle(bool won)
        {
            if (ended) return;
            ended = true;

            GameResult.HasResult = true;
            GameResult.Won = won;
            GameResult.Kills = kills;
            GameResult.TotalWaves = waves.Length;
            GameResult.WavesCleared = won ? waves.Length : currentWave;
            GameResult.DurationSeconds = Time.time - startTime;

            if (hud) hud.ShowBanner(won ? "CHIẾN THẮNG!" : "BẠN ĐÃ GỤC NGÃ...", 10f);
            StartCoroutine(LoadGameOver());
        }

        IEnumerator LoadGameOver()
        {
            yield return new WaitForSeconds(2.5f);
            SceneManager.LoadScene(gameOverScene);
        }
    }
}
