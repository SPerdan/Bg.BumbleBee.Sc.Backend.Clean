using BG.Foundation.ExternalWebAPI.Attributes;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace BG.Foundation.ExternalWebAPI.Resolvers
{
    public class JsonPropertiesResolver : DefaultContractResolver
    {
        protected override List<MemberInfo> GetSerializableMembers(Type objectType)
        {
            //Return properties that do NOT have the JsonIgnoreSerializationAttribute
            return objectType.GetProperties()
                .Where(pi => Attribute.IsDefined(pi, typeof(EntityEditableMemberAttribute)))
                .ToList<MemberInfo>();
        }
    }
}