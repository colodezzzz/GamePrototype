using GamePrototype.Game;
using GamePrototype.Units;

namespace GamePrototype.Utils
{
    class GoblinFactory : UnitFactory
    {
        public override Unit CreateUnit(string name, Difficulty difficulty)
        {
            switch (difficulty)
            {
                default:
                case Difficulty.Easy:
                    return new Goblin(name, 18, 18, 2);

                case Difficulty.Hard:
                    return new Goblin(name, 25, 25, 5);
            }
        }
    }
}
