using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Bigico.Game
{
    /// <summary>
    /// Runs one offline match: spawns bots, shows the HUD, decides win or lose.
    /// The ground must have a collider so bots can be placed on it.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Match")]
        [SerializeField] private Health player;
        [SerializeField] private Weapon playerWeapon;
        [SerializeField] private SafeZone safeZone;
        [SerializeField] private BotAI botPrefab;
        [SerializeField] private int botCount = 15;
        [SerializeField] private float spawnRadius = 100f;

        [Header("HUD (UnityEngine.UI.Text)")]
        [SerializeField] private Text healthText;
        [SerializeField] private Text ammoText;
        [SerializeField] private Text aliveText;
        [SerializeField] private Text zoneText;
        [SerializeField] private Text messageText;

        private int botsAlive;
        private bool matchOver;

        private void Start()
        {
            Time.timeScale = 1f;
            if (messageText != null) messageText.text = string.Empty;

            if (player != null)
            {
                player.Changed += OnPlayerHealthChanged;
                player.Died += OnPlayerDied;
                OnPlayerHealthChanged(player.Current, player.Max);
                if (safeZone != null) safeZone.Register(player);
            }

            if (playerWeapon != null)
            {
                playerWeapon.Changed += RefreshAmmo;
                RefreshAmmo();
            }

            SpawnBots();
            RefreshAlive();
        }

        private void Update()
        {
            if (zoneText != null && safeZone != null)
            {
                zoneText.text = "Zone " + safeZone.PhaseNumber + "  radius " + Mathf.RoundToInt(safeZone.CurrentRadius);
            }

            if (matchOver)
            {
                bool restart = Input_RestartPressed();
                if (restart) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        private static bool Input_RestartPressed()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Return)) return true;
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) return true;
#endif
            return false;
        }

        private void SpawnBots()
        {
            if (botPrefab == null) return;

            for (int i = 0; i < botCount; i++)
            {
                Vector2 offset = Random.insideUnitCircle * spawnRadius;
                Vector3 probe = new Vector3(transform.position.x + offset.x, 200f, transform.position.z + offset.y);
                if (!Physics.Raycast(probe, Vector3.down, out RaycastHit ground, 400f, ~0, QueryTriggerInteraction.Ignore))
                {
                    continue;
                }

                BotAI bot = Instantiate(botPrefab, ground.point + Vector3.up * 1.1f, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
                bot.Init(player, transform.position, spawnRadius);

                Health botHealth = bot.GetComponent<Health>();
                botHealth.Died += OnBotDied;
                botsAlive++;
                if (safeZone != null) safeZone.Register(botHealth);
            }
        }

        private void OnBotDied(Health bot)
        {
            botsAlive = Mathf.Max(0, botsAlive - 1);
            RefreshAlive();
            Destroy(bot.gameObject, 3f);

            if (botsAlive == 0 && !matchOver && player != null && !player.IsDead)
            {
                EndMatch("YOU WIN!");
            }
        }

        private void OnPlayerDied(Health dead)
        {
            if (!matchOver) EndMatch("YOU DIED");
        }

        private void EndMatch(string message)
        {
            matchOver = true;
            if (messageText != null) messageText.text = message + "\nTap to play again";
        }

        private void OnPlayerHealthChanged(float current, float max)
        {
            if (healthText != null) healthText.text = "HP " + Mathf.CeilToInt(current) + " / " + Mathf.CeilToInt(max);
        }

        private void RefreshAmmo()
        {
            if (ammoText == null || playerWeapon == null) return;
            string status = playerWeapon.IsReloading ? "Reloading..." : playerWeapon.AmmoInMagazine + " / " + playerWeapon.ReserveAmmo;
            ammoText.text = status;
        }

        private void RefreshAlive()
        {
            if (aliveText != null) aliveText.text = "Enemies left: " + botsAlive;
        }
    }
}
