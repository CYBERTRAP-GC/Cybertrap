using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Cybertrap.Content.Saves
{
    /// <summary>
    /// camelCase names, and every field has to be there. The state types of the simulation cannot say
    /// so themselves: they know nothing of JSON.
    /// </summary>
    internal sealed class EveryFieldRequired : CamelCasePropertyNamesContractResolver
    {
        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            JsonProperty property = base.CreateProperty(member, memberSerialization);
            property.Required = Required.Always;
            return property;
        }
    }
}
