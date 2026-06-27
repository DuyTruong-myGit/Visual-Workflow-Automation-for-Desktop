using System.Threading.Tasks;
using FlowClick.Core.Models;

namespace FlowClick.Core.Interfaces
{
    public interface IProfileRepository
    {
        Task<Profile?> LoadProfileAsync(string filePath);
        Task SaveProfileAsync(Profile profile, string filePath);
    }
}
