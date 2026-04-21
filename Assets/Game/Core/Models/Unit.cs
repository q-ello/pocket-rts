using System;
using UnityEngine;

namespace Game.Core.Models
{
    public class Unit
    {
        public int Id {get;}
        public Stats Stats {get;}
        public int CurrentHp {get; private set;}
        public bool IsDead {get; private set;}
        
        public bool IsFriendly {get; private set;}

        public Unit(int id, Stats stats, bool isFriendly = true)
        {
            Id = id;
            IsFriendly = isFriendly;
            if (stats != null)
            {
                CurrentHp = stats.MaxHp;
            }
            else
            {
                Debug.LogError("Unit has no stats");
                CurrentHp = 0;
            }
            Stats = stats;
        }
    
        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Damage cannot be negative");
            }
            
            if (IsDead)
            {
                return;
            }
            
            CurrentHp = Math.Max(0, CurrentHp - damage);
            if (CurrentHp <= 0)
            {
                IsDead = true;
            }
            
            Debug.Log("The unit was damaged. Id: " + Id + ". CurrentHP: " + CurrentHp);
        }
    }
}
