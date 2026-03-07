using ZBase.Foundation.Data;

namespace ZBase.Foundation.Data.Samples
{
    public partial class EnemyDataTableAsset : DataTableAsset<EnemyIdData, EnemyData>, IDataTableAsset
    {
        protected override EnemyIdData GetId(in EnemyData data)
            => data.Id;
    }
}