using GamePrototype.Dungeon;
using GamePrototype.Game;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;

namespace GamePrototype.Utils
{
    class EasyDungeonBuilder : DungeonBuilder
    {
        public override DungeonRoom BuildDungeon()
        {
            GoblinFactory goblinFactory = new GoblinFactory();

            var enter = new DungeonRoom("Enter");
            var monsterRoom = new DungeonRoom("Monster", goblinFactory.CreateUnit(GameConstants.Goblin, Difficulty.Easy));
            var emptyRoom = new DungeonRoom("Empty");
            var lootRoom = new DungeonRoom("Loot1", new Gold());
            var lootStoneRoom = new DungeonRoom("Loot1", new RangeWeapon(7, 10, "Bow"));
            var finalRoom = new DungeonRoom("Final", new Grindstone("Stone1"));

            enter.TrySetDirection(Direction.Right, monsterRoom);
            enter.TrySetDirection(Direction.Left, emptyRoom);

            monsterRoom.TrySetDirection(Direction.Forward, lootRoom);
            monsterRoom.TrySetDirection(Direction.Left, emptyRoom);

            emptyRoom.TrySetDirection(Direction.Forward, lootStoneRoom);

            lootRoom.TrySetDirection(Direction.Forward, finalRoom);
            lootStoneRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}
