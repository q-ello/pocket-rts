namespace Game.Core.Models
{
    public class Stats
    {
        public int MaxHp {get;}
        public int Damage { get; }

        public Stats(int maxHp, int damage)
        {
            MaxHp = maxHp;
            Damage = damage;
        }
    }
}
