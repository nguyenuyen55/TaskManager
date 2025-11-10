using Microsoft.EntityFrameworkCore;
using Service.AuthAPI.Core;
using Service.AuthAPI.Core.Constants;
using Service.AuthAPI.Core.Entities;
using Service.AuthAPI.Core.Helper;
using Service.AuthAPI.DTO;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Service.AuthAPI.Services
{
    public interface IUserService
    {
        Task<User> GetByEmail(string email);
        User SetPassword(User user, string password);
        byte[] CombineSaltAndPassword(byte[] saltBytes, string password);
        Task<User> SignUp(LoginDTO loginDTO);
        Task<bool> Add(AddUserDTO model);
        Task<bool> Update(UpdateUserDTO model);
        Task<List<User>> Search(BaseSearchDTO model);
    }
    public class UserService : IUserService
    {
        // Chỉ chứa chữ cái (a-z A-Z), chữ số (0-9), và dấu gạch dưới (_).
        // Độ dài từ 3 đến 15 ký tự.
        // Không bắt dầu hoặc kết thúc bằng dấu gạch dưới.
        public const string UserNamePattern = @"^(?=.{3,30}$)(?![_])[a-zA-Z0-9_]+(?<![_])$";
        public const string EmailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$";
        public const string PasswordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]{8,20}$";
        private readonly IdentityContext _identityContext;
        public UserService(IdentityContext identityContext)
        {
            _identityContext = identityContext;
        }
        public User SetPassword(User user, string password)
        {
            var saltBytes = new byte[0x10];
            using (var random = new RNGCryptoServiceProvider())
            {
                random.GetBytes(saltBytes);
            }
            user.PasswordSalt = Convert.ToBase64String(saltBytes);
            user.Password = ComputeHasBase64(saltBytes, password);
            return user;

        }
        public string ComputeHasBase64(byte[] saltBytes, string password)
        {
            var combinedBytes = CombineSaltAndPassword(saltBytes, password);
            return CryptoHelper.HashPassword(Encoding.Unicode.GetString(combinedBytes));
        }

        public byte[] CombineSaltAndPassword(byte[] saltBytes, string password)
        {
            var passwordBytes = Encoding.Unicode.GetBytes(password);
            return saltBytes.Concat(passwordBytes).ToArray();
        }

        public async Task<User> GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentNullException(MessageConstant.MISSING_PARAM);
            }
            email = email.Trim().ToLower();
            return await _identityContext.Users.FirstOrDefaultAsync(x => x.Email.ToLower() == email && !x.Deleted && x.Status == Core.Enum.UserStatusEnum.active);
        }

        public async Task<User> SignUp(LoginDTO loginDTO)
        {
            if (loginDTO.Password != loginDTO.ConfirmPassword)
            {
                throw new ApplicationException(UserMessage.CONFIRM_PASSWORD_NOT_CORRECT);
            }
            ValidateUserInfo(loginDTO.Username, loginDTO.Email, loginDTO.Password);

            if (await _identityContext.Users.AnyAsync(t => t.UserName.ToLower() == loginDTO.Username.ToLower() && !t.Deleted))
            {
                throw new AggregateException(UserMessage.USERNAME_EXIST);
            }
            if (await _identityContext.Users.AnyAsync(t => t.Email.ToLower() == loginDTO.Email.ToLower() && !t.Deleted))
            {
                throw new AggregateException(UserMessage.EMAIL_EXIST);
            }
            var user = new User()
            {
                Id = 0,
                UserName = loginDTO.Username,
                Email = loginDTO.Email,
                Role = Core.Enum.RoleEnum.User,
                Status = Core.Enum.UserStatusEnum.active,
                CreatedOn = DateTime.UtcNow,
                Deleted = false,
            };
            user = SetPassword(user, loginDTO.Password);

            await _identityContext.Users.AddAsync(user);
            await _identityContext.SaveChangesAsync();
            return user;

        }
        private void ValidateUserInfo(string username, string email, string password)
        {
            ValidateUserInfo(username, email);
           
            if (string.IsNullOrEmpty(password))
            {
                throw new ApplicationException(UserMessage.PASSWORD_REQUIRED);
            }
           
            //if (!Regex.IsMatch(password, PasswordPattern))
            //{
            //    throw new ApplicationException(UserMessage.INVAILID_PASSWORD);
            //}
        }
        private void ValidateUserInfo(string username, string email)
        {
            if (string.IsNullOrEmpty(username))
            {
                throw new ApplicationException(UserMessage.USERNAME_REQUIRED);
            }
            if (string.IsNullOrEmpty(email))
            {
                throw new ApplicationException(UserMessage.EMAIL_REQUIRED);
            }
            
            if (!Regex.IsMatch(username, UserNamePattern))
            {
                throw new ApplicationException(UserMessage.INVAILID_USERNAME);
            }
            if (!Regex.IsMatch(email, EmailPattern))
            {
                throw new ApplicationException(UserMessage.INVAILID_EMAIL);
            }
            
        }
        public async Task<bool> Add(AddUserDTO model)
        {
         
            if (await _identityContext.Users.AnyAsync(t => t.UserName.ToLower() == model.UserName.ToLower() && !t.Deleted))
            {
                throw new AggregateException(UserMessage.USERNAME_EXIST);
            }
            if (await _identityContext.Users.AnyAsync(t => t.Email.ToLower() == model.Email.ToLower() && !t.Deleted))
            {
                throw new AggregateException(UserMessage.EMAIL_EXIST);
            }
            var user = new User()
            {
                Id = 0,
                UserName = model.UserName,
                Email = model.Email,
                Role = Core.Enum.RoleEnum.User,
                Status = Core.Enum.UserStatusEnum.active,
                CreatedOn = DateTime.UtcNow,
                Deleted = false,
                FullName = model.FullName,
                Title = model.Title,
            };
            user = SetPassword(user, model.Password);

            await _identityContext.Users.AddAsync(user);
            await _identityContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Update(UpdateUserDTO model)
        {
            var user = await _identityContext.Users.FirstOrDefaultAsync(t=>t.Id==model.Id && !t.Deleted);
            if (user == null)
            {
                throw new ApplicationException(MessageConstant.NOT_FOUND);
            }
            ValidateUserInfo(model.UserName, model.Email);
            if (await _identityContext.Users.AnyAsync(t => t.Id != model.Id && t.UserName.ToLower() == model.UserName.ToLower() && !t.Deleted))
            {
                throw new ApplicationException(UserMessage.USERNAME_EXIST);
            }if (await _identityContext.Users.AnyAsync(t => t.Id != model.Id && t.Email.ToLower() == model.Email.ToLower() && !t.Deleted))
            {
                throw new ApplicationException(UserMessage.USERNAME_EXIST);
            }
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.FullName = model.FullName;
            user.Title = model.Title;
            user.Role = model.Role;
            user.Status = model.Status;
            user.ModifiedOn=DateTime.Now;
             _identityContext.Users.Update(user);
            await _identityContext.SaveChangesAsync();
            return true;    
        }

        public async Task<List<User>> Search(BaseSearchDTO model)
        {
         var data= _identityContext.Users.AsNoTracking().OrderBy(t=>t.FullName).Where(t=>!t.Deleted);
            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                 model.Keyword= model.Keyword.ToLower();
                data=data.Where(t=>t.UserName.ToLower().Contains(model.Keyword)|| t.Email.ToLower().Contains(model.Keyword)||
                (t.FullName!=null && t.FullName.ToLower().Contains(model.Keyword))||
                (t.Title!=null && t.Title.ToLower().Contains(model.Keyword)));
            }
            model.Total = await data.CountAsync();
            if (model.PageSize > 0)
            {
                data=data.Skip(model.Skip).Take(model.PageSize);
            }
            var result=await data.ToListAsync();
            foreach (var item in result) {
                item.HideSecretInformation();
            }
            return result;
                
        }
    }
}
