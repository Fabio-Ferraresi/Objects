namespace Objects
{
    public class JsonTree
    {
        public int Object { get; set; }
        public int Field { get; set; }
        public string? FieldValue { get; set; }
        public string? Value { get; set; }
        public int RFieldId { get; set; }
        public string? RFieldValue { get; set; }
        public int Idx { get; set; }
        public int Parentidx { get; set; }
        public List<JsonTree>? Children { get; set; }
    }

    public class ImportXLS
    {
        public int MainTableId { get; set; }
        public int SubTableId { get; set; }
        public int FieldId { get; set; }
        public string MainTableOldIdColumn { get; set; }
        public string? SubTableOldIdColumn { get; set; }
        public string? FieldColumn { get; set; }
        public string TypeColumn { get; set; }
        public string DocumentType { get; set; }
        public string AsOnDateColumn { get; set; }
        public string? AddrBranchColumn { get; set; }
        public string? AddrDeptColumn { get; set; }
        public string AddressSection { get; set; }
        public string AddressEmRefNameCol { get; set; }
        public string AddressKinshipCol { get; set; }
        public string AddressTitleCol { get; set; }
        public string AddressItem { get; set; }
        public int? AddrElement1Key { get; set; }
        public int? AddrElement2Key { get; set; }
        public int? AddrElement3Key { get; set; }
        public object Data { get; set; }
    }

    public class ImportResult
    {
        public bool Success { get; set; }
        public System.Text.Json.JsonDocument data { get; set; }
    }
}

  
