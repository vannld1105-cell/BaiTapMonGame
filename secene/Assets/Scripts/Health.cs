using System;
using System.Collections;
using UnityEngine;

namespace GoblinGame
{
    public enum Team { Player, Goblin }

    /// <summary>Máu của chiến binh hoặc goblin. Nháy trắng khi trúng đòn.</summary>
    public class Health : MonoBehaviour
    {
        public Team team = Team.Goblin;
        public float maxHealth = 100f;

        public float Current { get; private set; }
        public bool IsDead => Current <= 0f;

        /// <summary>(máu hiện tại, máu tối đa)</summary>
        public event Action<float, float> Changed;
        public event Action<Health> Damaged;
        public event Action<Health> Died;

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");

        Renderer[] renderers;
        MaterialPropertyBlock block;
        Coroutine flashRoutine;

        void Awake()
        {
            Current = maxHealth;
            renderers = GetComponentsInChildren<Renderer>();
            block = new MaterialPropertyBlock();
        }

        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f) return;
            Current = Mathf.Max(0f, Current - amount);
            Changed?.Invoke(Current, maxHealth);
            Damaged?.Invoke(this);

            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(Flash());

            if (IsDead) Died?.Invoke(this);
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f) return;
            Current = Mathf.Min(maxHealth, Current + amount);
            Changed?.Invoke(Current, maxHealth);
        }

        IEnumerator Flash()
        {
            SetTint(true);
            yield return new WaitForSeconds(0.1f);
            SetTint(false);
            flashRoutine = null;
        }

        void SetTint(bool on)
        {
            foreach (var r in renderers)
            {
                if (r == null) continue;
                if (on)
                {
                    block.Clear();
                    block.SetColor(BaseColorId, Color.white);
                    block.SetColor(ColorId, Color.white);
                    r.SetPropertyBlock(block);
                }
                else
                {
                    r.SetPropertyBlock(null);
                }
            }
        }
    }
}
