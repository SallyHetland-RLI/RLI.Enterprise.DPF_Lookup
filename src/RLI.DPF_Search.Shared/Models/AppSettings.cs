namespace RLI.Enterprise.DPF_Lookup.Shared.Models
{
    public class AppSettings
    {
        public string? Environment { get; set; }
        public string? ApplicationId { get; set; }
        public string? DpfApiBaseUrl { get; set; }
        public long? TestRequestID { get; set; }
        public string? TestPolicyNumber { get; set; }
        public long? TestApplicationId { get; set; }
        public long? TestServiceQueueID { get; set; }
        public DateTime? TestFromDate { get; set; }
        public DateTime? TestToDate { get; set; }
        public string? EnterpriseLogDBConnection { get; set; }
        public string? EnterpriseLogRuleName { get; set; }
        public string? EnterpriseLogRuleKey { get; set; }
        public string? EnterpriseLogSecretId { get; set; }
        public string? DocProdDBConnection { get; set; }
        public string? DocProdRuleName { get; set; }
        public string? DocProdRuleKey { get; set; }
        public string? DocProdSecretId { get; set; }
        public string? Ldap { get; set; }
    }
}
