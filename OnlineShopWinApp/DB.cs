using System.Collections.Generic;

namespace PCBuilder
{
    public static class DB
    {
        public static PCBuilderEntities Context = new PCBuilderEntities();
        public static List<basepart_> SelectedParts = new List<basepart_>();
        public const int StorageTypeId = 8;
    }
}