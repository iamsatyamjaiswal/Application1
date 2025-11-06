/*-----------------------------------------------------------------
File Name       :  AllExceptions.cs
Created By      :  Naveen 
Created on      :  2017-April-14
Revision History:  
------------------------------------------------------------------*/

using System;

namespace BoomiWebUI.Infrastructure.Framework
{
   public class AllExceptions
    {
        #region  InvalidConfigurationException Class 

        public class CannotResetVariableException : Exception
        {
            #region Constructor
            
            /// <summary>
            /// Initializes a new instance of the <see cref="CannotResetVariableException"/> class.
            /// </summary>
            /// <param name="parameter">The parameter.</param>
            public CannotResetVariableException(string parameter) : base(parameter)
            {
            }

            #endregion
        }

        public class InvalidConfigurationException : Exception
        {
            #region Constructor
            /// <summary>
            /// Initializes a new instance of the <see cref="InvalidConfigurationException"/> class.
            /// </summary>
            /// <param name="parameter">The parameter.</param>
            public InvalidConfigurationException(string parameter) : base("Invalid Configuration Parameter: " + parameter)
            {
            }

            #endregion
        }

        #endregion

        #region  InvalidResourceException Class 

        public class InvalidResourceException : Exception
        {
            #region Constructor
            /// <summary>
            /// Initializes a new instance of the <see cref="InvalidResourceException"/> class.
            /// </summary>
            /// <param name="id">The identifier.</param>
            public InvalidResourceException(string id) : base("Invalid Resource ID: " + id)
            {
            }

            #endregion
        }

        #endregion

        #region  InvalidMessageException Class 

        public class InvalidMessageException : Exception
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="InvalidMessageException"/> class.
            /// </summary>
            /// <param name="messageCode">The message code.</param>
            public InvalidMessageException(string messageCode) : base("Invalid Message Code: " + messageCode)
            {
            }
        }

        #endregion

        #region  AnonymousRequestNotSupportedException Class 

        public class AnonymousRequestNotSupportedException : Exception
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="AnonymousRequestNotSupportedException"/> class.
            /// </summary>
            public AnonymousRequestNotSupportedException() : base("Anonymous request is not supported by the Application ")
            {
            }
        }

        #endregion

        #region  ConfigurationParameterValuesConflictException Class 

        public class ConfigurationParameterValuesConflictException : Exception
        {
            #region Constructor

            /// <summary>
            /// Initializes a new instance of the <see cref="ConfigurationParameterValuesConflictException"/> class.
            /// </summary>
            /// <param name="Parameter0">The parameter0.</param>
            /// <param name="Parameter1">The parameter1.</param>
            public ConfigurationParameterValuesConflictException(string Parameter0, string Parameter1) : base(string.Format("Conflict in setting the parameter values in FW.Config file: '{0}' / '(1}' ", Parameter0, Parameter1))
            {
            }

            /// <summary>
            /// Initializes a new instance of the <see cref="ConfigurationParameterValuesConflictException"/> class.
            /// </summary>
            /// <param name="Parameter0">The parameter0.</param>
            /// <param name="Parameter1">The parameter1.</param>
            /// <param name="Parameter2">The parameter2.</param>
            public ConfigurationParameterValuesConflictException(string Parameter0, string Parameter1, string Parameter2) : base(string.Format("Conflict in setting the parameter values in FW.Config file: '{0}' / '{1}' / '{2}' ", Parameter0, Parameter1, Parameter2))
            {
            }

            #endregion
        }

        #endregion
    }
}

namespace IGHS.FW.Web.UI
{

    #region  PropertyValueNotSetException Class 

    public class PropertyValueNotSetException : Exception
    {
        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="PropertyValueNotSetException"/> class.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="instanceName">Name of the instance.</param>
        public PropertyValueNotSetException(string propertyName, string instanceName) : base(string.Format("Value of property '{0}' not set for object '{1}' ", propertyName, instanceName))
        {
        }
        #endregion
    }

    #endregion

    #region  InvalidPropertyValueException Class 

    public class InvalidPropertyValueException : Exception
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="InvalidPropertyValueException"/> class.
        /// </summary>
        /// <param name="propertyName">Name of the property.</param>
        /// <param name="instanceName">Name of the instance.</param>
        public InvalidPropertyValueException(string propertyName, string instanceName) : base(string.Format("Value of property '{0}' is invalid for object '{1}' ", propertyName, instanceName))
        {
        }

        #endregion
    }
    #endregion

    #region  BadSQLQueryException Class 

    public class BadSqlQueryException : Exception
    {
        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="BadSqlQueryException"/> class.
        /// </summary>
        /// <param name="sqlQuery">The SQL query.</param>
        public BadSqlQueryException(string sqlQuery) : base(string.Format("BadSqlQuery: {0}", sqlQuery))
        {
        }
        #endregion
    }

    #endregion

}
