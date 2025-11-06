using System;
using System.DirectoryServices;


namespace BoomiWebUI.Infrastructure.Security
{
    public class LdapAuthentication
    {
        #region  Private Members 

        private string path;
        private string filterAttribute;
        private string domainAndUserName;

        #endregion



        #region   Properties 

        /// <summary>
        /// Gets the domain path.
        /// </summary>
        /// <value>
        /// The domain path.
        /// </value>
        public string DomainPath
        {
            get { return path; }
        }


        /// <summary>
        /// Gets the filter attribute.
        /// </summary>
        /// <value>
        /// The filter attribute.
        /// </value>
        public string FilterAttribute
        {
            get { return filterAttribute; }
        }


        /// <summary>
        /// Gets the name of the domain and user.
        /// </summary>
        /// <value>
        /// The name of the domain and user.
        /// </value>
        public string DomainAndUserName
        {
            get { return domainAndUserName; }
        }

        #endregion

        #region   Methods 


        /// <summary>
        /// Determines whether the specified domain is authenticated.
        /// </summary>
        /// <param name="domain">The domain.</param>
        /// <param name="userName">The username.</param>
        /// <param name="pwd">The password.</param>
        /// <param name="_servername">The servername.</param>
        /// <returns></returns>
        public AuthenticatedObjects IsAuthenticated(string domain, string userName, string pwd, string serverName)
        {
            AuthenticatedObjects objAuthenticate = new AuthenticatedObjects();
            DirectoryEntry entry = default(DirectoryEntry);
            object obj = null;
            DirectorySearcher search = default(DirectorySearcher);
            SearchResult result = default(SearchResult);

            domainAndUserName = domain + "\\" + userName;
            entry = new DirectoryEntry("LDAP://" + serverName, domainAndUserName, pwd);
            //entry = New DirectoryEntry(_servername, _domainAndUsername, pwd)

            try
            {
                //Bind to the native AdsObject to force authentication.		
                if (entry != null)
                {
                    obj = entry.NativeObject;
                    search = new DirectorySearcher(entry);
                    search.Filter = "(SAMAccountName=" + userName + ")";
                    search.PropertiesToLoad.Add("cn");
                    result = search.FindOne();

                    if (result == null)
                    {
                        objAuthenticate.IsAuthenticated = false;
                        objAuthenticate.Message = "";
                        return objAuthenticate;
                    }

                    //Update the new path to the user in the directory.
                    path = result.Path;
                    filterAttribute = Convert.ToString(result.Properties["cn"][0]);
                }
                else
                {
                    objAuthenticate.IsAuthenticated = false;
                    objAuthenticate.Message = "";
                    objAuthenticate.ErrorCode = "Error.Login.WindowUserNotExist";  // Windows user name not exists
                    return objAuthenticate;
                }
            }
            //catch exceptions(timeout, bad username or password
            catch (System.Runtime.InteropServices.COMException exception)
            {
                exception.ErrorCode.ToString();
                objAuthenticate.IsAuthenticated = false;
                objAuthenticate.Message = "";
                objAuthenticate.ErrorCode = "Error.Login.WindowWrongCredential";  // Windows user name not exists
                return objAuthenticate;
            }
            catch (Exception ex)
            {
                objAuthenticate.IsAuthenticated = false;
                objAuthenticate.Message = "";
                return objAuthenticate;
            }
            objAuthenticate.IsAuthenticated = true;
            objAuthenticate.Message = "";
            return objAuthenticate;
        }


        public class AuthenticatedObjects
        {
            /// <summary>
            /// Gets or sets a value indicating whether this instance is authenticated.
            /// </summary>
            /// <value>
            ///   <c>true</c> if this instance is authenticated; otherwise, <c>false</c>.
            /// </value>
            public bool IsAuthenticated { get; set; }

            /// <summary>
            /// Gets or sets the message.
            /// </summary>
            /// <value>
            /// The message.
            /// </value>
            public string Message { get; set; }


            /// <summary>
            /// Gets or sets the error code.
            /// </summary>
            /// <value>
            /// The error code.
            /// </value>
            public string ErrorCode { get; set; }
        }

        #endregion


    }
}
