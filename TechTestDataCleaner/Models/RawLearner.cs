using System;
using System.Numerics;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace TechTestDataCleaner.Models
{
    public class RawLearner
    {
        //Establishing values to be cleaned but also accounting for them to be null or incorrect
        //Converting certain volatile values to JsonElements to be flexible and ready to be dealt with properly in cleaning to avoid errors in messy output from API
        public JsonElement id { get; set; }
        public string? firstName { get; set; }
        public string? first_name { get; set; }
        public string? lastName { get; set; }
        public string? last_name { get; set; }
        public string? email { get; set; }
        public string? phone { get; set; }
        public string? startDate { get; set; }
        public JsonElement active { get; set; }
        public string? course { get; set; }
    }
}
