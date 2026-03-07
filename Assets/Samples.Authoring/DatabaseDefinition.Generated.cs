using Microsoft.Extensions.Logging;
using ZBase.Foundation.Data.Authoring;

namespace ZBase.Foundation.Data.Samples.Authoring
{
    public partial class DatabaseDefinition
    {
        public class SheetContainer : DataSheetContainerBase
        {
            public HeroDataTableAsset HeroDataTableAsset_HeroesSheet { get; set; }

            public EnemyDataTableAsset EnemyDataTableAsset_EnemiesSheet { get; set; }

            public MapRegionDataTableAsset MapRegionDataTableAsset_MapRegionsSheet { get; set; }

            public SheetContainer(ILogger logger)
                : base(logger) { }
        }
    }
}