using System.Text.Json.Serialization;

namespace ClinicManagement.Entities.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DoctorTitle
    {
        Consultant,
        Specialist,
        Resident
    }
}
