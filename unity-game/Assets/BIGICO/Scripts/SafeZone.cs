using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bigico.Game
{
    /// <summary>
    /// The shrinking safe circle. Anyone registered who stands outside it takes damage every second.
    /// Draws the circle with a LineRenderer (add one to the same object).
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class SafeZone : MonoBehaviour
    {
        [Serializable]
        public struct Phase
        {
            public float holdSeconds;
            public float shrinkSeconds;
            public float endRadius;
            public float damagePerSecond;
        }

        [SerializeField] private float startRadius = 120f;
        [SerializeField]
        private Phase[] phases =
        {
            new Phase { holdSeconds = 45f, shrinkSeconds = 30f, endRadius = 70f, damagePerSecond = 2f },
            new Phase { holdSeconds = 30f, shrinkSeconds = 25f, endRadius = 35f, damagePerSecond = 5f },
            new Phase { holdSeconds = 20f, shrinkSeconds = 20f, endRadius = 12f, damagePerSecond = 10f },
        };
        [SerializeField] private int ringPoints = 96;

        private readonly List<Health> members = new List<Health>();
        private LineRenderer ring;
        private int phaseIndex;
        private float phaseTimer;
        private float radiusFrom;
        private float currentDps;

        public float CurrentRadius { get; private set; }
        public int PhaseNumber => Mathf.Min(phaseIndex + 1, phases.Length);

        private void Awake()
        {
            ring = GetComponent<LineRenderer>();
            ring.loop = true;
            ring.useWorldSpace = false;
            ring.positionCount = ringPoints;
            CurrentRadius = startRadius;
            radiusFrom = startRadius;
            currentDps = phases.Length > 0 ? phases[0].damagePerSecond : 0f;
            DrawRing();
        }

        public void Register(Health health)
        {
            if (health != null && !members.Contains(health)) members.Add(health);
        }

        public bool IsInside(Vector3 worldPosition)
        {
            Vector3 flat = worldPosition - transform.position;
            flat.y = 0f;
            return flat.magnitude <= CurrentRadius;
        }

        private void Update()
        {
            AdvancePhase();
            DrawRing();
            DamageOutsiders();
        }

        private void AdvancePhase()
        {
            if (phaseIndex >= phases.Length) return;

            Phase phase = phases[phaseIndex];
            currentDps = phase.damagePerSecond;
            phaseTimer += Time.deltaTime;
            if (phaseTimer < phase.holdSeconds) return;

            float t = Mathf.Clamp01((phaseTimer - phase.holdSeconds) / Mathf.Max(0.01f, phase.shrinkSeconds));
            CurrentRadius = Mathf.Lerp(radiusFrom, phase.endRadius, t);
            if (t >= 1f)
            {
                phaseIndex++;
                phaseTimer = 0f;
                radiusFrom = CurrentRadius;
            }
        }

        private void DamageOutsiders()
        {
            for (int i = members.Count - 1; i >= 0; i--)
            {
                Health member = members[i];
                if (member == null || member.IsDead)
                {
                    members.RemoveAt(i);
                    continue;
                }
                if (!IsInside(member.transform.position))
                {
                    member.TakeDamage(currentDps * Time.deltaTime);
                }
            }
        }

        private void DrawRing()
        {
            for (int i = 0; i < ringPoints; i++)
            {
                float angle = (float)i / ringPoints * Mathf.PI * 2f;
                ring.SetPosition(i, new Vector3(Mathf.Cos(angle) * CurrentRadius, 1f, Mathf.Sin(angle) * CurrentRadius));
            }
        }
    }
}
