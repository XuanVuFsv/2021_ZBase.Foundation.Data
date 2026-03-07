using ZBase.Foundation.Data;

namespace ZBase.Foundation.Data.Samples
{
    public partial class HeroDataTableAsset : DataTableAsset<EntityIdData, HeroData>, IDataTableAsset
    {
        protected override EntityIdData GetId(in HeroData data)
            => data.Id;
    }
}