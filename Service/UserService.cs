using AutoMapper;
using College_App.Data;
using College_App.Data.Repository;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace College_App.Service
{
    public class UserService : IUserService
    {
        private readonly ICollegeRepository<User> _userRepo;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public UserService(ICollegeRepository<User> userRepo, IMapper mapper, IConfiguration config)
        {
            _userRepo = userRepo;
            _mapper = mapper;
            _config = config;
        }

        public async Task<bool> CreateAsync(UserDto dto)
        {
            //old way
            //if (dto == null)
            //    throw new ArgumentNullException(nameof(dto));

            //new method
            ArgumentNullException.ThrowIfNull(dto, $"the argurment {nameof(dto)} is null");
            var existingUser = await _userRepo.GetAsync(u => u.Username == dto.Username);

            if(existingUser != null )
            {
                throw new Exception("The username is already taken");
            }
            User user = _mapper.Map<User>(dto);
            user.IsDeleted = false;
            user.CreatedDate = DateTime.Now;
            user.ModifiedDate = DateTime.Now;

            if (!string.IsNullOrEmpty(dto.Password))
            {
                var passwordHash = CreatePasswordHarsh(dto.Password);
                user.Password = passwordHash.PasswordHash;
                user.PasswordSalt = passwordHash.Salt;
            }

            await _userRepo.CreateAsync(user);
            return true;

        }

        public async Task<LoginResponsDto> LoginUser(LoginsDto login)
        {
            var existingUser = await _userRepo.GetAsync
                (u => u.Username == login.Username
                ,IncludeProperties: "UserType"
                );
            if (existingUser == null || existingUser.IsDeleted)
            {
                return new LoginResponsDto
                {
                    IsSuccess = false,
                    Message = "Invalid username or user does not exist"
                };
            }
            //var passwordHash = CreatePasswordHarsh(password);
            //return existingUser.Password == passwordHash.PasswordHash && existingUser.PasswordSalt == passwordHash.Salt;

            var passwordHash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: login.Password,
                salt: Convert.FromBase64String(existingUser.PasswordSalt),
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8
                ));

           

            var IsValid = CryptographicOperations.FixedTimeEquals(
    Convert.FromBase64String(existingUser.Password),
    Convert.FromBase64String(passwordHash));

            if (IsValid)
            {
                var key = Encoding.ASCII.GetBytes(_config["UserSecret"]);
                var tokenHandler = new JwtSecurityTokenHandler();

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, existingUser.Username),
                    new Claim(ClaimTypes.NameIdentifier, existingUser.Id.ToString()),
                    new Claim(ClaimTypes.Role, existingUser.UserType.UserTypeName.Trim().ToUpper())
                };

                var tokenDescription = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddHours(4),
                    SigningCredentials = new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256
                        )
                };
                var token = tokenHandler.CreateToken(tokenDescription);

                return new LoginResponsDto
                {
                    IsSuccess = true,
                    Message = "Login Successful",
                    Token = tokenHandler.WriteToken(token)

                };
            }

            return new LoginResponsDto
            {
                IsSuccess = false,
                Message = "Invalid Password "
            };
            //return existingUser.Password == passwordHash;
        }

        public async Task<List<UserReadonlyDto>> GetUsersAsync()
        {
            var users = await _userRepo.GetAllByFilterAsync(u => !u.IsDeleted);
            return _mapper.Map<List<UserReadonlyDto>>(users);
        }

        public async Task<UserReadonlyDto> GetUserById(int id)
        {
            var users = await _userRepo.GetAsync(user => !user.IsDeleted && user.Id  == id);
                return _mapper.Map<UserReadonlyDto>(users);
        }
        public async Task<UserReadonlyDto> GetUserbyName(string name)
        {
            var users = await _userRepo.GetAsync(user => !user.IsDeleted && user.Username.Equals(name));
            return _mapper.Map<UserReadonlyDto>(users);
        }

        public async Task<bool> UpdateUser(UserDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto, nameof(dto));
            var existingUser = await _userRepo.GetAsync(u => u.Id == dto.Id, true);

            if (existingUser == null)
            {
                throw new Exception($"User not found with the Id: {dto.Id}");

            }
                var userToUpdate = _mapper.Map<User>(dto);
                userToUpdate.ModifiedDate = DateTime.Now;

            if (!string.IsNullOrEmpty(dto.Password))
            {
                var passwordHash = CreatePasswordHarsh(dto.Password);
                userToUpdate.Password = passwordHash.PasswordHash;
                userToUpdate.PasswordSalt = passwordHash.Salt;
            }

            await _userRepo.UpdateAsync(userToUpdate);
            return true;
        }

        public async Task<bool> DeleteUser(int id)
        {
            if (id <= 0)
                throw new ArgumentException(nameof(id));

            var existingUser = await _userRepo.GetAsync(u => u.Id == id);

            if(existingUser == null)
            {
                throw new Exception($"User not found with the Id: {id}");

            }
                existingUser.IsDeleted = true;
            await _userRepo.UpdateAsync(existingUser);
            return true;
        }
        public (string PasswordHash, string Salt) CreatePasswordHarsh(string password)
        {
            //create the salt
            var salt = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            //create Password hash
            var hash = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 256 / 8
                ));

            return (PasswordHash: hash, Salt: Convert.ToBase64String(salt));
            //return (hash, Convert.ToBase64String(salt)); 
        }

    }
}
