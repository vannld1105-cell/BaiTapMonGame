using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GoblinGame
{
    /// <summary>Chiến binh: WASD để chạy, Space / J / chuột trái để chém.</summary>
    [RequireComponent(typeof(CharacterController), typeof(Health))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Di chuyển")]
        public float moveSpeed = 6f;
        public float turnSpeed = 900f;
        public float gravity = -20f;

        [Header("Tấn công")]
        public float attackDamage = 35f;
        public float attackReach = 1.1f;
        public float attackRadius = 1.2f;
        public float attackCooldown = 0.45f;
        public Transform swordPivot;

        CharacterController controller;
        Health health;
        float verticalVelocity;
        float nextAttackTime;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            health = GetComponent<Health>();
            health.Died += _ => StartCoroutine(FallOver());
        }

        void Update()
        {
            if (health.IsDead) return;

            Vector2 input = GameInput.Move();
            Vector3 move = new Vector3(input.x, 0f, input.y);
            if (move.sqrMagnitude > 1f) move.Normalize();

            if (move.sqrMagnitude > 0.001f)
            {
                var target = Quaternion.LookRotation(move);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((move * moveSpeed + Vector3.up * verticalVelocity) * Time.deltaTime);

            if (GameInput.AttackPressed() && Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                StartCoroutine(Attack());
            }
        }

        IEnumerator Attack()
        {
            const float duration = 0.18f;
            float t = 0f;
            bool hit = false;
            while (t < duration)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / duration);
                if (swordPivot) swordPivot.localRotation = Quaternion.Euler(0f, Mathf.Lerp(-70f, 80f, k), 0f);
                if (!hit && k >= 0.5f)
                {
                    hit = true;
                    DealDamage();
                }
                yield return null;
            }
            if (swordPivot) swordPivot.localRotation = Quaternion.identity;
        }

        void DealDamage()
        {
            Vector3 center = transform.position + transform.forward * attackReach;
            var alreadyHit = new HashSet<Health>();
            foreach (var col in Physics.OverlapSphere(center, attackRadius, ~0, QueryTriggerInteraction.Ignore))
            {
                var target = col.GetComponentInParent<Health>();
                if (target == null || target == health || target.team == health.team || target.IsDead) continue;
                if (!alreadyHit.Add(target)) continue;
                target.TakeDamage(attackDamage);
            }
        }

        IEnumerator FallOver()
        {
            Quaternion from = transform.rotation;
            Quaternion to = from * Quaternion.Euler(-90f, 0f, 0f);
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                transform.rotation = Quaternion.Slerp(from, to, t / 0.5f);
                yield return null;
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position + transform.forward * attackReach, attackRadius);
        }
    }
}
