using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace GoblinGame
{
    /// <summary>Giao diện trong trận: thanh máu, đợt, số goblin hạ gục và dòng chữ thông báo.</summary>
    public class BattleHUD : MonoBehaviour
    {
        public RectTransform healthFill;
        public Text healthText;
        public Text waveText;
        public Text killsText;
        public Text bannerText;

        Coroutine bannerRoutine;

        public void SetHealth(float current, float max)
        {
            float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;
            if (healthFill)
            {
                var a = healthFill.anchorMax;
                a.x = ratio;
                healthFill.anchorMax = a;
            }
            if (healthText) healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
        }

        public void SetWave(int wave, int total)
        {
            if (waveText) waveText.text = $"Đợt {wave}/{total}";
        }

        public void SetKills(int kills)
        {
            if (killsText) killsText.text = $"Goblin hạ gục: {kills}";
        }

        public void ShowBanner(string message, float duration = 1.5f)
        {
            if (!bannerText) return;
            if (bannerRoutine != null) StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(Banner(message, duration));
        }

        IEnumerator Banner(string message, float duration)
        {
            bannerText.text = message;
            Color c = bannerText.color;
            c.a = 1f;
            bannerText.color = c;
            yield return new WaitForSeconds(duration);

            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                c.a = 1f - t / 0.5f;
                bannerText.color = c;
                yield return null;
            }
            bannerText.text = "";
            bannerRoutine = null;
        }
    }
}
