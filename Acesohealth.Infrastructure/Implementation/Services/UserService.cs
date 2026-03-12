using Acesohealth.Core.Features.Commands.User;
using Acesohealth.Core.Features.DTO;
using Acesohealth.Core.Interfaces;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Data;
using static Acesohealth.Core.Common.Enums.CommonEnums;

namespace Acesohealth.Infrastructure.Implementation.Services
{
    public class UserService : IUserRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IBaseRepository _baseRepository;
        //private readonly IApplicationDbContext _applicationDBContext;

        public UserService(IConfiguration configuration, IHttpContextAccessor httpContextAccessor, IBaseRepository baseRepository)
        {
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _baseRepository = baseRepository;

        }

        public async Task<Users> CheckUserLoginCredentialAsync(string userName, string password)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@userName", userName);
            dynamicParameters.Add("@password", password);
            return await _baseRepository.GetFirstOrDefaultAsync<Users>(DatabaseName.AcesoHealthcare, "ssp_CheckLoginCredential", dynamicParameters, null, commandType: CommandType.StoredProcedure);
        }
        public async Task<int> CreateUserAsync(CreateUserCommand model, string passwordHash)
        {
                DynamicParameters dynamicParameters = new DynamicParameters();
                dynamicParameters.Add("@firstName", model.FirstName);
                dynamicParameters.Add("@lastName", model.LastName);
                dynamicParameters.Add("@email", model.Email);
                dynamicParameters.Add("@phone", model.Phone);
                dynamicParameters.Add("@userName", model.UserName);
                dynamicParameters.Add("@password", passwordHash);
                dynamicParameters.Add("@userType", model.UserType);
                dynamicParameters.Add("@userKey", model.Password);
                dynamicParameters.Add("@createdBy", 1);
                var result = await _baseRepository.ExecuteScalarAsync<int>(DatabaseName.AcesoHealthcare, "ssp_RegisterUser", dynamicParameters, null, null, CommandType.StoredProcedure);
            return result;
        }

        public async Task<object> GetUserTypeAsync()
        {
            return await _baseRepository.GetAsync<Usertype>(DatabaseName.AcesoHealthcare, "Select Id,UserType from UserType where IsActive=1", null, 0, CommandType.Text);
        }

        //public async Task<object> ActivateUserAsync(int userId)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@userId", userId);
        //        return await con.ExecuteScalarAsync("ssp_ActivateUser", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}

        //public async Task<int> ForgotPasswordAsync(string email)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@userEmail", email);
        //        return await con.ExecuteScalarAsync<int>("ssp_ResetUserPassword", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}

        public async Task<Users> GetUserDetailByIdAsync(int userId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@userId", userId);
            return await _baseRepository.GetFirstOrDefaultAsync<Users>(DatabaseName.AcesoHealthcare, "ssp_GetUserDetailbyId", dynamicParameters, null, commandType: CommandType.StoredProcedure);
        }

        //public async Task<int> SetNewPasswordAsync(int userId, string password)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@userId", userId);
        //        dynamicParameters.Add("@newPassword", password);
        //        return await con.ExecuteScalarAsync<int>("ssp_ChangeUserPassword", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}

        //public async Task<object> GetCountryListAsync()
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        return await con.QueryAsync("select CountryId,CountryName from CountryMaster where IsActive=1", null, null, null, CommandType.Text);
        //    }
        //}

        //public async Task<object> GetStateListAsync()
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        return await con.QueryAsync("select StateId,StateName from StateMaster where IsActive=1", null, null, null, CommandType.Text);
        //    }
        //}


        //public async Task<object> GetUsersListAsync(GetUserListQuery request)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@search", request.Search);
        //        dynamicParameters.Add("@pageNumber", request.PageNumber);
        //        dynamicParameters.Add("@pageSize", request.PageSize);
        //        return await con.QueryAsync("ssp_GetUserList", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}

        //public async Task<object> GetUserDataAsync(int id, string type)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@userId", id);
        //        dynamicParameters.Add("@type", type);
        //        return await con.QueryAsync("ssp_GetUserProfileData", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}


        //public async Task<object> UpdateUserProfileAsync(UpdateUserProfileCommand model, string passwordHash)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@userId", model.UserId);
        //        dynamicParameters.Add("@firstName", model.FirstName);
        //        dynamicParameters.Add("@lastName", model.LastName);
        //        dynamicParameters.Add("@email", model.Email);
        //        dynamicParameters.Add("@phone", model.Phone);
        //        dynamicParameters.Add("@address", model.Address);
        //        dynamicParameters.Add("@country", model.Country);
        //        dynamicParameters.Add("@state", model.State);
        //        dynamicParameters.Add("@city", model.City);
        //        dynamicParameters.Add("@zipCode", model.ZipCode);
        //        dynamicParameters.Add("@userName", model.UserName);
        //        dynamicParameters.Add("@password", passwordHash);
        //        dynamicParameters.Add("@userType", model.UserType);
        //        dynamicParameters.Add("@agencyId", model.AgencyId);
        //        dynamicParameters.Add("@createdBy", 1);
        //        dynamicParameters.Add("@userKey", model.Password);
        //        dynamicParameters.Add("@profileLogo", model.ProfileLogo);
        //        return await con.ExecuteScalarAsync("ssp_CreateUpdateUserProfile", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}

        //public async Task<object> DeleteUserAsync(int userId)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@userId", userId);
        //        return await con.ExecuteScalarAsync("ssp_DeleteUser", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}

        //public async Task<int> UpdateAdminProfileAsync(AdminUserProfileCommand model)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@userId", model.UserId);
        //        dynamicParameters.Add("@firstName", model.FirstName);
        //        dynamicParameters.Add("@lastName", model.LastName);
        //        dynamicParameters.Add("@email", model.Email);
        //        dynamicParameters.Add("@phone", model.Phone);
        //        dynamicParameters.Add("@companyName", model.CompanyName);
        //        dynamicParameters.Add("@location", model.Location);
        //        dynamicParameters.Add("@createdBy", model.UserId);
        //        dynamicParameters.Add("@profile", model.Profile);
        //        return await con.ExecuteScalarAsync<int>("ssp_AdminUserProfile", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}

        //public async Task<int> ActiveDeactiveUserAsync(ActiveDeactiveUserCommand model)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@id", model.UserId);
        //        dynamicParameters.Add("@isActive", model.CheckValue);
        //        return await con.ExecuteScalarAsync<int>("ssp_ActiveDeactiveUser", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}

        //public async Task<int> BlockUnBlockUserAsync(BlockUnBlockUserCommand model)
        //{
        //    using (var con = _applicationDBContext.GetConnection())
        //    {
        //        DynamicParameters dynamicParameters = new DynamicParameters();
        //        dynamicParameters.Add("@id", model.UserId);
        //        dynamicParameters.Add("@isActive", model.CheckValue);
        //        return await con.ExecuteScalarAsync<int>("ssp_BlockUnBlockUser", dynamicParameters, null, null, CommandType.StoredProcedure);
        //    }
        //}

    }
}
