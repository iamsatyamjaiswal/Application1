using BoomiWebUI.Infrastructure.Common;
using BoomiWebUI.Models;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.BusinessLogics
{
    public interface IPassThroughBusinessLogic
    {
        PassThrough GetDetailsByKey(string key);
         string EnableDisableData(string key, string actionflag);
        string SavePassThroughData(PassThrough Model);

    }
    public class PassThroughBusinessLogic : IPassThroughBusinessLogic
    {
        public PassThrough GetDetailsByKey(string key)
        {
            PassThrough model = new PassThrough();
            try
            {

                using (OracleConnection conn = new OracleConnection(CommonFunction.GetOracleConnectionString()))
                {
                    conn.Open();
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;

                    string sSQLQuery = "";

                    sSQLQuery = "SELECT ri.key key_IN,ri.SOURCE_SYSTEM SOURCE_SYSTEM_IN,ri.SOURCE_APPLICATION SOURCE_APPLICATION_IN,ri.DESTINATION_SYSTEM DESTINATION_SYSTEM_IN,"
                 + "ri.TRANSACTION_PATTERN TRANSACTION_PATTERN_IN, ri.SYNC SYNC_IN, ri.EAI_DIRECTORY_PREFIX EAI_DIRECTORY_PREFIX_IN, ri.MESSAGE_DESTINATIONS MESSAGE_DESTINATIONS_IN,"
                    + "ri.MESSAGE_SELECTOR_NAMES MESSAGE_SELECTOR_NAMES_IN, ri.MESSAGE_SELECTOR_VALUES MESSAGE_SELECTOR_VALUES_IN, ri.CORRELATION_ID CORRELATION_ID_IN,"
                     + " clc.CHANNEL_TYPE CLC_CHANNEL_TYPE,"
                     + " ms.FTP_TYPE MS_FTP_TYPE, ms.HOSTNAME MS_HOSTNAME, ms.PORT MS_PORT, ms.USERNAME MS_USERNAME, ms.PASSWORD MS_PASSWORD,"
                     + "	 ms.DIRECTORY_LISTING_STYLE MS_DIRECTORY_LISTING_STYLE,"
                         + " ms.FILE_MODE MS_FILE_MODE, ms.SOURCE_PRE_DIRECTORY_NAME MS_SOURCE_PRE_DIRECTORY_NAME, ms.SOURCE_PRE_FILENAME MS_SOURCE_PRE_FILENAME,"
                         + "   ms.FILE_NAME_USAGE_GUIDE MS_FILE_NAME_USAGE_GUIDE,"
                         + "   ms.ACTIVE_OR_PASSIVE MS_ACTIVE_OR_PASSIVE, ms.SOURCE_POST_ACTION_TYPE MS_SOURCE_POST_ACTION_TYPE,"
                         + "	ms.SOURCE_POST_DIRECTORY_NAME MS_SOURCE_POST_DIRECTORY_NAME, ms.SOURCE_POST_FILENAME MS_SOURCE_POST_FILENAME,"
                             + " msp.FTP_TYPE MSP_FTP_TYPE, msp.HOSTNAME MSP_HOSTNAME, msp.PORT MSP_PORT, msp.USERNAME MSP_USERNAME, msp.PASSWORD MSP_PASSWORD,"
                             + "	 msp.DIRECTORY_LISTING_STYLE MSP_DIRECTORY_LISTING_STYLE, msp.FILE_MODE MSP_FILE_MODE,"
                                 + "  msp.SOURCE_PRE_DIRECTORY_NAME MSP_SOURCE_PRE_DIRECTORY_NAME, msp.SOURCE_PRE_FILENAME MSP_SOURCE_PRE_FILENAME,"
                                 + "   msp.FILE_NAME_USAGE_GUIDE MSP_FILE_NAME_USAGE_GUIDE, msp.ACTIVE_OR_PASSIVE MSP_ACTIVE_OR_PASSIVE,"
                                 + "	msp.SOURCE_POST_ACTION_TYPE MSP_SOURCE_POST_ACTION_TYPE, msp.SOURCE_POST_DIRECTORY_NAME MSP_SOURCE_POST_DIRECTORY_NAME,"
                                 + "	 msp.SOURCE_POST_FILENAME MSP_SOURCE_POST_FILENAME, msp.IGNORE_PATTERN_NOT_FOUND MSP_IGNORE_PATTERN_NOT_FOUND,"
                                 + "	  msp.FORCE_POST_ACTION MSP_FORCE_POST_ACTION, msp.CORRELATED_FILE MSP_CORRELATED_FILE,"
                                     + "   msp.UNIQUE_MATCHED_FILE MSP_UNIQUE_MATCHED_FILE,"
                                     + "   msp.SOURCE_PRE_FILENAME_IS_PATTERN MSP_SRC_PRE_FILEPATTERN,"
                                     + "   msp.SOURCE_PRE_DIRECTORY_ISPATTERN MSP_SRC_PRE_DIR_PATTERN,"
                                     + "   mdest.HOSTNAME MDEST_HOSTNAME, mdest.FTP_TYPE MDEST_FTP_TYPE, mdest.PORT MDEST_PORT,"
                                     + "	mdest.USERNAME MDEST_USERNAME, mdest.PASSWORD MDEST_PASSWORD, mdest.DIRECTORY_LISTING_STYLE MDEST_DIRECTORY_LISTING_STYLE,"
                                     + "	mdest.FILE_MODE MDEST_FILE_MODE, mdest.DEST_PRE_DIRECTORY_NAME MDEST_DEST_PRE_DIRECTORY_NAME,"
                                     + "	 mdest.DEST_PRE_FILENAME MDEST_DEST_PRE_FILENAME, mdest.FILE_NAME_USAGE_GUIDE MDEST_FILE_NAME_USAGE_GUIDE,"
                                     + "	 mdest.ACTIVE_OR_PASSIVE MDEST_ACTIVE_OR_PASSIVE, mdest.DEST_POST_ACTION_TYPE MDEST_DEST_POST_ACTION_TYPE,"
                                     + "	  mdest.DEST_POST_DIRECTORY_NAME MDEST_DEST_POST_DIRECTORY_NAME, mdest.DEST_POST_FILENAME MDEST_DEST_POST_FILENAME,"
                                     + "	   mdest.DEST_SEND_COMMAND_NAME MD_DEST_SEND_COMMAND_NAME,"
                                     + "	   mdest.DEST_SEND_COMMAND_ARGUMENTS MD_DEST_SEND_COMMAND_ARGUMENTS, mdest.EAI_FILE_ARCHIVE_ENABLE MD_EAI_FILE_ARCHIVE_ENABLE,"
                                     + "	   mdest.is_dest_location_append mdest_is_dest_loc_apd,"

                                          + "  ceg.LOG_EMAIL_TO CEG_LOG_EMAIL_TO, ceg.alert_email_to CEG_alert_email_to,"
                                         + "	ceg.warn_email_to CEG_warn_email_to, ceg.interface_email_to CEG_interface_email_to, ceg.interface_email_name CEG_interface_email_name,"
                                         + "	  ceg.interface_email_enable CEG_interface_email_enable,"
                                         + "	  ceg.cmsf_support_email_level CEG_cmsf_support_email_level,"
                                         + "	  es.ENABLED ES_ENABLED, es.IDENTIFIER ES_IDENTIFIER, es.MINUTE ES_MINUTE, es.HOUR ES_HOUR, es.DAY_OF_MONTH ES_DAY_OF_MONTH, es.MONTH ES_MONTH, es.WEEKDAY ES_WEEKDAY,"
                                             + "		es.MESSAGE_DESTINATION ES_MESSAGE_DESTINATION, es.MESSAGE_SELECTOR_NAME ES_MESSAGE_SELECTOR_NAME,"
                                                 + "	 es.MESSAGE_SELECTOR_VALUE ES_MESSAGE_SELECTOR_VALUE,"
                                                 + "	 mDrop.DROPZONE_DIRECTORY_PREFIX MD_DROPZONE_DIRECTORY_PREFIX,"
                                                 + "	 mDrop.DROPZONE_FILENAME MD_DROPZONE_FILENAME, mDrop.DROPZONE_FILENAME_IS_PATTERN MD_dropzoneFilenameIsPattern,"
                                                 + "	  mDrop.ENABLED MD_ENABLED, mDrop.WHICH_DROPZONE MD_WHICH_DROPZONE,"
                                                 + "	   mDrop.MULTIPLE_PUBLISH_TO_JMS MD_MULTIPLE_PUBLISH_TO_JMS    FROM EAIJCAPS01.ROUTING_INFO ri"
                 + " FULL OUTER JOIN eaijcaps01.mft_source_pattern msp ON ri.key = msp.key"
                 + " FULL OUTER JOIN eaijcaps01.eai_scheduler es ON ri.key = es.key"
                 + " FULL OUTER JOIN eaijcaps01.mft_dropzone mDrop ON ri.key = mDrop.key"
                 + " FULL OUTER JOIN eaijcaps01.mft_destination mdest ON ri.key = mdest.key"
                 + " FULL OUTER JOIN eaijcaps01.mft_source ms ON ri.key = ms.key"
                 + " FULL OUTER JOIN EAICMSF01.CMSFCONF_LOGGING_CHANNEL clc ON ri.key = clc.key"
                 + " FULL OUTER JOIN EAICMSF01.CMSFCONF_EMAIL_GROUP ceg ON ri.key = ceg.key   where ri.key = '" + key + "' ";
                    cmd.CommandText = sSQLQuery;
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet myDS = new DataSet();
                    da.Fill(myDS);
                    string cnt = myDS.Tables.Count.ToString();
                    DataTable Dt = myDS.Tables[0];
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        model.InterfaceName = Convert.ToString(Dt.Rows[0]["key_IN"]);
                        model.SourceSystem = Convert.ToString(Dt.Rows[0]["SOURCE_SYSTEM_IN"]);
                        model.SourceApplication = Convert.ToString(Dt.Rows[0]["SOURCE_APPLICATION_IN"]);
                        model.TargetSystem = Convert.ToString(Dt.Rows[0]["DESTINATION_SYSTEM_IN"]);
                        model.TransactionPattern = Convert.ToString(Dt.Rows[0]["TRANSACTION_PATTERN_IN"]);
                        model.Sync = Convert.ToString(Dt.Rows[0]["SYNC_IN"]);
                        model.EAIDirectoryPrefix = Convert.ToString(Dt.Rows[0]["EAI_DIRECTORY_PREFIX_IN"]);
                        model.TransferPattern = Convert.ToString(Dt.Rows[0]["MESSAGE_DESTINATIONS_IN"]);

                        model.MessageSelecterNames = Convert.ToString(Dt.Rows[0]["MESSAGE_SELECTOR_NAMES_IN"]);
                        model.MessageSelecterValues = Convert.ToString(Dt.Rows[0]["MESSAGE_SELECTOR_VALUES_IN"]);
                        model.CorrectionID = Convert.ToString(Dt.Rows[0]["CORRELATION_ID_IN"]);
                        model.SourceFtpType = Convert.ToString(Dt.Rows[0]["MS_FTP_TYPE"]);
                        model.SourceHostName = Convert.ToString(Dt.Rows[0]["MS_HOSTNAME"]);
                        model.SourcePort = Convert.ToString(Dt.Rows[0]["MS_PORT"]);
                        model.SourceUserName = Convert.ToString(Dt.Rows[0]["MS_USERNAME"]);
                        model.SourcePassword = Convert.ToString(Dt.Rows[0]["MS_PASSWORD"]);
                        model.SourceOperatingSystem = Convert.ToString(Dt.Rows[0]["MS_DIRECTORY_LISTING_STYLE"]);

                        model.SourceFileMode = Convert.ToString(Dt.Rows[0]["MS_FILE_MODE"]);
                        model.SourceInputLocation = Convert.ToString(Dt.Rows[0]["MS_SOURCE_PRE_DIRECTORY_NAME"]);
                        model.SourceFileName = Convert.ToString(Dt.Rows[0]["MS_SOURCE_PRE_FILENAME"]);
                        model.FileNameUsage = Convert.ToString(Dt.Rows[0]["MS_FILE_NAME_USAGE_GUIDE"]);
                        model.FileNameUsageGuide = Convert.ToString(Dt.Rows[0]["MS_FILE_NAME_USAGE_GUIDE"]);

                        model.ActivePassive = Convert.ToString(Dt.Rows[0]["MS_ACTIVE_OR_PASSIVE"]);
                        model.SourcePostActionType = Convert.ToString(Dt.Rows[0]["MS_SOURCE_POST_ACTION_TYPE"]);
                        model.SourceArchiveLocation = Convert.ToString(Dt.Rows[0]["MS_SOURCE_POST_DIRECTORY_NAME"]);
                        model.SourcePostFileName = Convert.ToString(Dt.Rows[0]["MS_SOURCE_POST_FILENAME"]);

                        model.ChannleType = Convert.ToString(Dt.Rows[0]["CLC_CHANNEL_TYPE"]);
                        model.AlertIfFileNotFound = Convert.ToString(Dt.Rows[0]["MSP_IGNORE_PATTERN_NOT_FOUND"]);
                        //= Convert.ToString(Dt.Rows[0]["MSP_FORCE_POST_ACTION"]);
                        model.correlatedFile = Convert.ToString(Dt.Rows[0]["MSP_CORRELATED_FILE"]);
                        model.UniqueMatchFile = Convert.ToString(Dt.Rows[0]["MSP_UNIQUE_MATCHED_FILE"]);
                        model.ExactFilename = Convert.ToString(Dt.Rows[0]["MSP_SRC_PRE_FILEPATTERN"]);
                        model.Search_SubDirectory = Convert.ToString(Dt.Rows[0]["MSP_SRC_PRE_DIR_PATTERN"]);

                        model.TargetHostName = Convert.ToString(Dt.Rows[0]["MDEST_HOSTNAME"]);
                        model.TargetFtpType = Convert.ToString(Dt.Rows[0]["MDEST_FTP_TYPE"]);
                        model.TargetPort = Convert.ToString(Dt.Rows[0]["MDEST_PORT"]);
                        model.TargetUserName = Convert.ToString(Dt.Rows[0]["MDEST_USERNAME"]);
                        model.TargetPassword = Convert.ToString(Dt.Rows[0]["MDEST_PASSWORD"]);

                        model.TargetOperatingSystem = Convert.ToString(Dt.Rows[0]["MDEST_DIRECTORY_LISTING_STYLE"]);
                        model.TargetFileMode = Convert.ToString(Dt.Rows[0]["MDEST_FILE_MODE"]);
                        model.TargetOutputLocation = Convert.ToString(Dt.Rows[0]["MDEST_DEST_PRE_DIRECTORY_NAME"]);
                        model.TargetFileName = Convert.ToString(Dt.Rows[0]["MDEST_DEST_PRE_FILENAME"]);

                        model.TargetFilenameGuide = Convert.ToString(Dt.Rows[0]["MDEST_FILE_NAME_USAGE_GUIDE"]);
                        model.TargetActviePassive = Convert.ToString(Dt.Rows[0]["MDEST_ACTIVE_OR_PASSIVE"]);

                        model.TargetPostActionType = Convert.ToString(Dt.Rows[0]["MDEST_DEST_POST_ACTION_TYPE"]);
                        //Convert.ToString(Dt.Rows[0]["MDEST_DEST_POST_DIRECTORY_NAME"]);
                        //Convert.ToString(Dt.Rows[0]["MDEST_DEST_POST_FILENAME"]);

                        //Convert.ToString(Dt.Rows[0]["MD_DEST_SEND_COMMAND_NAME"]);

                        //Convert.ToString(Dt.Rows[0]["MD_DEST_SEND_COMMAND_ARGUMENTS"]);
                        //Convert.ToString(Dt.Rows[0]["MD_EAI_FILE_ARCHIVE_ENABLE"]);
                        model.LogEmailTo = Convert.ToString(Dt.Rows[0]["CEG_LOG_EMAIL_TO"]);
                        model.AlertEmailTo = Convert.ToString(Dt.Rows[0]["CEG_alert_email_to"]);
                        model.WarnEmailTo = Convert.ToString(Dt.Rows[0]["CEG_warn_email_to"]);
                        model.InterfaceEmailTo = Convert.ToString(Dt.Rows[0]["CEG_interface_email_to"]);
                        model.InterfaceEmailName = Convert.ToString(Dt.Rows[0]["CEG_interface_email_name"]);
                        model.InterfaceMailEnable = Convert.ToString(Dt.Rows[0]["CEG_interface_email_enable"]);

                        model.CMSFSupportEmailLevel = Convert.ToString(Dt.Rows[0]["CEG_cmsf_support_email_level"]);
                        //model.SchedulerEnabled =  Convert.ToString(Dt.Rows[0]["ES_ENABLED"]);
                        model.SchedulerEnabled = string.IsNullOrEmpty(Dt.Rows[0]["ES_ENABLED"].ToString()) ? "N" : Dt.Rows[0]["ES_ENABLED"].ToString();
                        model.Identifier = Convert.ToString(Dt.Rows[0]["ES_IDENTIFIER"]);
                        model.Minute = Convert.ToString(Dt.Rows[0]["ES_MINUTE"]);
                        model.Hour = Convert.ToString(Dt.Rows[0]["ES_HOUR"]);
                        model.DayofMonth = Convert.ToString(Dt.Rows[0]["ES_DAY_OF_MONTH"]);
                        model.Month = Convert.ToString(Dt.Rows[0]["ES_MONTH"]);
                        model.Weekday = Convert.ToString(Dt.Rows[0]["ES_WEEKDAY"]);

                        model.MessageTarget = Convert.ToString(Dt.Rows[0]["ES_MESSAGE_DESTINATION"]);
                        model.MessageSelectorValue = Convert.ToString(Dt.Rows[0]["ES_MESSAGE_SELECTOR_VALUE"]);
                        model.MessageSelecterName = Convert.ToString(Dt.Rows[0]["ES_MESSAGE_SELECTOR_NAME"]);


                        model.JCAPSServerEnabled = Convert.ToString(Dt.Rows[0]["MD_ENABLED"]);
                        model.DropzoneDirectory = Convert.ToString(Dt.Rows[0]["MD_DROPZONE_DIRECTORY_PREFIX"]);
                        model.DropzoneFilename = Convert.ToString(Dt.Rows[0]["MD_DROPZONE_FILENAME"]);
                        model.FilenamePattern = Convert.ToString(Dt.Rows[0]["MD_dropzoneFilenameIsPattern"]);
                        model.Which_Dropzone = Convert.ToString(Dt.Rows[0]["MD_WHICH_DROPZONE"]);
                        model.MultiplePublishJMS = Convert.ToString(Dt.Rows[0]["MD_MULTIPLE_PUBLISH_TO_JMS"]);
                    }

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return model;
        }

        public string EnableDisableData(string key, string actionflag)
        {
            string message = "";
            try
            {
                using (OracleConnection conn = new OracleConnection(CommonFunction.GetOracleConnectionString()))
                {
                    
                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = "PR_ENABLE_DISABLE";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("key_IN", OracleDbType.Varchar2).Value = key;
                    cmd.Parameters.Add("SUCCESS_CODE", OracleDbType.Int32, ParameterDirection.InputOutput);
                    cmd.Parameters.Add("ACTION_FLAG", OracleDbType.Varchar2).Value = actionflag;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    string res= cmd.Parameters["SUCCESS_CODE"].Value.ToString();
                    if (res == "0" && actionflag== "ENABLE")
                    {
                        message = "Enable successfully. ";
                    }
                    else if (res == "0" && actionflag == "DISABLE")
                    {
                        message = "Disable successfully. ";
                    }
                    else
                    {
                        message = "Error occured ,please contact admin. ";
                    }

                }
            }

            catch (Exception ex)
            {

                throw ex;
            }
            return message;
        }

        public string SavePassThroughData(PassThrough Model)
        {
            string message = "";
            try
            {
                using (OracleConnection conn = new OracleConnection(CommonFunction.GetOracleConnectionString()))
                {

                    OracleCommand cmd = new OracleCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = "PR_TEST";
                    cmd.CommandType = CommandType.StoredProcedure;
                    //1
                    cmd.Parameters.Add("key_IN", OracleDbType.Varchar2).Value = Model.InterfaceName;
                    cmd.Parameters.Add("SOURCE_SYSTEM_IN", OracleDbType.Varchar2).Value = Model.SourceSystem;
                    cmd.Parameters.Add("SOURCE_APPLICATION_IN", OracleDbType.Varchar2).Value = Model.SourceApplication;
                    cmd.Parameters.Add("DESTINATION_SYSTEM_IN", OracleDbType.Varchar2).Value = Model.TargetSystem;
                    cmd.Parameters.Add("TRANSACTION_PATTERN_IN  ", OracleDbType.Varchar2).Value = Model.TransactionPattern;
                    cmd.Parameters.Add("SYNC_IN", OracleDbType.Varchar2).Value = Model.Sync;
                    cmd.Parameters.Add("EAI_DIRECTORY_PREFIX_IN", OracleDbType.Varchar2).Value = Model.EAIDirectoryPrefix;
                    cmd.Parameters.Add("MESSAGE_DESTINATIONS_IN", OracleDbType.Varchar2).Value = Model.MessageTarget;
                    cmd.Parameters.Add("MESSAGE_SELECTOR_NAMES_IN", OracleDbType.Varchar2).Value = Model.MessageSelecterNames;
                    cmd.Parameters.Add("MESSAGE_SELECTOR_VALUES_IN", OracleDbType.Varchar2).Value = Model.MessageSelecterValues;
                    cmd.Parameters.Add("CORRELATION_ID_IN  ", OracleDbType.Varchar2).Value = Model.CorrectionID;
                    //2
                    cmd.Parameters.Add("MS_FTP_TYPE_IN", OracleDbType.Varchar2).Value = Model.SourceFtpType;
                    cmd.Parameters.Add("MS_HOSTNAME_IN", OracleDbType.Varchar2).Value = Model.SourceHostName;
                    cmd.Parameters.Add("MS_PORT_IN", OracleDbType.Varchar2).Value = Model.SourcePort;
                    cmd.Parameters.Add("MS_USERNAME_IN", OracleDbType.Varchar2).Value = Model.SourceUserName;
                    cmd.Parameters.Add("MS_PASSWORD_IN ", OracleDbType.Varchar2).Value = Model.SourcePassword;
                    cmd.Parameters.Add("MS_DIRECTORY_LISTING_STYLE_IN", OracleDbType.Varchar2).Value = Model.SourceOperatingSystem;
                    cmd.Parameters.Add("MS_FILE_MODE_IN", OracleDbType.Varchar2).Value = Model.SourceFileMode;

                    cmd.Parameters.Add("MS_SRC_PRE_DIR_NAME_IN", OracleDbType.Varchar2).Value = Model.SourceInputLocation;
                    cmd.Parameters.Add("MS_SOURCE_PRE_FILENAME_IN", OracleDbType.Varchar2).Value = Model.SourceFileName;
                    cmd.Parameters.Add("MS_FILE_NAME_USAGE_GUIDE_IN", OracleDbType.Varchar2).Value = Model.FileNameUsage;
                    cmd.Parameters.Add("MS_ACTIVE_OR_PASSIVE_IN  ", OracleDbType.Varchar2).Value = Model.ActivePassive;
                    cmd.Parameters.Add("MS_SOURCE_POST_ACTION_TYPE_IN", OracleDbType.Varchar2).Value = Model.SourcePostActionType;
                    cmd.Parameters.Add("MS_SRC_POST_DIR_NAME_IN", OracleDbType.Varchar2).Value = Model.SourceArchiveLocation;
                    cmd.Parameters.Add("MS_SOURCE_POST_FILENAME_IN  ", OracleDbType.Varchar2).Value = Model.SourcePostFileName;

                    //3

                    cmd.Parameters.Add("MDEST_HOSTNAME_IN", OracleDbType.Varchar2).Value = Model.TargetHostName;
                    cmd.Parameters.Add("MDEST_FTP_TYPE_IN", OracleDbType.Varchar2).Value = Model.TargetFtpType;
                    cmd.Parameters.Add("MDEST_PORT_IN", OracleDbType.Varchar2).Value = Model.TargetPort;
                    cmd.Parameters.Add("MDEST_USERNAME_IN", OracleDbType.Varchar2).Value = Model.TargetUserName;
                    cmd.Parameters.Add("MDEST_PASSWORD_IN ", OracleDbType.Varchar2).Value = Model.TargetPassword;
                    cmd.Parameters.Add("MDEST_DIR_LISTING_STYLE_IN", OracleDbType.Varchar2).Value = Model.TargetOperatingSystem;
                    cmd.Parameters.Add("MDEST_FILE_MODE_IN", OracleDbType.Varchar2).Value = Model.TargetFileMode;

                    cmd.Parameters.Add("MDEST_PRE_DIR_NAME_IN", OracleDbType.Varchar2).Value = Model.TargetOutputLocation;
                    cmd.Parameters.Add("MDEST_DEST_PRE_FILENAME_IN", OracleDbType.Varchar2).Value = Model.TargetFileName;
                    cmd.Parameters.Add("MDEST_FILE_NAME_GUIDE_IN", OracleDbType.Varchar2).Value = Model.TargetFilenameGuide;
                    cmd.Parameters.Add("MDEST_ACTIVE_OR_PASSIVE_IN  ", OracleDbType.Varchar2).Value = Model.TargetActviePassive;
                    cmd.Parameters.Add("MDEST_POST_ACTION_TYPE_IN", OracleDbType.Varchar2).Value = Model.TargetPostActionType;

                    // NOT IN USE
                    cmd.Parameters.Add("MDEST_DEST_POST_DIR_NAME_IN", OracleDbType.Varchar2).Value = Model.MDEST_DEST_POST_DIR_NAME_IN;
                    cmd.Parameters.Add("MDEST_DEST_POST_FILENAME_IN  ", OracleDbType.Varchar2).Value = Model.MDEST_DEST_POST_FILENAME_IN;
                    cmd.Parameters.Add("MDEST_DEST_SEND_CMD_NAME_IN", OracleDbType.Varchar2).Value = Model.MDEST_DEST_SEND_CMD_NAME_IN;
                    cmd.Parameters.Add("MDEST_DEST_SEND_CMD_ARGS_IN", OracleDbType.Varchar2).Value = Model.MDEST_DEST_SEND_CMD_ARGS_IN;
                    cmd.Parameters.Add("MDEST_EAI_FILE_ARCH_EBL_IN  ", OracleDbType.Varchar2).Value = Model.MDEST_EAI_FILE_ARCH_EBL_IN;
                    //

                    //4
                    cmd.Parameters.Add("MSP_FTP_TYPE_IN", OracleDbType.Varchar2).Value = Model.SourceFtpType;
                    cmd.Parameters.Add("MSP_HOSTNAME_IN", OracleDbType.Varchar2).Value = Model.SourceHostName;
                    cmd.Parameters.Add("MSP_PORT_IN", OracleDbType.Varchar2).Value = Model.SourcePort;
                    cmd.Parameters.Add("MSP_USERNAME_IN", OracleDbType.Varchar2).Value = Model.SourceUserName;
                    cmd.Parameters.Add("MSP_PASSWORD_IN ", OracleDbType.Varchar2).Value = Model.SourcePassword;
                    cmd.Parameters.Add("MSP_DIR_LIST_STYLE_IN", OracleDbType.Varchar2).Value = Model.SourceOperatingSystem;
                    cmd.Parameters.Add("MSP_FILE_MODE_IN", OracleDbType.Varchar2).Value = Model.SourceFileMode;

                    cmd.Parameters.Add("MSP_SRC_PRE_DIR_NAME_IN", OracleDbType.Varchar2).Value = Model.SourceInputLocation;
                    cmd.Parameters.Add("MSP_SRC_PRE_FILENAME_IN", OracleDbType.Varchar2).Value = Model.SourceFileName;
                    cmd.Parameters.Add("MSP_FILE_NAME_USAGE_GUIDE_IN", OracleDbType.Varchar2).Value = Model.FileNameUsage;

                    cmd.Parameters.Add("MSP_ACTIVE_OR_PASSIVE_IN", OracleDbType.Varchar2).Value = Model.ActivePassive;
                    cmd.Parameters.Add("MSP_SRC_POST_ACTION_TYPE_IN", OracleDbType.Varchar2).Value = Model.SourcePostActionType;

                    cmd.Parameters.Add("MSP_SRC_POST_DIR_NAME_IN", OracleDbType.Varchar2).Value = Model.SourceArchiveLocation;
                    cmd.Parameters.Add("MSP_SRC_POST_FILENAME_IN", OracleDbType.Varchar2).Value = Model.SourcePostFileName;
                    cmd.Parameters.Add("MSP_IGN_PAT_NOT_FOUND_IN", OracleDbType.Varchar2).Value = Model.AlertIfFileNotFound;

                    // NOT IN USE
                  cmd.Parameters.Add("MSP_FORCE_POST_ACTION_IN  ", OracleDbType.Varchar2).Value = Model.MSP_FORCE_POST_ACTION_IN;
                    //

                    cmd.Parameters.Add("MSP_CORRELATED_FILE_IN", OracleDbType.Varchar2).Value = Model.correlatedFile;

                    cmd.Parameters.Add("MSP_UNQ_MATCHED_FILE_IN", OracleDbType.Varchar2).Value = Model.UniqueMatchFile;
                    cmd.Parameters.Add("MSP_SRC_PRE_FNAME_PAT_IN", OracleDbType.Varchar2).Value = Model.ExactFilename;
                    cmd.Parameters.Add("MSP_SRC_PRE_DIR_PATTERN_IN", OracleDbType.Varchar2).Value = Model.Search_SubDirectory;


                    //5

                    cmd.Parameters.Add("ES_ENABLED_IN", OracleDbType.Varchar2).Value = Model.SchedulerEnabled;
                    cmd.Parameters.Add("ES_IDENTIFIER_IN", OracleDbType.Varchar2).Value = Model.Identifier;
                    cmd.Parameters.Add("ES_MINUTE_IN", OracleDbType.Varchar2).Value = Model.Minute;
                    cmd.Parameters.Add("ES_HOUR_IN", OracleDbType.Varchar2).Value = Model.Hour;
                    cmd.Parameters.Add("ES_DAY_OF_MONTH_IN", OracleDbType.Varchar2).Value = Model.DayofMonth;
                    cmd.Parameters.Add("ES_MONTH_IN", OracleDbType.Varchar2).Value = Model.Month;
                    cmd.Parameters.Add("ES_WEEKDAY_IN", OracleDbType.Varchar2).Value = Model.Weekday;
                    cmd.Parameters.Add("ES_MESSAGE_DESTINATION_IN", OracleDbType.Varchar2).Value = Model.TransferPattern;
                    cmd.Parameters.Add("ES_MESSAGE_SELECTOR_NAME_IN", OracleDbType.Varchar2).Value = Model.MessageSelecterName;
                    cmd.Parameters.Add("ES_MESSAGE_SELECTOR_VALUE_IN", OracleDbType.Varchar2).Value = Model.MessageSelectorValue;

                    // 6
                    cmd.Parameters.Add("MD_DRPZN_DIR_PREFIX_IN", OracleDbType.Varchar2).Value = Model.DropzoneDirectory;
                    cmd.Parameters.Add("MD_DROPZONE_FILENAME_IN", OracleDbType.Varchar2).Value = Model.DropzoneFilename;
                    cmd.Parameters.Add("MD_DRZN_FILENAME_PAT_IN", OracleDbType.Varchar2).Value = Model.FilenamePattern;
                    cmd.Parameters.Add("MD_ENABLED_IN", OracleDbType.Varchar2).Value = Model.JCAPSServerEnabled;
                    cmd.Parameters.Add("MD_WHICH_DROPZONE_IN", OracleDbType.Varchar2).Value = Model.Which_Dropzone;
                    cmd.Parameters.Add("MD_MULTIPLE_PUBLISH_TO_JMS_IN", OracleDbType.Varchar2).Value = Model.MultiplePublishJMS;

                    // 7
                     cmd.Parameters.Add("CLC_CHANNEL_TYPE_IN", OracleDbType.Varchar2).Value = Model.ChannleType;
                    cmd.Parameters.Add("CEG_LOG_EMAIL_TO_IN", OracleDbType.Varchar2).Value = Model.LogEmailTo;
                    cmd.Parameters.Add("CEG_alert_email_to_IN", OracleDbType.Varchar2).Value = Model.AlertEmailTo;
                    cmd.Parameters.Add("CEG_warn_email_to_IN", OracleDbType.Varchar2).Value = Model.WarnEmailTo;
                    cmd.Parameters.Add("CEG_interface_email_to_IN", OracleDbType.Varchar2).Value = Model.InterfaceEmailTo;
                    cmd.Parameters.Add("CEG_interface_email_name_IN", OracleDbType.Varchar2).Value = Model.InterfaceEmailName;

                    cmd.Parameters.Add("CEG_interface_email_enable_IN", OracleDbType.Varchar2).Value = Model.InterfaceMailEnable;
                    cmd.Parameters.Add("CEG_CMSF_SPT_EMAIL_IN", OracleDbType.Varchar2).Value = Model.CMSFSupportEmailLevel;
              
                    cmd.Parameters.Add("SUCCESS_CODE", OracleDbType.Int32, ParameterDirection.InputOutput);
                    cmd.Parameters.Add("ACTION_FLAG", OracleDbType.Varchar2).Value = "SAVE";

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    string res = cmd.Parameters["SUCCESS_CODE"].Value.ToString();
                    if (res == "0" )
                    {
                        message = "Data saved successfully.";
                    }

                    else
                    {
                        message = "Error occured ,please contact admin.";
                    }

                }
            }

            catch (Exception ex)
            {

                throw ex;
            }
            return message;
        }
    }
}
