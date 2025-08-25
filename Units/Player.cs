using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;
using System.Text;

namespace GamePrototype.Units
{
    public sealed class Player : Unit
    {
        private readonly Dictionary<EquipSlot, EquipItem> _equipment = new();

        public Player(string name, uint health, uint maxHealth, uint baseDamage) : base(name, health, maxHealth, baseDamage)
        {            
        }

        public override uint GetUnitDamage()
        {
            if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon) 
            {
                return BaseDamage + weapon.Damage;
            }
            return BaseDamage;
        }

        public override void HandleCombatComplete()
        {
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++) 
            {
                if (items[i] is EconomicItem economicItem) 
                {
                    UseEconomicItem(economicItem);

                    // Задание 1. При использовании, предметы пропадают
                    Inventory.TryRemove(items[i]);
                }
                else if (items[i] is EquipItem equipItem)
                {
                    AddItemToInventory(equipItem);
                }
            }
        }

        public override void AddItemToInventory(Item item)
        {
            if (item is EquipItem equipItem) 
            {
                // Задание 2. Замена экипировки
                if (!_equipment.TryAdd(equipItem.Slot, equipItem))
                {
                    Console.WriteLine($"Equip item has changed! {_equipment[equipItem.Slot].Name} changed on {equipItem.Name}!");
                    _equipment[equipItem.Slot] = equipItem;
                }

                return;
            }
            base.AddItemToInventory(item);
        }

        private void UseEconomicItem(EconomicItem economicItem)
        {
            if (economicItem is HealthPotion healthPotion) 
            {
                Health += healthPotion.HealthRestore;
            }
            // Задание 1. Использование точильного камня
            else if (economicItem is Grindstone grindstone)
            {
                if (_equipment.TryGetValue(EquipSlot.Weapon, out var item) && item is Weapon weapon)
                {
                    weapon.Repair(grindstone.RepairDurabilityAmout);
                }
            }
        }

        protected override uint CalculateAppliedDamage(uint damage)
        {
            EquipItem item;

            if (_equipment.TryGetValue(EquipSlot.Armour, out item) && item is Armour armour) 
            {
                damage -= (uint)(damage * (armour.Defence / 100f));

                // Задание 1. Потеря 1 пункта прочности брони
                armour.ReduceDurability(1);
            }

            if (_equipment.TryGetValue(EquipSlot.Helmet, out item) && item is Armour helmet)
            {
                damage -= (uint)(damage * (helmet.Defence / 100f));

                // Задание 1. Потеря 1 пункта прочности брони
                helmet.ReduceDurability(1);
            }

            return damage;
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            builder.AppendLine(Name);
            builder.AppendLine($"Health {Health}/{MaxHealth}");
            builder.AppendLine("Loot:");
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++) 
            {
                builder.AppendLine($"[{items[i].Name}] : {items[i].Amount}");
            }
            return builder.ToString();
        }
    }
}
