
using GamePrototype.Game;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Units;

namespace GamePrototype.Utils
{
    class PlayerFactory : UnitFactory
    {
        public override Unit CreateUnit(string name, Difficulty difficulty)
        {
            var player = new Player(name, 30, 30, 6);

            switch (difficulty)
            {
                case Difficulty.Easy:
                    player.AddItemToInventory(new MeleeWeapon(10, 15, "Sword"));
                    player.AddItemToInventory(new Armour(EquipSlot.Helmet, 5, 5, "Helmet"));
                    player.AddItemToInventory(new Armour(10, 15, "Armour"));
                    player.AddItemToInventory(new HealthPotion("Potion"));
                    break;

                case Difficulty.Hard:
                    player.AddItemToInventory(new MeleeWeapon(10, 15, "Sword"));
                    player.AddItemToInventory(new Armour(10, 15, "Armour"));
                    player.AddItemToInventory(new HealthPotion("Potion"));
                    break;

                default:
                    break;
            }

            return player;
        }
    }
}
