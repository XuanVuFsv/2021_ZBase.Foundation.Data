using System.Collections;
using System.Collections.Generic;

namespace ZBase.Foundation.Data.Authoring.Configs.GoogleSheets
{
    public sealed partial class FileDataTableAsset : DataTableAsset<int, FileData>, IDataTableAsset
        , IEnumerable<FileData>
    {
        protected override int GetId(in FileData data)
            => data.Id;

        public int Count => Entries.Length;

        public IEnumerator<FileData> GetEnumerator()
        {
            var array = Entries.ToArray();
            for (int i = 0; i < array.Length; i++)
                yield return array[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public sealed partial class FileData : IData, IDataWithId<int>
    {
        [DataProperty] public int Id => Get_Id();
        [DataProperty] public string FileName => Get_FileName();
        [DataProperty] public string FileId => Get_FileId();
        [DataProperty] public string Type => Get_Type();

        // === BACKING FIELDS ===
        private int _id;
        private string _fileName;
        private string _fileId;
        private string _type;

        // === GET_ METHODS ===
        private int Get_Id() => _id;
        private string Get_FileName() => _fileName;
        private string Get_FileId() => _fileId;
        private string Get_Type() => _type;
    }
}