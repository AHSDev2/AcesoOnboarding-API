using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acesohealth.Core.Common.Constants
{
    public class StaticEnums
    {
    }
        public static class StatusMessage
        {
            public const string InvalidUserOrPassword = "User id and password combination does not exists.";
            public const string ClientActiveStatus = "Your profile is not active, please contact with your system administrator";
            public static string NotExist = "User dosen't exists.";
            public static string UserDeleted = "User deleted successfully";
            public const string VerifiedBusinessName = "Domain verified";
            public const string UnVerifiedBusinessName = "This domain not available please contact admin";
            public const string InvalidCSVFile = "Please select a valid CSV file";
            public const string FileNoData = "File have no data";
            public const string InvalidToken = "Please enter valid token";
            public const string TokenRequired = "Token Required";
            public const string NotFound = "Data not found";
            public const string ServerError = "Internal Server error";
            public const string FetchMessage = "Success";
            public const string AlreadyExists = "You cannot remove this, as it is associated somewhere in the application";
            public const string PatientAlreadyExist = "Patient already exist";

            //User
            public const string UserAlreadyExist = "User already exist";
            public const string UserSave = "User Account has been created successfully";
            public const string UserForgotPassword = "Please check your email to reset your Account Password";
            public const string UserAlreadyRequestedForResetPassword = "User have already requested for Reset Password";
            public const string UserActivation = "User have successfully activated the Account";
            public const string UserAlreadyActivated = "User have already activated the Account";
            public const string UserResetPassword = "User have successfully reset the Password";
            public const string UserAlreadyResetPassword = "User have already reset the Password";
            public const string EmailAlreadyExist = "Email already Exists!";
            public const string EmailDoesNotExist = "Email doesn't Exists!";
            public const string UserNameAlreadyExist = "UserName Already Exists!";
            //Pathway
            public const string PathwayAlreadyExist = "Pathway already exist";
            public const string PathwaySave = "Pathway has been saved successfully";
            public const string PathwayDeleted = "Pathway has been deleted successfully.";

            //Roles
            public const string UserRoleAlreadyExist = "Role name already exist";
            public const string RoleSave = "Role has been saved successfully.";
            public const string RoleUpdated = "Role has been updated successfully.";
            public const string RoleDeleted = "Role has been deleted successfully.";

            //Helath Plan
            public const string HeathplanAlreadyExist = "Heath plan name already exist";
            public const string HeathplanSave = "Heath plan has been saved successfully.";
            public const string HeathplanUpdated = "Heath plan has been updated successfully.";
            public const string HeathplanDeleted = "Heath plan has been deleted successfully.";

            public const string ErrorOccured = "Unfortunately, some error was encountered.";

            //Content Management

            public const string ContentSave = "Content has been saved successfully";
        }
        public static class UserAccountNotification
        {
            public const string PasswordExpired = "Your password expired, please update it.";
            public const string AccountLockNotification = "Your password will expire in";
            public const string Success = "Successfully Logged in";
        }
        public static class DatabaseTables
        {
            public const string HealthPlans = "UserRoles";
        }

        public static class ConnectionEnum
        {
            public const string Server = "LAPTOP-LHF9OJVF\\SQLEXPRESS";
            public const string Database = "AcesoHealthcare";
            public const string User = "sa";
            public const string Password = "Aceso01!";
            public const string Host = "AcesoHealthcare";
            public const string DomainUrl = "";
        }
    }
