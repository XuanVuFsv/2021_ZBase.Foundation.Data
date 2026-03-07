namespace ZBase.Foundation.Data.Authoring.Configs.GoogleSheets
{
    public partial class FileDatabaseDefinition
    {
        public class SheetContainer : DataSheetContainerBase
        {
            public FileDataTableAsset FileDataTableAsset_FileDataSheet { get; set; }

            public SheetContainer(Microsoft.Extensions.Logging.ILogger logger)
                : base(logger) { }
        }
    }
}