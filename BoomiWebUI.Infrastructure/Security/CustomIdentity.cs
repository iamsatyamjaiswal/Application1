/*-----------------------------------------------------------------
File Name       :  CustomIdentity.cs
Created By      :  
Created on      :  
Revision History:  
------------------------------------------------------------------*/
using System;
using System.Security.Principal;

namespace BoomiWebUI.Infrastructure.Security
{
    public class CustomIdentity : IIdentity
    {
        #region  Private Members 

        private string winUserID;                  //  win UserID 
        private string domain;                 //  Domain Name
        private string loginID;                // Login ID of the user
        private string name;                   // Name as returned by ASP.NET (Complete Login UserID + '\' + Domain)
        private string role;                   //Custom role of the user composite of all the premissions
        private string defaultLocation;           //Default Location
        private string Group;               //  Group
        private string useridNumeric;          //Numeric User id  
        private string username;               //User Name
        private string programId;              //to Set program ID 
        private string ipAddress;              // to Set client IP address 
        private string mchineName;             // to set Client machine name 

              #endregion

        #region Constructor 

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomIdentity"/> class.
        /// </summary>
        /// <param name="userIdentity">The user identity.</param>
        public CustomIdentity(IIdentity userIdentity)
        {
            int i = userIdentity.Name.IndexOf('\\');

            name = userIdentity.Name;
            if (i == -1)
            {
                loginID = "";
                domain = "";
                username = "";
                winUserID = "";
            }
            else
            {
                loginID = name.Substring(i + 1);
                domain = name.Substring(0, i);
                username = name.Substring(i + 1);
                winUserID = name.Substring(i + 1);
            }
        }



        /// <summary>
        /// Initializes a new instance of the <see cref="CustomIdentity"/> class.
        /// </summary>
        /// <param name="userIdentity">The user identity.</param>
        /// <param name="role">The role.</param>
        public CustomIdentity(IIdentity userIdentity, string role) : this(userIdentity)
        {
            this.Role = role;
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="CustomIdentity"/> class.
        /// </summary>
        /// <param name="userIdentity">The user identity.</param>
        /// <param name="role">The role.</param>
        /// <param name="progarId">The progar identifier.</param>
        /// <param name="machineName">Name of the machine.</param>
        /// <param name="ipAddress">The ip address.</param>
        public CustomIdentity(IIdentity userIdentity, string role, string progarId, string machineName, string ipAddress) : this(userIdentity, role)
        {
            this.programId = progarId;
            this.ipAddress = ipAddress;
            this.mchineName = machineName;
        }



        #endregion

        #region  Properties 

        /// <summary>
        /// Gets the program identifier.
        /// </summary>
        /// <value>
        /// The program identifier.
        /// </value>
        public string ProgramId
        {
            get
            {
                string strRestun = "";
                if ((ProgramId != null))
                {
                    strRestun = ProgramId;
                }
                return strRestun;
            }
        }


        /// <summary>
        /// Gets the name of the client machine.
        /// </summary>
        /// <value>
        /// The name of the client machine.
        /// </value>
        public string ClientMachineName
        {
            get
            {
                string strRestun = "";
                if ((mchineName != null))
                {
                    strRestun = mchineName;
                }
                return strRestun;
            }
        }


        /// <summary>
        /// Gets the client ip address.
        /// </summary>
        /// <value>
        /// The client ip address.
        /// </value>
        public string ClientIpAddress
        {
            get
            {
                string strRestun = "";
                if ((ipAddress != null))
                {
                    strRestun = ipAddress;
                }
                return strRestun;
            }
        }



        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public string WindowsUserID
        {
            get { return winUserID; }
            set { winUserID = value; }
        }


        /// <summary>
        /// Gets the domain.
        /// </summary>
        /// <value>
        /// The domain.
        /// </value>
        public string Domain
        {
            get { return domain; }
        }


        /// <summary>
        /// Gets the login identifier.
        /// </summary>
        /// <value>
        /// The login identifier.
        /// </value>
        public string LoginID
        {
            get { return loginID; }
        }


        /// <summary>
        /// Gets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName
        {
            get { return username; }
        }


        /// <summary>
        /// Gets or sets the role.
        /// </summary>
        /// <value>
        /// The role.
        /// </value>
        public string Role
        {
            get { return role; }
            set
            {
                role = value;
            }
        }


        
        /// <summary>
        /// Gets or sets the user identifier numeric.
        /// </summary>
        /// <value>
        /// The user identifier numeric.
        /// </value>
        public int UserIDNumeric
        {
            get { return Convert.ToInt16(useridNumeric); }
            set { useridNumeric = value.ToString(); }
        }
        

        #endregion

        #region IPrincipal Members 

        /// <summary>
        /// Gets the type of authentication used.
        /// </summary>
        public string AuthenticationType
        {
            //Return Me.AuthenticationType
            get { return "Custom Authentication"; }
        }


        /// <summary>
        /// Gets a value that indicates whether the user has been authenticated.
        /// </summary>
        public bool IsAuthenticated
        {
            get { return true; }
        }


        /// <summary>
        /// Gets the name of the current user.
        /// </summary>
        public string Name
        {
            //   Domain + UserName
            get { return name; }
        }



        #endregion

        #region  Methods 

        /// <summary>
        /// Gets the user preferences.
        /// </summary>
        /// <param name="userPreferences">The user preferences.</param>
       // public void GetUserPreferences(DataTable userPreferences)
         public void GetUserPreferences(string userPreferences)
        {
            string []strPreferences = userPreferences.Split('|');

            //if (strPreferences.Length > 0)
            //{
              
            //        themeName = Convert.ToString(strPreferences[0]);
            //        language = Convert.ToString(strPreferences[1]);
            //        dateFormat = Convert.ToString(strPreferences[2]);
            //        columnEditingFormat = Convert.ToString(strPreferences[3]);
            //        attribute1 = Convert.ToString(strPreferences[4]);
            //        attribute2 = Convert.ToString(strPreferences[5]);
            //        attribute3 = Convert.ToString(strPreferences[6]);
            //        attribute4 = Convert.ToString(strPreferences[7]);
            //        attribute5 = Convert.ToString(strPreferences[8]);
            //        attribute5 = Convert.ToString(strPreferences[9]);
                    
                
            //}
        }

        #endregion


    }

}
