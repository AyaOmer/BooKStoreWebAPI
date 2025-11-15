using BookStoreWebApi.DTO;
using BookStoreWebApi.Helpers;
using BookStoreWebApi.Models;
using BookStoreWebApi.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BookStoreWebApi.Services.implementation
{
    public class AuthServices : IAuthServices
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private IRepositry<Writer> _writerRepo;
        private readonly JWT _jwt;

        public AuthServices(UserManager<ApplicationUser> userManager,
            IOptions<JWT> jwt, RoleManager<IdentityRole> roleManager,
            IRepositry<Writer> writerRepo)
        {
            _userManager = userManager;
            _jwt = jwt.Value;
            _roleManager = roleManager;
            _writerRepo = writerRepo;
        }

        public async Task<AuthModel> RegisterAsync(RegisterDto model)
        {
            if (await _userManager.FindByEmailAsync(model.Email) is not null)
                return new AuthModel { Message = "Email is already registered!" };

            if (await _userManager.FindByNameAsync(model.Username) is not null)
                return new AuthModel { Message = "Username is already registered!" };

            var user = new ApplicationUser
            {
                UserName = model.Username,
                Email = model.Email,
                FullName= model.FirstName +" "+ model.LastName,
                Address=model.Address
               
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new AuthModel { Message = errors };
            }
            var role = "User";
            if(!model.isWriter)
              await _userManager.AddToRoleAsync(user, "User");
            else
            {
                await _userManager.AddToRoleAsync(user, "Writer");
                var writer = new Writer
                {
                    UserId = user.Id,
                    TotalBooks=0
                };
                _writerRepo.addAsync(writer);

                role = "Writer";
            }
            var jwtSecurityToken = await CreateJwtToken(user);
            return new AuthModel {
            Email=user.Email,
            Expiration= jwtSecurityToken.ValidTo,
            IsAuthenticated=true,
            Roles=new List<string> { role},
            Token=new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
            Username=user.UserName
            };
        }
        public async Task<AuthModel> GetTokenAsync(TokenRequestDto model)
        {
            var authModel = new AuthModel();

            var user = await _userManager.FindByEmailAsync(model.Email);
            var allUsers = _userManager.Users.FirstOrDefault(u => u.Email == model.Email);


            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                authModel.Message = $"Email or Password is incorrect! \n {allUsers}";
                
                return authModel;
            }

            Console.WriteLine($"Looking for user: {model.Email}");
            Console.WriteLine(user == null ? "User not found!" : $"Found: {user.Email}");

            var jwtSecurityToken = await CreateJwtToken(user);
            var rolesList = await _userManager.GetRolesAsync(user);

            authModel.IsAuthenticated = true;
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            authModel.Email = user.Email;
            authModel.Username = user.UserName;
            authModel.Expiration = jwtSecurityToken.ValidTo;
            authModel.Roles = rolesList.ToList();

            return authModel;
        }

        public async Task<string> AddRoleAsync(AddRoleDto model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user is null || !await _roleManager.RoleExistsAsync(model.Role))
                return "Invalid user ID or Role";

            if (await _userManager.IsInRoleAsync(user, model.Role))
                return "User already assigned to this role";

            var result = await _userManager.AddToRoleAsync(user, model.Role);

            return result.Succeeded ? string.Empty : "Sonething went wrong";
        }

        private async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = new List<Claim>();

            foreach (var role in roles)
                roleClaims.Add(new Claim("roles", role));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id)
                //new Claim(ClaimTypes.NameIdentifier, user.Id) // <-- use NameIdentifier
            }
            .Union(userClaims)
            .Union(roleClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(_jwt.DurationInDays),
                signingCredentials: signingCredentials);

            return jwtSecurityToken;
        }
    }
}

