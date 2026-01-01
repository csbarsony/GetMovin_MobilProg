using GetMovin.Models;

namespace GetMovin.Services
{
    public interface IChallengeService
    {
        Task AcceptChallengeAsync(int id);
        Task<int> AddChallengeAsync(Challenge challenge);
        Task CompleteChallengeAsync(int id);
        Task DeleteChallengeAsync(int id);
        Task<List<Challenge>> GetAllChallengesAsync();
        Task<Challenge> GetChallengeByIdAsync(int id);
        Task UpdateChallengeAsync(Challenge challenge);
    }
}