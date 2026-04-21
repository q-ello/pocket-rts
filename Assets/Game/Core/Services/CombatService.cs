using Game.Core.Models;
using UnityEngine;

namespace Game.Core.Services
{
    public class CombatService
    {
        public void Attack(Unit attacker, Unit target)
        {
            if (attacker == null || target == null || attacker.Stats == null)
            {
                Debug.LogError("No attacker or target or damage on attacker");
                return;
            }
            target.TakeDamage(attacker.Stats.Damage);
        }
    }
}
