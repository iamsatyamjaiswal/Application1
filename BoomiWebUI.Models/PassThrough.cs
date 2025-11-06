using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoomiWebUI.Models
{
    public class PassThrough
    {
        public string InterfaceName  { get; set; }
        public string TransferPattern{ get; set; }
       public string SchedulerEnabled  { get; set; }
       public string JCAPSServerEnabled { get; set; }

        public string Minute { get; set; }
        public string DropzoneDirectory { get; set; }
        public string Hour { get; set; }
        public string DropzoneFilename { get; set; }
        public string DayofMonth { get; set; }
        public string FilenamePattern { get; set; }
        public string Month { get; set; }
        public string Which_Dropzone { get; set; }
        public string Weekday { get; set; }


        public string SourceSystem { get; set; }
        public string TargetSystem { get; set; }
        public string SourceApplication{ get; set; }

        public string SourceHostName { get; set; }
        public string TargetHostName { get; set; }

        public string SourcePort { get; set; }
        public string TargetPort { get; set; }

        public string SourceUserName { get; set; }
        public string TargetUserName { get; set; }

        public string SourcePassword { get; set; }
        public string TargetPassword { get; set; }


        public string SourceInputLocation { get; set; }
        public string TargetOutputLocation { get; set; }
        public string Search_SubDirectory { get; set; }


        public string SourceFileName { get; set; }
        public string TargetFileName { get; set; }

        public string ExactFilename { get; set; }
        public string AlertIfFileNotFound { get; set; }
        public string SourceOperatingSystem { get; set; }
        public string TargetOperatingSystem { get; set; }

        public string SourceFileMode { get; set; }
        public string TargetFileMode { get; set; }
        public string SourcePostActionType { get; set; }
        public string SourceArchiveLocation { get; set; }
        public string ArchiveFileToBeOverwrite { get; set; }
        public string CMSFSupportEmailLevel { get; set; }

        public string WarnEmailTo { get; set; }
        public string AlertEmailTo { get; set; }
        public string LogEmailTo { get; set; }

        public string Sync { get; set; }
        public string ChannleType { get; set; }

        public string TransactionPattern { get; set; }
        public string InterfaceMailEnable { get; set; }
        public string EAIDirectoryPrefix { get; set; }
        public string InterfaceEmailTo { get; set; }
        public string MessageSelecterNames { get; set; }
        public string InterfaceEmailName { get; set; }
        public string CorrectionID { get; set; }

        public string SourceFtpType { get; set; }
        public string MessageSelecterValues { get; set; }
        public string TargetFtpType { get; set; }

        public string Identifier { get; set; }
        public string FileNameUsage { get; set; }

        public string MessageTarget { get; set; }
        public string FileNameUsageGuide { get; set; }
        public string MessageSelecterName { get; set; }
        public string ActivePassive { get; set; }
        public string MessageSelectorValue { get; set; }

        public string SourcePostFileName { get; set; }
        public string TargetFilenameGuide { get; set; }
        public string correlatedFile { get; set; }
        public string UniqueMatchFile { get; set; }
        public string TargetActviePassive { get; set; }
        public string TargetPostActionType { get; set; }
        public string MultiplePublishJMS { get; set; }


        public string MDEST_DEST_POST_DIR_NAME_IN { get; set; }
        public string MDEST_DEST_POST_FILENAME_IN { get; set; }
        public string MDEST_DEST_SEND_CMD_NAME_IN { get; set; }
        public string MDEST_DEST_SEND_CMD_ARGS_IN { get; set; }
        public string MDEST_EAI_FILE_ARCH_EBL_IN { get; set; }

        public string MSP_FORCE_POST_ACTION_IN { get; set; }
    }
}
