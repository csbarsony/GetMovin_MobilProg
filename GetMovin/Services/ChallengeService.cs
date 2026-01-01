using GetMovin.Models;

namespace GetMovin.Services
{
    public class ChallengeService : IChallengeService
    {
        private readonly IJsonStorageService _storageService;
        private const string ChallengesFileName = "challenges.json";
        private List<Challenge> _challenges;

        public ChallengeService(IJsonStorageService jsonStorage)
        {
            _storageService = jsonStorage;
            _challenges = new List<Challenge>();
        }

        private async Task LoadChallengesAsync()
        {
            var data = await _storageService.LoadAsync<ChallengeData>(ChallengesFileName);
            _challenges = data.Challenges ?? new List<Challenge>();

            // Ha üres, töltjük fel alapértelmezett kihívásokkal
            if (!_challenges.Any())
            {
                await InitializeDefaultChallengesAsync();
            }
        }

        private async Task SaveChallengesAsync()
        {
            var data = new ChallengeData { Challenges = _challenges };
            await _storageService.SaveAsync(ChallengesFileName, data);
        }

        private async Task InitializeDefaultChallengesAsync()
        {
            _challenges = new List<Challenge>
            {
                new Challenge
                {
                    Id = 1,
                    Name = "7 perces HIIT",
                    SportType = "gym",
                    Rounds = 7,
                    WorkSeconds = 45,
                    RestSeconds = 15,
                    Exercises = "Jumping jacks, Fekvőtámasz, Guggolás, Plank, Hasizom, Kitörés, Tricep dips",
                    IsAccepted = false,
                    IsCompleted = false
                },
                new Challenge
                {
                    Id = 2,
                    Name = "Reggeli jóga rutín",
                    SportType = "joga",
                    Rounds = 5,
                    WorkSeconds = 60,
                    RestSeconds = 20,
                    Exercises = "Nap üdvözlet, Harcos póz, Fa póz, Kutyapóz, Gyermek póz",
                    IsAccepted = false,
                    IsCompleted = false
                },
                new Challenge
                {
                    Id = 3,
                    Name = "Tabata kihívás",
                    SportType = "tabata",
                    Rounds = 8,
                    WorkSeconds = 20,
                    RestSeconds = 10,
                    Exercises = "Burpees, Mountain climbers, Ugrókötelek, High knees",
                    IsAccepted = false,
                    IsCompleted = false
                }
            };

            await SaveChallengesAsync();
        }

        public async Task<List<Challenge>> GetAllChallengesAsync()
        {
            await LoadChallengesAsync();
            return _challenges.ToList();
        }

        public async Task<Challenge> GetChallengeByIdAsync(int id)
        {
            await LoadChallengesAsync();
            return _challenges.FirstOrDefault(c => c.Id == id);
        }

        public async Task<int> AddChallengeAsync(Challenge challenge)
        {
            await LoadChallengesAsync();

            challenge.Id = _challenges.Any() ? _challenges.Max(c => c.Id) + 1 : 1;

            _challenges.Add(challenge);
            await SaveChallengesAsync();

            return challenge.Id;
        }

        public async Task UpdateChallengeAsync(Challenge challenge)
        {
            await LoadChallengesAsync();

            var existingChallenge = _challenges.FirstOrDefault(c => c.Id == challenge.Id);
            if (existingChallenge != null)
            {
                var index = _challenges.IndexOf(existingChallenge);
                _challenges[index] = challenge;
                await SaveChallengesAsync();
            }
        }

        public async Task DeleteChallengeAsync(int id)
        {
            await LoadChallengesAsync();

            var challenge = _challenges.FirstOrDefault(c => c.Id == id);
            if (challenge != null)
            {
                _challenges.Remove(challenge);
                await SaveChallengesAsync();
            }
        }

        public async Task AcceptChallengeAsync(int id)
        {
            await LoadChallengesAsync();

            var challenge = _challenges.FirstOrDefault(c => c.Id == id);
            if (challenge != null)
            {
                challenge.IsAccepted = true;
                await SaveChallengesAsync();
            }
        }

        public async Task CompleteChallengeAsync(int id)
        {
            await LoadChallengesAsync();

            var challenge = _challenges.FirstOrDefault(c => c.Id == id);
            if (challenge != null)
            {
                challenge.IsCompleted = true;
                challenge.CompletedDate = DateTime.Now;
                await SaveChallengesAsync();
            }
        }
    }

    public class ChallengeData
    {
        public List<Challenge> Challenges { get; set; } = new();
    }
}