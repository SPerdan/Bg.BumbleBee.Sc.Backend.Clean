using System;
using System.Diagnostics.CodeAnalysis;
namespace BG.Foundation.SessionManager.Models
{
    [Serializable]
    [ExcludeFromCodeCoverage]
    public class OperationStatus
    {
        public string Status { get; set; }
        public string Message { get; set; }
    }
}