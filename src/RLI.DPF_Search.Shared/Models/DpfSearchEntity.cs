namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    [Serializable]
    public class DpfSearchEntity
    {
        public DpfSearchEntity() { }
        public long? RequestId { get; set; }
        public long? ServiceQueueId { get; set; }
        public long? ApplicationId { get; set; }
        public string? PolicyNumber { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

    }
}
