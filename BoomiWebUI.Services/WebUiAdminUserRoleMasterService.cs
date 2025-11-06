using BoomiWebUI.BusinessLogics;
using BoomiWebUI.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Services
{
    public interface IWebUiAdminUserRoleMasterService
    {
        List<AdminUserMaster> GetAllAdminUserRoles();
        List<RoleMaster> GetRoleMaster();
        //List<BuildingCode> GetBuildingCode();
        ResultSet ValidateUser(string cdsid);
        ResultSet AddUser(string cdsid, string role_id , string submitterCDSID, string opt, int ID);
        ResultSet DeleteUser(string cdsid);
        DataTable DB_GetMasterReport();
        UserRights GetUserRoleRights(string cdsid);
    }
    public class WebUiAdminUserRoleMasterService : IWebUiAdminUserRoleMasterService
    {
        IWebUiAdminUserRoleMasterBusinessLogics _IWebUiAdminUserRoleMasterBusinessLogics;
        public WebUiAdminUserRoleMasterService(IWebUiAdminUserRoleMasterBusinessLogics objIWebUiAdminUserRoleMasterBusinessLogics)
        {
            this._IWebUiAdminUserRoleMasterBusinessLogics = objIWebUiAdminUserRoleMasterBusinessLogics;
        }

        public List<AdminUserMaster> GetAllAdminUserRoles()
        {
            return _IWebUiAdminUserRoleMasterBusinessLogics.GetAllAdminUserRoles();
        }

        /*----Get All Role Master---*/
        public List<RoleMaster> GetRoleMaster()
        {
            return _IWebUiAdminUserRoleMasterBusinessLogics.GetRoleMaster();
        }

        /*----Get Building Code---*/
        //public List<BuildingCode> GetBuildingCode()
        //{
        //    return _IWebUiAdminUserRoleMasterBusinessLogics.GetBuildingCode();
        //}

        /*----Validate User---*/
        public ResultSet ValidateUser(string cdsid)
        {
            return _IWebUiAdminUserRoleMasterBusinessLogics.ValidateUser(cdsid);
        }

        /*----Add User---*/
        public ResultSet AddUser(string cdsid, string role_id , string submitterCDSID, string opt, int ID)
        {
            return _IWebUiAdminUserRoleMasterBusinessLogics.AddUser(cdsid, role_id, submitterCDSID, opt, ID);
        }
        /*----Delete User---*/
        public ResultSet DeleteUser(string cdsid)
        {
            return _IWebUiAdminUserRoleMasterBusinessLogics.DeleteUser(cdsid);
        }

        public DataTable DB_GetMasterReport()
        {
            DataTable dt = new DataTable();
            dt = _IWebUiAdminUserRoleMasterBusinessLogics.DB_GetMasterReport();
            return dt;
        }

        public UserRights GetUserRoleRights(string cdsid)
        {
            UserRights objUserRights = _IWebUiAdminUserRoleMasterBusinessLogics.GetUserRoleRights(cdsid);

            return objUserRights;
        }
    }
}
