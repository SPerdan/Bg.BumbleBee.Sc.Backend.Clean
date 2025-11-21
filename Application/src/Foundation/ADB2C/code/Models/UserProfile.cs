using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.ADB2C.Models
{
    [Serializable]
    [ExcludeFromCodeCoverage]
    public class UserProfile
    {
        public string Email { get; set; }
        public string ContactId { get; set; }
        public string ObjectId { get; set; }
        public bool? IsNewUser { get; set; }
    }
}