using RLI.DPF_Search.Shared.Models;

namespace RLI.DPF_Search.Wasm.Store.DpfApplications.Actions
{
    public class LoadDropdownAction { }

    public class LoadDropdownSuccessAction
    {
        public List<DpfApplication> DpfApplications { get; }

        public LoadDropdownSuccessAction(List<DpfApplication> items)
        {
            Items = items;
        }
    }

    public class LoadDropdownFailureAction
    {
        public string ErrorMessage { get; }

        public LoadDropdownFailureAction(string errorMessage)
        {
            ErrorMessage = errorMessage;
        }
    }
    //public class SetDpfApplicationsAction
    //{
    //    public List<DpfApplication>? DpfApplications { get; }

    //    public SetDpfApplicationsAction(GetDpfApplications_Response? dpfApplications)
    //    {
    //        DpfApplications = dpfApplications;
    //    }
    //}
}
