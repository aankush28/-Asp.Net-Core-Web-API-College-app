using AutoMapper;
using CollegeApp.Data;
using DemoNeoGovTest.Data;
using DemoNeoGovTest.Data.Repository;
using DemoNeoGovTest.Models;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace DemoNeoGovTest.Service
{
    public class UserService: IUserService
    {
        private readonly ICollegeRepository<User> _userRepository;
        private readonly IMapper _mapper;
        public UserService(ICollegeRepository<User> userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateUserAsync(UserDTO userDTO)
        {
            ArgumentNullException.ThrowIfNull(userDTO, $"the argument {nameof(userDTO)} is null");
            var existingUser = await _userRepository.GetAsync(u => u.Username.Equals(userDTO.Username));
            if (existingUser != null)
            {
                throw new ArgumentException($"User with username {userDTO.Username} already exists.");
            }
            User user = _mapper.Map<User>(userDTO);
            user.IsDeleted = false;
            user.CreatedDate = DateTime.UtcNow;
            user.ModifiedDate = DateTime.UtcNow;

            if(!string.IsNullOrEmpty(userDTO.Password))
            {
                var (passwordHash, salt) = CreatePasswordHashWithSalt(userDTO.Password);
                user.Password = passwordHash;
                user.PasswordSalt = salt;
            }
            else
            {
                throw new ArgumentException("Password cannot be null or empty.");
            }
             await _userRepository.CreateAsync(user);
            return true;
        }

        public (string PasswordHash,string Salt) CreatePasswordHashWithSalt(string password)
        {
            var salt = new byte[128/8];
            using(var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            //crate password salt hash
            var hash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256/8
            )); 
            return (hash, Convert.ToBase64String(salt));
        }
    }
}
