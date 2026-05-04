using System.Text.Json;
using TechTestDataCleaner.Models;

namespace TechTestDataCleaner.Services
{
    public class CleaningService
    {
        public (List<CleanLearner> valid, List<InvalidLearner> invalid) Clean(List<RawLearner> rawData)
        {
            // Intialising lists to be returned both cleaned and invalid
            List<CleanLearner> cleaned = new();
            List<InvalidLearner> invalid = new();

            // Data cleaning loop
            foreach (var raw in rawData) 
            {
                // Considering ID returns string/integers it converts integers to strings and leaves strings as is and rejects anything else
                string? idString = raw.id.ValueKind switch
                {
                    JsonValueKind.String => raw.id.GetString(),
                    JsonValueKind.Number => raw.id.GetInt32().ToString(),
                    _ => null
                };

                // Trim id and if trim doesn't work add into invalid list with reason
                if (!int.TryParse(idString?.Trim(), out int id))
                {
                    invalid.Add(new InvalidLearner
                    {
                        RawData = raw,
                        Reason = "Invalid ID"
                    });
                    continue;
                }


                // Trim start date and if trim doesn't work add into invalid list with reason
                if (!DateTime.TryParse(raw.startDate, out DateTime startDate))
                {
                    invalid.Add(new InvalidLearner
                    {
                        RawData = raw,
                        Reason = "Invalid Start Date"
                    });
                    continue;
                }

                // Trim email, ensure it contains "@" and if trim doesn't work add into invalid list with reason
                if (string.IsNullOrWhiteSpace(raw.email) || !raw.email.Contains("@"))
                {
                    invalid.Add(new InvalidLearner
                    {
                        RawData = raw,
                        Reason = "Invalid Email"
                    });
                    continue;
                }

                // Active returns boolean/string this converts them into bool if possible
                bool isActive =
                    raw.active.ValueKind == JsonValueKind.True ||
                    raw.active.ValueKind == JsonValueKind.String &&
                    raw.active.GetString()?.Equals("true", StringComparison.OrdinalIgnoreCase) == true;

                // Setting cleaned data values in list and trimming others not dealt with
                cleaned.Add(new CleanLearner
                {
                    // Only calls trims if value is not null and instead uses empty string
                    Id = id,
                    FirstName = (raw.firstName ?? raw.first_name)?.Trim() ?? "",
                    LastName = (raw.lastName ?? raw.last_name)?.Trim() ?? "",
                    Email = raw.email?.Trim().ToLower() ?? "",
                    Phone = raw.phone?.Trim() ?? "",
                    StartDate = startDate,
                    Active = isActive,
                    Course = raw.course?.Trim() ?? ""
                });
            }
            // Return Cleaned and Invalid data
            return (cleaned, invalid);
        }
    }
}
