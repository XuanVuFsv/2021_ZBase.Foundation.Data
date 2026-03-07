using ZBase.Foundation.Data;

namespace ZBase.Foundation.Data.Samples
{
    public partial struct EntityIdData : IData
    {
        [DataProperty]
        public EntityKind Kind { readonly get => Get_Kind(); init => Set_Kind(value); }

        [DataProperty]
        public int SubId { readonly get => Get_SubId(); init => Set_SubId(value); }

        // === BACKING FIELDS ===
        private EntityKind _kind;
        private int        _subId;

        // === GET_ METHODS ===
        private readonly EntityKind Get_Kind()  => _kind;
        private readonly int        Get_SubId() => _subId;

        // === SET_ METHODS (init) ===
        private void Set_Kind(EntityKind value)  => _kind  = value;
        private void Set_SubId(int value)        => _subId = value;
    }
}