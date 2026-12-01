using System;
using System.Collections;
using UnityEngine;

namespace GoblinGame
{
    /// <summary>
    /// Goblin: đuổi theo chiến binh, giơ gậy lên rồi đập.
    /// Chém trúng goblin lúc nó đang giơ gậy sẽ làm nó bị đẩy lùi và hụt đòn.
    /// </summary>
    [RequireComponent(typeof(CharacterController), typeof(Health))]
    public class GoblinAI : MonoBehaviour
    {
        public float moveSpeed = 3f;
        public float attackRange = 1.5f;
        public float attackDamage = 10f;
        public float attackCooldown = 1.2f;
        public float windUpTime = 0.4f;
        public float knockbackSpeed = 5f;
        public float staggerTime = 0.25f;
        public float gravity = -20f;
        public Transform clubPivot;

        public event Action<GoblinAI> Killed;

        Transform target;
        Health targetHealth;
        CharacterController controller;
        Health health;
        float verticalVelocity;
        float nextAttackTime;
        float staggerUntil;
        bool attacking;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            health = GetComponent<Health>();
            health.Damaged += _ => staggerUntil = Time.time + staggerTime;
            health.Died += _ => StartCoroutine(Die());
        }

        void Start()
        {
            if (target == null)
            {
                var player = GameObject.FindWithTag("Player");
                if (player) SetTarget(player.GetComponent<Health>());
            }
            nextAttackTime = Time.time + 0.6f;
        }

        public void SetTarget(Health newTarget)
        {
            targetHealth = newTarget;
            target = newTarget ? newTarget.transform : null;
        }

        void Update()
        {
            if (health.IsDead) return;

            Vector3 move = Vector3.zero;
            if (target && targetHealth && !targetHealth.IsDead)
            {
                Vector3 toTarget = target.position - transform.position;
                toTarget.y = 0f;
                float dist = toTarget.magnitude;
                Vector3 dir = dist > 0.01f ? toTarget / dist : transform.forward;

                if (Time.time < staggerUntil)
                {
                    move = -dir * knockbackSpeed;
                }
                else
                {
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), 540f * Time.deltaTime);
                    if (!attacking)
                    {
                        if (dist > attackRange * 0.9f) move = dir * moveSpeed;
                        else if (Time.time >= nextAttackTime) StartCoroutine(Attack());
                    }
                }
            }

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((move + Vector3.up * verticalVelocity) * Time.deltaTime);
        }

        IEnumerator Attack()
        {
            attacking = true;
            nextAttackTime = Time.time + attackCooldown;

            // Giơ gậy lên (báo hiệu cho người chơi)
            yield return SwingClub(0f, -80f, windUpTime);
            // Đập xuống
            yield return SwingClub(-80f, 60f, 0.1f);

            bool interrupted = Time.time < staggerUntil;
            if (!interrupted && !health.IsDead && target && targetHealth && !targetHealth.IsDead)
            {
                Vector3 toTarget = target.position - transform.position;
                toTarget.y = 0f;
                if (toTarget.magnitude <= attackRange + 0.3f) targetHealth.TakeDamage(attackDamage);
            }

            yield return SwingClub(60f, 0f, 0.2f);
            attacking = false;
        }

        IEnumerator SwingClub(float fromAngle, float toAngle, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                if (health.IsDead) yield break;
                t += Time.deltaTime;
                if (clubPivot) clubPivot.localRotation = Quaternion.Euler(Mathf.Lerp(fromAngle, toAngle, t / duration), 0f, 0f);
                yield return null;
            }
        }

        IEnumerator Die()
        {
            controller.enabled = false;
            Killed?.Invoke(this);
            Vector3 startScale = transform.localScale;
            float t = 0f;
            while (t < 0.4f)
            {
                t += Time.deltaTime;
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t / 0.4f);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
