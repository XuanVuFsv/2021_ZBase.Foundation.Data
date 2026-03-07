using ZBase.Foundation.Data;

namespace ZBase.Foundation.Data.Samples
{
    // Thêm IDataWithId vào partial class
    public partial class EnemyData : IDataWithId<EnemyIdData>
    {
        public EnemyIdData Id => _id;
    }
}