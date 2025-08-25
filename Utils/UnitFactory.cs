using GamePrototype.Game;
using GamePrototype.Units;

namespace GamePrototype.Utils
{
    public abstract class UnitFactory
    {
        public abstract Unit CreateUnit(string name, Difficulty difficulty);
    }
}
