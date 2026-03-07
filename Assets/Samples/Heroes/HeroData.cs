using System;
using ZBase.Foundation.Data;

namespace ZBase.Foundation.Data.Samples
{
    public partial class HeroData : IData, IDataWithId<EntityIdData>
    {
        [DataProperty]
        public EntityIdData Id => Get_Id();

        [DataProperty]
        public string Name => Get_Name();

        [DataProperty]
        public StatData Stat => Get_Stat();

        [DataProperty]
        public ReadOnlyMemory<StatMultiplierData> Multipliers => Get_Multipliers();

        // === BACKING FIELDS ===
        private EntityIdData                    _id;
        private string                          _name;
        private StatData                        _stat;
        private ReadOnlyMemory<StatMultiplierData> _multipliers;

        // === GET_ METHODS ===
        private EntityIdData                    Get_Id()          => _id;
        private string                          Get_Name()        => _name;
        private StatData                        Get_Stat()        => _stat;
        private ReadOnlyMemory<StatMultiplierData> Get_Multipliers() => _multipliers;
    }
}