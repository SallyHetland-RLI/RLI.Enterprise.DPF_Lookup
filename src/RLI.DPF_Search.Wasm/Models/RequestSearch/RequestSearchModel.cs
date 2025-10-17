namespace RLI.Enterprise.DPF_Lookup.Wasm.Models.RequestSearch
{
    public class RequestSearchModel
    {
        public string? RequestId { get; set; }

        public string? PolicyNumber { get; set; }

        public long? ApplicationId { get; set; }

        public string? ServiceQueueId { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }
    }
}
