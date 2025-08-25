namespace GamePrototype.Items.EquipItems
{
    // Задание 2. Новый вид оружия
    public sealed class RangeWeapon : Weapon
    {
        private Random _random = new();

        public RangeWeapon(uint damage, uint durability, string name) : base(damage, durability, name)
        {
        }

        public override uint Damage 
        {
            get
            {
                if (_random.Next(1, 101) > 80)
                {
                    return Damage * 2;
                }

                return Damage;
            }
        }
    }
}
