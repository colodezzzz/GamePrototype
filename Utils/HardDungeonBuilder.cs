using GamePrototype.Dungeon;
using GamePrototype.Game;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;

namespace GamePrototype.Utils
{
    class HardDungeonBuilder : DungeonBuilder
    {
        public override DungeonRoom BuildDungeon()
        {
            GoblinFactory goblinFactory = new GoblinFactory();

            var enter = new DungeonRoom("Enter");
            var monster1Room = new DungeonRoom("Monster1", goblinFactory.CreateUnit(GameConstants.Goblin, Difficulty.Hard));
            var monster2Room = new DungeonRoom("Monster2", goblinFactory.CreateUnit(GameConstants.Goblin, Difficulty.Hard));
            var lootRoom = new DungeonRoom("Loot1", new Gold());
            var lootStoneRoom = new DungeonRoom("Loot1", new RangeWeapon(7, 10, "Bow"));
            var finalRoom = new DungeonRoom("Final", new Grindstone("Stone1"));

            enter.TrySetDirection(Direction.Right, monster1Room);
            enter.TrySetDirection(Direction.Left, monster2Room);

            monster1Room.TrySetDirection(Direction.Forward, lootRoom);
            monster1Room.TrySetDirection(Direction.Left, monster2Room);

            monster2Room.TrySetDirection(Direction.Forward, lootStoneRoom);

            lootRoom.TrySetDirection(Direction.Forward, finalRoom);
            lootStoneRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}
