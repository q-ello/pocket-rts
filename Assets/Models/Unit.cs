using System;

namespace Models
{
    public class Unit
    {
        public int Id {get;}
        public Stats Stats {get;}
        public int CurrentHp {get; private set;}
        public bool IsDead {get; private set;} = false;
    
        public Unit(int id, Stats stats)
        {
            Id = id;
            Stats = stats;
            CurrentHp = stats.MaxHp;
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
        }
    }
}
