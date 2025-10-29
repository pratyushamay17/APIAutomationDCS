using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIAutomationDCS.Models
{
    [Serializable]
    public class Author
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("bio")]
        public TextValue Bio { get; set; }

        [JsonProperty("personal_name")]
        public string PersonalName { get; set; }

        [JsonProperty("death_date")]
        public string DeathDate { get; set; }

        [JsonProperty("alternate_names")]
        public List<string> AlternateNames { get; set; } = new List<string>();

        [JsonProperty("birth_date")]
        public string BirthDate { get; set; }

        [JsonProperty("type")]
        public TypeInfo Type { get; set; }

        [JsonProperty("remote_ids")]
        public Dictionary<string, string> RemoteIds { get; set; } = new Dictionary<string, string>();

        [JsonProperty("photos")]
        public List<long> Photos { get; set; } = new List<long>();

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("latest_revision")]
        public int LatestRevision { get; set; }

        [JsonProperty("revision")]
        public int Revision { get; set; }

        [JsonProperty("created")]
        public DateTimeInfo Created { get; set; }

        [JsonProperty("last_modified")]
        public DateTimeInfo LastModified { get; set; }
    }

    /// <summary>
    /// Simple object holding a "type" and textual "value" (used for bio).
    /// </summary>
    [Serializable]
    public class TextValue
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }
    }

    /// <summary>
    /// Generic holder for objects that expose a 'key' property.
    /// </summary>
    [Serializable]
    public class TypeInfo
    {
        [JsonProperty("key")]
        public string Key { get; set; }
    }

    /// <summary>
    /// Container for datetime-like values coming as { type: "...", value: "..." }.
    /// The RawValue preserves the original string; ParsedValue attempts to parse it.
    /// </summary>
    [Serializable]
    public class DateTimeInfo
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("value")]
        public string RawValue { get; set; }

        [JsonIgnore]
        public DateTime? ParsedValue
        {
            get
            {
                if (string.IsNullOrWhiteSpace(RawValue))
                    return null;

                // Try parsing ISO-8601 first, fallback to DateTime.TryParse
                if (DateTime.TryParse(RawValue, null, System.Globalization.DateTimeStyles.RoundtripKind, out var dt))
                    return dt;

                if (DateTime.TryParse(RawValue, out dt))
                    return dt;

                return null;
            }
        }
    }

}
