using RLI.Enterprise.DPF_Lookup.Shared.Models;

namespace RLI.Enterprise.DPF_Lookup.Interfaces
{
    public interface IDpfDataAccess
    {
        public Task<List<DpfApplication>> GetDpfApplicationsAsync();
        public Task<List<DpfRequestListItem>> GetDpfRequests(DpfSearchEntity dpfSearchEntity);
        public Task<DpfRequest> GetDpfRequest(long? requestId);
        // byte[]? GetFileStoreBytes(long docArchiveId);
        // DpfDocumentArchive GetDocumentArchiveItem(long requestId);
    }
}
