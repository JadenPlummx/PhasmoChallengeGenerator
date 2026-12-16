// ============================================================================
// File Name: ChallengeDataAccess.cs
// Author: Jaden Plummer
// Date: December 13, 2026
// Description: Handles saving and loading challenge data using JSON files.
// ============================================================================

using System.IO;
using System.Text.Json;

namespace PhasmoChallengeGenerator
{
    internal class ChallengeDataAccess
    {
        // Formats JSON files so they are easier to read.
        private readonly JsonSerializerOptions jsonOptions =
            new JsonSerializerOptions
            {
                WriteIndented = true
            };

        // Saves challenge data to a JSON file.
        public void SaveData(ChallengeData data, string filePath)
        {
            string jsonData = JsonSerializer.Serialize(data, jsonOptions);

            File.WriteAllText(filePath, jsonData);
        }

        // Loads challenge data from a JSON file.
        public ChallengeData LoadData(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return new ChallengeData();
            }

            string jsonData = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<ChallengeData>(
                jsonData, jsonOptions) ?? new ChallengeData();
        }
    }
}




