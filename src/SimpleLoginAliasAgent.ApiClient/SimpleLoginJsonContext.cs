using System.Text.Json.Serialization;
using SimpleLoginAliasAgent.ApiClient.Models;

namespace SimpleLoginAliasAgent.ApiClient;

[JsonSerializable(typeof(GetAliasesResponse))]
public partial class SimpleLoginJsonContext : JsonSerializerContext
{
}
