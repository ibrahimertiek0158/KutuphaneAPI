using Core.Entities.Concrete;
using Core.Utilities.Results;
using Entities.DTOs;
using System.Collections.Generic;

namespace Business.Abstract
{
    public interface IUserService
    {
        List<OperationClaim> GetClaims(User user);
        void Add(User user);

        IDataResult<List<User>> GetAll();
        IDataResult<User> GetById(int id);
        IDataResult<List<OperationClaim>> GetClaimsByUserId(int userId);
        IDataResult<List<OperationClaim>> GetAllClaims();
        IResult AddUserClaim(UserOperationClaim userOperationClaim);
        IResult DeleteUserClaim(UserOperationClaim userOperationClaim);
        IResult UpdateUserClaims(int userId, List<int> operationClaimIds);
        IResult AddUser(UserAddDto userAddDto);
        IResult Update(User user);
        IResult Delete(UserDeleteDto userDeleteDto);


        User GetByMail(string email);
        IDataResult<User> GetByEmail(string email);       
        IDataResult<List<User>> GetByName(string name);
        IDataResult<UserForUpdateDto> GetUserForUpdate(UserSearchDto userSearchDto);
        IResult UpdateUser(UserForUpdateDto userForUpdateDto);
        

    }
}
