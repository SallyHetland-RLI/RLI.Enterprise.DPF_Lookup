using Fluxor;
using RLI.Enterprise.DPF_Lookup.Wasm.Store.RequestSearch.Actions;

namespace RLI.Enterprise.DPF_Lookup.Wasm.Store.RequestSearch
{
    public class RequestSearchReducer
    {
        [ReducerMethod]
        public static RequestSearchState OnSetDpfRequests(RequestSearchState state, SetRequestSearchAction action) => state with
        {
            Initialized = true,
            RequestId = state.RequestId,
            PolicyNumber = state.PolicyNumber,
            ApplicationId = state.ApplicationId,
            ServiceQueueId = state.ServiceQueueId,
            FromDate = state.FromDate,
            ToDate = state.ToDate,
            DpfRequests = action.DpfRequests
        };

        [ReducerMethod]
        public static RequestSearchState OnSearchSubmit(RequestSearchState state, RequestSearchSubmitAction action)
        {
            return state with { 
                Initialized = true,
                RequestId = action.SearchModel.RequestId,
                PolicyNumber = action.SearchModel.PolicyNumber,
                ApplicationId = action.SearchModel.ApplicationId,
                ServiceQueueId = action.SearchModel.ServiceQueueId,
                FromDate = action.SearchModel.FromDate,
                ToDate = action.SearchModel.ToDate,
                ErrorMessage = null 
            };
        }

        [ReducerMethod]
        public static RequestSearchState OnSearchSubmitSuccess(RequestSearchState state, SetRequestSearchAction action)
        {
            return state with { 
                Initialized = false,
                DpfRequests = action.DpfRequests,
                RequestId = state.RequestId,
                PolicyNumber = state.PolicyNumber,
                ApplicationId = state.ApplicationId,
                ServiceQueueId = state.ServiceQueueId,
                FromDate = state.FromDate,
                ToDate = state.ToDate
            };
        }

        [ReducerMethod]
        public static RequestSearchState OnSearchSubmitFailure(RequestSearchState state, RequestSearchSubmitFailureAction action)
        {
            return state with { 
                Initialized = false,
                ErrorMessage = action.ErrorMessage,
                RequestId = state.RequestId,
                PolicyNumber = state.PolicyNumber,
                ApplicationId = state.ApplicationId,
                ServiceQueueId = state.ServiceQueueId,
                FromDate = state.FromDate,
                ToDate = state.ToDate
            };
        }
    }
}
