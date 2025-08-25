using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    public sealed class Armour : EquipItem
    {
        public Armour(uint defence, uint durability, string name) : base(durability, name)
        {
            Defence = defence;
            Slot = EquipSlot.Armour;
        }
        public Armour(EquipSlot slot, uint defence, uint durability, string name) : base(durability, name)
        {
            Defence = defence;
            Slot = slot;
        }

        public uint Defence { get; }

        public override EquipSlot Slot { get; }
    }
}
