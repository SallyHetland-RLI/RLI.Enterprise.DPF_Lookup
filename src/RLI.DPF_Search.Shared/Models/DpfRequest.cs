using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    [Serializable]
    public class DpfRequest
    {
        public DpfRequest() { }

        public long? RequestId { get; set; }

        public long? ServiceQueueId { get; set; }

        public string? PolicyNumber { get; set; }

        public long? Status { get; set; }

        public DateTime SubmittedDate { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string? ProcessingLogic { get; set; }

        public string? BusinessLogic { get; set; }

        public DpfDocumentArchive? DocumentArchiveInfo { get; set; }

        public List<DpfRequestStage>? RequestStages { get; set; }

        public List<DpfDatCache>? DatCache { get; set; }

        public DpfServiceQueue? ServiceQueue { get; set; }
    }
}
