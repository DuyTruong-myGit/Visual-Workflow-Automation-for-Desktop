using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using FlowClick.Core.Interfaces;
using FlowClick.Core.Models;

namespace FlowClick.Engine.Persistence
{
    public class JsonProfileRepository : IProfileRepository
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public async Task<Profile?> LoadProfileAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            using var stream = File.OpenRead(filePath);
            return await JsonSerializer.DeserializeAsync<Profile>(stream, Options);
        }

        public async Task SaveProfileAsync(Profile profile, string filePath)
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var stream = File.Create(filePath);
            await JsonSerializer.SerializeAsync(stream, profile, Options);
        }
    }
}
