using Business.Abstract;
using Business.BusinessAspects.Autofac;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using Core.Utilities.Security.Hashing;
using DataAccess.Abstract;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class UserManager : IUserService
    {

        IUserDal _userDal;
        IOperationClaimDal _operationClaimDal;
        IUserOperationClaimDal _userOperationClaimDal;

        public UserManager(IUserDal userDal, IOperationClaimDal operationClaimDal, IUserOperationClaimDal userOperationClaimDal)
        {
            _userDal = userDal;
            _operationClaimDal = operationClaimDal;
            _userOperationClaimDal = userOperationClaimDal;
        }
        public List<OperationClaim> GetClaims(User user)
        {
            return _userDal.GetClaims(user);
        }

        public void Add(User user)
        {
            _userDal.Add(user);
        }

        public IDataResult<List<User>> GetAll()
        {
            return new SuccessDataResult<List<User>>(_userDal.GetAll(), "Kullanıcılar listelendi.");
        }

        public IDataResult<User> GetById(int id)
        {
            return new SuccessDataResult<User>(_userDal.Get(u => u.Id == id));
        }

        public IDataResult<List<OperationClaim>> GetClaimsByUserId(int userId)
        {
            var user = _userDal.Get(u => u.Id == userId);
            if (user == null)
            {
                return new ErrorDataResult<List<OperationClaim>>("Kullanıcı bulunamadı.");
            }
            return new SuccessDataResult<List<OperationClaim>>(_userDal.GetClaims(user));
        }

        [SecuredOperation("admin")]
        public IDataResult<List<OperationClaim>> GetAllClaims()
        {
            return new SuccessDataResult<List<OperationClaim>>(_operationClaimDal.GetAll());
        }

        [SecuredOperation("admin")]
        public IResult AddUserClaim(UserOperationClaim userOperationClaim)
        {
            var user = _userDal.Get(u => u.Id == userOperationClaim.UserId);
            if (user == null)
            {
                return new ErrorResult("Kullanıcı bulunamadı.");
            }

            var claim = _operationClaimDal.Get(c => c.Id == userOperationClaim.OperationClaimId);
            if (claim == null)
            {
                return new ErrorResult("Geçersiz rol (OperationClaimId) bilgisi.");
            }

            var exists = _userOperationClaimDal.Get(u =>
                u.UserId == userOperationClaim.UserId &&
                u.OperationClaimId == userOperationClaim.OperationClaimId);
            if (exists != null)
            {
                return new ErrorResult("Bu rol kullanıcıda zaten tanımlı.");
            }

            _userOperationClaimDal.Add(userOperationClaim);
            return new SuccessResult("Rol başarıyla atandı.");
        }

        [SecuredOperation("admin")]
        public IResult DeleteUserClaim(UserOperationClaim userOperationClaim)
        {
            _userOperationClaimDal.Delete(userOperationClaim);
            return new SuccessResult("Rol başarıyla silindi.");
        }

        [SecuredOperation("admin")]
        public IResult UpdateUserClaims(int userId, List<int> operationClaimIds)
        {
            var existingClaims = _userOperationClaimDal.GetAll(u => u.UserId == userId);
            foreach (var claim in existingClaims)
            {
                _userOperationClaimDal.Delete(claim);
            }

            if (operationClaimIds != null)
            {
                foreach (var claimId in operationClaimIds)
                {
                    _userOperationClaimDal.Add(new UserOperationClaim
                    {
                        UserId = userId,
                        OperationClaimId = claimId
                    });
                }
            }

            return new SuccessResult("Kullanıcı rolleri başarıyla güncellendi.");
        }

        public IResult AddUser(UserAddDto userAddDto)
        {
            var existingUser = _userDal.Get(u => u.Email == userAddDto.Email);
            if (existingUser != null)
            {
                return new ErrorResult("Bu e-posta adresi zaten sistemde kayıtlı.");
            }

            byte[] passwordHash, passwordSalt;
            HashingHelper.CreatePasswordHash(userAddDto.Password, out passwordHash, out passwordSalt);

            var user = new User
            {
                FirstName = userAddDto.FirstName,
                LastName = userAddDto.LastName,
                Email = userAddDto.Email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                PhoneNumber = userAddDto.PhoneNumber,
                BirthDate = userAddDto.BirthDate,
                GenderId = userAddDto.GenderId,
                EducationLevelId = userAddDto.EducationLevelId,
                Status = true
            };

            _userDal.Add(user);
            return new SuccessResult("Kullanıcı başarıyla eklendi.");
        }


        public IResult Update(User user)
        {
            var existingUser = _userDal.Get(u => u.Id == user.Id);
            if (existingUser == null)
            {
                return new ErrorResult("Güncellenecek kullanıcı bulunamadı.");
            }
            if (user.PasswordHash == null || user.PasswordSalt == null)
            {
                user.PasswordHash = existingUser.PasswordHash;
                user.PasswordSalt = existingUser.PasswordSalt;
            }
            _userDal.Update(user);
            return new SuccessResult("Kullanıcı başarıyla güncellendi.");
        }

        public IResult Delete(UserDeleteDto userDeleteDto)
        {
            var userToDelete = _userDal.Get(u =>
            u.FirstName.ToLower() == userDeleteDto.FirstName.ToLower() &&
            u.LastName.ToLower() == userDeleteDto.LastName.ToLower() &&
            u.Email.ToLower() == userDeleteDto.Email.ToLower());


            if (userToDelete == null)
            {
                return new ErrorResult("Girilen ad, soyad ve e-posta bilgileriyle eşleşen kullanıcı bulanamadı.");
            }
            _userDal.Delete(userToDelete);
            return new SuccessResult("Kullanıcı başarıyla silindi.");
        }


        public IDataResult<User> GetByEmail(string email)
        {
            var user = _userDal.Get(u => u.Email == email);
            if (user == null)
            {
                return new ErrorDataResult<User>("Kullanıcı bulunamadı.");
            }
            return new SuccessDataResult<User>(user);
        }

        public IDataResult<List<User>> GetByName(string name)
        {
            var user = _userDal.GetAll(u => (u.FirstName + " " + u.LastName).Contains(name));
            if (user == null)
            {
                return new ErrorDataResult<List<User>>("Kullanıcı bulunamadı.");
            }
            return new SuccessDataResult<List<User>>(user);
        }

        public User GetByMail(string email)
        {
            return _userDal.Get(u => u.Email == email);
        }

        public IDataResult<UserForUpdateDto> GetUserForUpdate(UserSearchDto userSearchDto)
        {
            var user = _userDal.Get(u =>
        u.FirstName.ToLower() == userSearchDto.FirstName.Trim().ToLower() &&
        u.LastName.ToLower() == userSearchDto.LastName.Trim().ToLower() &&
        u.Email.ToLower() == userSearchDto.Email.Trim().ToLower());

            if (user == null)
            {
                return new ErrorDataResult<UserForUpdateDto>("Girilen bilgilerle eşleşen kullanıcı bulunamadı.");
            }

            var userDto = new UserForUpdateDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                BirthDate = user.BirthDate,
                GenderId = user.GenderId,
                EducationLevelId = user.EducationLevelId,
                Status = user.Status
            };

            return new SuccessDataResult<UserForUpdateDto>(userDto);
        }

        public IResult UpdateUser(UserForUpdateDto userForUpdateDto)
        {
            var existingUser = _userDal.Get(u => u.Id == userForUpdateDto.Id);
            if (existingUser == null)
            {
                return new ErrorResult("Güncellenecek kullanıcı bulunamadı.");
            }

            var emailCheck = _userDal.Get(u => u.Email == userForUpdateDto.Email && u.Id != userForUpdateDto.Id);
            if (emailCheck != null)
            {
                return new ErrorResult("Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor.");
            }

            existingUser.FirstName = userForUpdateDto.FirstName;
            existingUser.LastName = userForUpdateDto.LastName;
            existingUser.Email = userForUpdateDto.Email;
            existingUser.PhoneNumber = userForUpdateDto.PhoneNumber;
            existingUser.BirthDate = userForUpdateDto.BirthDate;
            existingUser.GenderId = userForUpdateDto.GenderId;
            existingUser.EducationLevelId = userForUpdateDto.EducationLevelId;
            existingUser.Status = userForUpdateDto.Status;

            _userDal.Update(existingUser);
            return new SuccessResult("Kullanıcı bilgileri başarıyla güncellendi.");
        }
        
    }

}

