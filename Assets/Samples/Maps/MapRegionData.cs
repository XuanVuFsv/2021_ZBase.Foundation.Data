#pragma warning disable CA2225

using System.Runtime.CompilerServices;
using ZBase.Foundation.Data;

namespace ZBase.Foundation.Data.Samples
{
    public partial struct MapRegionIdData : IData
    {
        [DataProperty]
        public readonly int MapId => Get_MapId();

        [DataProperty]
        public readonly int Region => Get_Region();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator MapRegionId(MapRegionIdData data)
            => new((ushort)data.MapId, (byte)data.Region);

        // === BACKING FIELDS ===
        private int _mapId;
        private int _region;

        // === GET_ METHODS ===
        private int Get_MapId()  => _mapId;
        private int Get_Region() => _region;
    }

    // Thêm IDataWithId<MapRegionIdData>
    public partial struct MapRegionData : IData, IDataWithId<MapRegionIdData>
    {
        [DataProperty]
        public readonly MapRegionIdData Id => Get_Id();

        [DataProperty]
        public readonly int UnlockCost => Get_UnlockCost();

        // === BACKING FIELDS ===
        private MapRegionIdData _id;
        private int             _unlockCost;

        // === GET_ METHODS ===
        private MapRegionIdData Get_Id()         => _id;
        private int             Get_UnlockCost() => _unlockCost;
    }
}