using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Infrastructure.Contracts.Security
{
    public interface IUserValidation
    {
        bool IsValidUser(string userName, string domian, string firstLogin = "N");

        bool IsLoginUser(string userName, string password);


        string GetUserID(string loginID, string domain);

        string GetAccessType(string userID, string domain, string programId = "");

        int GetUserIDNumeric(string userID, string domain);
        string GetUserPreferences(int userIDNumeric, string preferenceType);
    }
}
