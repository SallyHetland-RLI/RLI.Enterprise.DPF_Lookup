using RLI.Enterprise.DPF_Lookup.Shared.Models;
using RLI.Thycotic.Common;

namespace RLI.Enterprise.DPF_Lookup.Data
{
    public class ConnectionUtil
    {
        public static string? GetConnectionString(string databaseName, IConfiguration configuration)
        {

            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration), "Configuration must not be null");
            }

            var appSettings = configuration.GetSection("AppSettings").Get<AppSettings>();

            // DocProdRuleName and DocProdRuleKey are used for both DocProd and EnterpriseLog
            var ss = new SecretServer_EndPoint("https://rlicorp.secretservercloud.com", appSettings?.DocProdRuleName,
                appSettings?.DocProdRuleKey);

            string username;
            string password;
            var connString = "";

            switch (databaseName)
            {
                case "EnterpriseLog":

                    if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "LOCAL")
                    {
                        connString = appSettings?.EnterpriseLogDBConnection;
                        break;
                    }

                    ss.GetCredentials_UserPassword(Convert.ToInt32(appSettings?.EnterpriseLogSecretId), out username,
                        out password);
                    connString = connString.Replace("{{EntLogUsername}}", username);
                    connString = connString.Replace("{{EntLogPassword}}", password);
                    break;
                case "DocProd":
                    connString = appSettings?.DocProdDBConnection;
                    ss.GetCredentials_UserPassword(Convert.ToInt32(appSettings?.DocProdSecretId), out username,
                        out password);
                    connString = connString?.Replace("{{DocProdUsername}}", username);
                    connString = connString?.Replace("{{DocProdPassword}}", password);
                    break;
                default:
                    break;
            }

            return connString;
        }
    }
}
