
namespace RLI.Enterprise.DPF_Lookup.Data
{
    [Serializable]
    internal class DpfDataAccessException : Exception
    {
        public DpfDataAccessException()
        {
        }

        public DpfDataAccessException(string? message) : base(message)
        {
        }

        public DpfDataAccessException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
