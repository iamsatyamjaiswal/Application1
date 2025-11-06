

function ShowViewFileds() {
    let isChecked = $('#viewOnlyCheckBox').is(':checked');
    if (isChecked) {

        $('#dvViewDetails').css('display', 'block')
    }
    else {

        $('#dvViewDetails').css('display', 'none')
    }

}

function ShowAlertInfo(id) {

    $('#AlertModalMessage').modal('show');
    if (id == "pop_minute") {
        $('#successMsg').html("If interface run type is Scheduled enabled then we need to put the interface run time as per the user request. For every minute put * and if it will run every 10 minute then value should be 00,10,20,30,40,50");
    }
    if (id == "pop_hour") {
        $('#successMsg').html("Valid values for hour is 00-23,* where 00 means 12 am EST and 23 means 11PM EST. To run the interface every hours just put *");
    }
    if (id == "pop_day_of_month") {
        $('#successMsg').html("Valid values for Month field is 01 to 31,* where 01 means first day of month and 31 means 31 day of month. To run the interface every day of month just put *");
    }
    if (id == "pop_month") {
        $('#successMsg').html("Valid values for Month field is 01 to 12,* where 01 means January month and 12 means December month. To run the interface every month just put *");
    }
    if (id == "pop_weekday") {
        $('#successMsg').html("Valid values for Weekday field is 0 to 6,* where 0 means Sunday and 6 means Saturday. To run the interface every day of week just put *. And to run the interface only on weekday, put 1-5");
    }
}

function GetDetails() {

    if ($('#txtInterfaceName').val() == '') {
        alert("Please enter Interface Name");
    }
    else {

        $.ajax({
            type: "POST",
            url: "/PassThrough/GetDetails",
            async: false,
            data: {
                interfacename: $('#txtInterfaceName').val()
            },
            success: function (response) {
                $('#txtInterfaceName').val(response.InterfaceName)
                $('#ddltransfer').val(response.TransferPattern)
                $('#ddlsheduleEnable').val(response.SchedulerEnabled)
                $('#ddlJcapsServer').val(response.JCAPSServerEnabled)
                $('#txtMinute').val(response.Minute)
                $('#txtDropzoneDirectory').val(response.DropzoneDirectory)
                $('#txtHour').val(response.Hour)
                $('#txtDropzoneFileName').val(response.DropzoneFilename)
                $('#txtDayofMonth').val(response.DayofMonth)
                $('#ddlFilePattern').val(response.FilenamePattern)
                $('#txtMonth').val(response.Month)
                $('#ddlDropzone').val(response.Which_Dropzone)
                $('#txtWeekday').val(response.Weekday)
                $('#txtSourceSystem').val(response.SourceSystem)
                $('#txtTargetSystem').val(response.TargetSystem)
                $('#txtSourceApplication').val(response.SourceApplication)
                $('#txtSourceHostName').val(response.SourceHostName)
                $('#txtTargetHostName').val(response.TargetHostName)
                $('#txtSourcePort').val(response.SourcePort)
                $('#txtTargtPort').val(response.TargetPort)
                $('#txtSourceUserName').val(response.SourceUserName)
                $('#txtTargetUserName').val(response.TargetUserName)

                $('#txtSourcePassword').val(response.SourcePassword)
                $('#txtTargetPassword').val(response.TargetPassword)
                $('#txtSourceInputLocation').val(response.SourceInputLocation)
                $('#txtTargetOutputLocation').val(response.TargetOutputLocation)
                $('#ddlSearchSub').val(response.Search_SubDirectory)
                $('#txtSourceFileName').val(response.SourceFileName)
                $('#txtTargetFileName').val(response.TargetFileName)
                $('#ddlExactFileName').val(response.ExactFilename)

                $('#ddlAlert').val(response.AlertIfFileNotFound)
                $('#ddlSource').val(response.SourceOperatingSystem)
                $('#ddlTargetOperating').val(response.TargetOperatingSystem)
                $('#ddlSourceFileMode').val(response.SourceFileMode)
                $('#ddlTargetFileMode').val(response.TargetFileMode)
                $('#ddlSourcePostAction').val(response.SourcePostActionType)

                $('#txtSourceArchive').val(response.SourceArchiveLocation)
                $('#ddlArchiveFile').val(response.ArchiveFileToBeOverwrite)
                $('#ddlCMSFSupport').val(response.CMSFSupportEmailLevel)
                $('#txtWarnEmaiTo').val(response.WarnEmailTo)
                $('#txtAlertEmailTo').val(response.AlertEmailTo)
                $('#txtLogEmailTo').val(response.LogEmailTo)

                // View Details Read Only Fields

                $('#txtSync').val(response.Sync)
                $('#txtChannleType').val(response.ChannleType)
                $('#txtTransactionPattern').val(response.TransactionPattern)
                $('#txtInterfaceMailEnable').val(response.InterfaceMailEnable)
                $('#txtEAIDirectoryPrefix').val(response.EAIDirectoryPrefix)
                $('#txtInterfaceEmailTo').val(response.InterfaceEmailTo)
                $('#txtMessageSelecterNames').val(response.MessageSelecterNames)
                $('#txtInterfaceEmailName').val(response.InterfaceEmailName)
                $('#txtCorrectionID').val(response.CorrectionID)
                $('#txtSourceFtpType').val(response.SourceFtpType)
                $('#txtMessageSelecterValues').val(response.MessageSelecterValues)
                $('#txtTargetFtpType').val(response.TargetFtpType)
                $('#txtIdentifier').val(response.Identifier)
                $('#txtFileNameUsage').val(response.FileNameUsage)
                $('#txtMessageTarget').val(response.MessageTarget)
                $('#txtFileNameUsageGuide').val(response.FileNameUsageGuide)
                $('#txtMessageSelecterName').val(response.MessageSelecterName)
                $('#txtActivePassive').val(response.ActivePassive)
                $('#txtMessageSelectorValue').val(response.MessageSelectorValue)
                $('#txtSourcePostFileName').val(response.SourcePostFileName)
                $('#txtTargetFilenameGuide').val(response.TargetFilenameGuide)
                $('#txtcorrelatedFile').val(response.correlatedFile)
                $('#txtUniqueMatchFile').val(response.UniqueMatchFile)
                $('#txtTargetActviePassive').val(response.TargetActviePassive)
                $('#txtTargetPostActionType').val(response.TargetPostActionType)
                $('#txtMultiplePublishJMS').val(response.MultiplePublishJMS)

            },
            error: function (error) {

                alert("Error in file downloading");
            }
        });
    }
}


function SaveDetails() {

    var PassThroughObj =
    {
        InterfaceName: $('#txtInterfaceName').val(),
        TransferPattern: $('#ddltransfer').val(),
        SchedulerEnabled: $('#ddlsheduleEnable').val(),
        JCAPSServerEnabled: $('#ddlJcapsServer').val(),

        Minute: $('#txtMinute').val(),
        DropzoneDirectory: $('#txtDropzoneDirectory').val(),
        Hour: $('#txtHour').val(),
        DropzoneFilename: $('#txtDropzoneFileName').val(),

        DayofMonth: $('#txtDayofMonth').val(),
        FilenamePattern: $('#ddlFilePattern').val(),
        Month: $('#txtMonth').val(),
        Which_Dropzone: $('#ddlDropzone').val(),
        Weekday: $('#txtWeekday').val(),

        SourceSystem: $('#txtSourceSystem').val(),
        TargetSystem: $('#txtTargetSystem').val(),
        SourceApplication: $('#txtSourceApplication').val(),
        SourceHostName: $('#txtSourceHostName').val(),
        TargetHostName: $('#txtTargetHostName').val(),
        SourcePort: $('#txtSourcePort').val(),
        TargetPort: $('#txtTargtPort').val(),
        SourceUserName: $('#txtSourceUserName').val(),
        TargetUserName: $('#txtTargetUserName').val(),

        SourcePassword: $('#txtSourcePassword').val(),
        TargetPassword: $('#txtTargetPassword').val(),
        SourceInputLocation: $('#txtSourceInputLocation').val(),
        TargetOutputLocation: $('#txtTargetOutputLocation').val(),
        Search_SubDirectory: $('#ddlSearchSub').val(),
        SourceFileName: $('#txtSourceFileName').val(),
        TargetFileName: $('#txtTargetFileName').val(),
        ExactFilename: $('#ddlExactFileName').val(),


        AlertIfFileNotFound: $('#ddlAlert').val(),
        SourceOperatingSystem: $('#ddlSource').val(),
        TargetOperatingSystem: $('#ddlTargetOperating').val(),
        SourceFileMode: $('#ddlSourceFileMode').val(),
        TargetFileMode: $('#ddlTargetFileMode').val(),
        SourcePostActionType: $('#ddlSourcePostAction').val(),


        SourceArchiveLocation: $('#txtSourceArchive').val(),
        ArchiveFileToBeOverwrite: $('#ddlArchiveFile').val(),
        CMSFSupportEmailLevel: $('#ddlCMSFSupport').val(),
        WarnEmailTo: $('#txtWarnEmaiTo').val(),
        AlertEmailTo: $('#txtAlertEmailTo').val(),
        LogEmailTo: $('#txtLogEmailTo').val()

    }
    if (validateAddEntry() == false) {
        return false;
    }
    $('#dvOverlay').show();
    $.ajax({
        url: '/PassThrough/SaveData',
        contentType: "application/json",
        dataType: "json",
        data: JSON.stringify(PassThroughObj),
        type: 'POST',
        cache: false,
        beforeSend: function () {

        },
        complete: function () {

        },
        success: function (result) {
            alert(JSON.stringify(result))
            $('#dvOverlay').hide();
        },
        error: function (err) {

        }
    });



}

function validateAddEntry() {
    var alertstr = '';
    var invalid = 0;
    var invalid_fields = new Array();


    if ($('#txtInterfaceName').val() == '') {
        alertstr += '               Please Enter Key.\n';
        invalid++;
        invalid_fields.push('InterfaceName');
    }
    if ($('#ddltransfer').val() == '') {

        alertstr += '               Please select message destinations.\n';
        invalid++;
        invalid_fields.push('TransferPattern');
    }
    if ($('#ddlsheduleEnable').val() == '') {

        alertstr += '               Please select scheduler enabled.\n';
        invalid++;
        invalid_fields.push('SchedulerEnabled');
    }
    if ($('#ddlJcapsServer').val() == '') {

        alertstr += '               Please select dropzone enabled.\n';
        invalid++;
        invalid_fields.push('JCAPSServerFolder');
    }

    if ($('#ddlDropzone').val() == '') {

        alertstr += '               Please select which dropzone.\n';
        invalid++;
        invalid_fields.push('WhichDropJon');
    }

    if ($('#ddlSearchSub').val() == '') {

        alertstr += '               Please select source pre directory is pattern.\n';
        invalid++;
        invalid_fields.push('SearchSubDirectory');
    }


    if ($('#ddlExactFileName').val() == '') {

        alertstr += '               Please select source pre filename is pattern.\n';
        invalid++;
        invalid_fields.push('ExactFileName');
    }

    if ($('#ddlAlert').val() == '') {

        alertstr += '               Please select ignore pattern not found.\n';
        invalid++;
        invalid_fields.push('Alertfile');
    }
    if ($('#ddlSource').val() == '') {

        alertstr += '               Please select source directory listing style.\n';
        invalid++;
        invalid_fields.push('Sourcefile');
    }

    if ($('#ddlSourceFileMode').val() == '') {

        alertstr += '               Please select source file mode.\n';
        invalid++;
        invalid_fields.push('SourcefileMode');
    }
    if ($('#ddlArchiveFile').val() == '') {

        alertstr += '               Please select overwrite enable disable.\n';
        invalid++;
        invalid_fields.push('ArchiveFile');
    }

    if ($('#ddlSourcePostAction').val() == '') {

        alertstr += '               Please select source post action type.\n';
        invalid++;
        invalid_fields.push('SourcePostAction');
    }

    if ($('#ddlTargetOperating').val() == '') {

        alertstr += '               Please select destination directory listing style.\n';
        invalid++;
        invalid_fields.push('TargetOperating');
    }

    if ($('#ddlTargetFileMode').val() == '') {

        alertstr += '               Please select destination file mode.\n';
        invalid++;
        invalid_fields.push('TargetFileMode');
    }


    if (invalid > 0 || alertstr != '') {
        if (!invalid)
            invalid = 'The following';   // catch for programmer error
        alert('               ' + invalid + ' error(s) were encountered with your submission:' + '\n\n'
            + alertstr + '\n' + '               Please correct these fields and try again.');
        return false;
    }
    return true;  // all checked ok
}

$("#ddltransfer").change(function () {
    var messageDestinations = $("#ddltransfer").val();
    if (messageDestinations == "") {
        alert("Please select Message Destinations");
        return false;
    } else {
        var messageDestinationText = $("#ddltransfer option:selected").text();
        if (messageDestinationText == "DropzonetoFTP" || messageDestinationText == "DropzonetoSFTP") {

            //disable dropzone value with Y in these 2 selected
            $('#ddlsheduleEnable').removeAttr('disabled');
            $("#ddlsheduleEnable").val("");


            $("#ddlJcapsServer").val("Y");
            $('#ddlJcapsServer').attr('disabled', 'disabled');


            $('#txtDropzoneDirectory').removeAttr('disabled');
            $('#txtDropzoneFileName').removeAttr('disabled');
            $('#ddlFilePattern').removeAttr('disabled');
            $('#ddlDropzone').removeAttr('disabled');

        }
        if (messageDestinationText == "FTPtoSFTP" || messageDestinationText == "FTPtoFTP" || messageDestinationText == "SFTPtoFTP" || messageDestinationText == "SFTPtoSFTP") {
            //disable dropzone value with N in these 4 selected
            $("#ddlJcapsServer").val("N");
            $('#ddlJcapsServer').attr('disabled', 'disabled');


            //disable scheduler value with Y in these 4 selected
            $("#ddlsheduleEnable").val("Y");
            $('#ddlsheduleEnable').attr('disabled', 'disabled');

            if ($("#ddlsheduleEnable").val() == "Y") {
                $("#txtMessageTarget").val("queToCommonRouting");
                $("#txtMessageSelecterName").val("TARGET");
                $("#txtMessageSelectorValue").val("CommonRouting");
            } else {
                $("#txtMessageTarget").val("NULL");
                $("#txtMessageSelecterName").val("NULL");
                $("#txtMessageSelectorValue").val("NULL");
            }

            var scheduler_enabled = $("#ddlsheduleEnable option:selected").val();
            var dropzone_enabled = $("#ddlJcapsServer option:selected").val();

             enableDisableFields(scheduler_enabled, dropzone_enabled);
        }


    }

});

$("#ddlsheduleEnable").change(function () {
    if ($("#ddlsheduleEnable").val() == "Y") {
        $("#txtMessageTarget").val("queToCommonRouting");
        $("#txtMessageSelecterName").val("TARGET");
        $("#txtMessageSelectorValue").val("CommonRouting");
    } else {
        $("#txtMessageTarget").val("NULL");
        $("#txtMessageSelecterName").val("NULL");
        $("#txtMessageSelectorValue").val("NULL");
    }
    var scheduler_enabled = $("#ddlsheduleEnable option:selected").val();
    var dropzone_enabled = $("#ddlJcapsServer option:selected").val();
  
    enableDisableFields(scheduler_enabled, dropzone_enabled);
});

$("#btnEnable").click(function () {
    preUrl = $("#resourcesPrefix").val();
    //  alert(preUrl);
    if ($("#txtInterfaceName").val() == "") {
        alert("Please enter interface key");
        return false;
    }
    else {

        var key = $("#txtInterfaceName").val();
        if (confirm("Are you sure want to Enable this Inerface?") == true) {
            $("#dvOverlay").show();
        $.ajax({
            url: '/PassThrough/EnableDisableData',
            data: {

                key: key, actionflag: 'ENABLE'
            },
            type: "GET",
            dataType: "text",
            success: function (data) {
                clearAllFields();
                $("#txtInterfaceName").removeAttr('disabled');
                $('#successModalMessage').modal('show');
                $('#EnablesuccessMsg').html(data);
                GetDetails();
                $("#dvOverlay").hide();
            }

        });
    }
}

});

$("#btnDisable").click(function () {
    //	alert($("#key").val());
    preUrl = $("#resourcesPrefix").val();
    //	alert($("#resourcesPrefix").val());
    if ($("#txtInterfaceName").val() == "") {
        alert("Please enter key");
        return false;
    }
    else {
        var key = $("#txtInterfaceName").val();
        if (confirm("Are you sure want to Disable this Inerface?") == true)
        {
            $('#dvOverlay').show();
            $.ajax({

                url: '/PassThrough/EnableDisableData',
                data: {

                    key: key, actionflag: 'DISABLE'
                },
                type: "GET",
                dataType: "text",
                success: function (data) {

                    clearAllFields();
                    $("#txtInterfaceName").removeAttr('disabled');
                  
                    $('#successModalMessage').modal('show');
                    $('#EnablesuccessMsg').html(data);
                    GetDetails();
                    $('#dvOverlay').hide();
                }

            });
        }
    }

});


function enableDisableFields(scheduler_enabled, dropzone_enabled)
{

    if (scheduler_enabled == "Y" && dropzone_enabled == "N") {
        $('#txtDropzoneDirectory').attr('disabled', 'disabled');
        $('#txtDropzoneFileName').attr('disabled', 'disabled');
        $('#ddlFilePattern').attr('disabled', 'disabled');
        $("#ddlDropzone").val("");
        $('#ddlDropzone').attr('disabled', 'disabled');

        $('#txtMultiplePublishJMS').attr('disabled', 'disabled');

        //Removal of validation error 
        //$("#which_dropzone-error").hide();
        //$("#multiple_publish_to_jms-error").hide();


        $('#txtMinute').removeAttr('disabled');
        $('#txtHour').removeAttr('disabled');
        $('#txtDayofMonth').removeAttr('disabled');
        $('#txtMonth').removeAttr('disabled');
        $('#txtWeekday').removeAttr('disabled');

        $("#txtSourceFtpType").removeAttr('disabled');
        $("#txtSourceHostName").removeAttr('disabled');
        $("#txtSourcePort").removeAttr('disabled');
        $("#txtSourceUserName").removeAttr('disabled');
        $("#txtSourcePassword").removeAttr('disabled');

        $("#ddlSource").removeAttr('disabled');
        $("#ddlSourceFileMode").removeAttr('disabled');
        $("#txtSourceInputLocation").removeAttr('disabled');
        $("#txtSourceFileName").removeAttr('disabled');


        $("#txtFileNameUsage").removeAttr('disabled');
        $("#txtFileNameUsageGuide").removeAttr('disabled');
        $("#txtActivePassive").removeAttr('disabled');
        $("#ddlSourcePostAction").removeAttr('disabled');
        $("#txtSourceArchive").removeAttr('disabled');
        /* $("#source_archive_filename").removeAttr('disabled');*/

        $("#ddlAlert").removeAttr('disabled');
        /*  $("#source_force_post_action").removeAttr('disabled');*/
        /*   $("#source_correlated_file").removeAttr('disabled');*/
        $("#txtUniqueMatchFile").removeAttr('disabled');
        $("#ddlExactFileName").removeAttr('disabled');
        $("#ddlSearchSub").removeAttr('disabled');
        $("#txtSourceSystem").removeAttr('disabled');
        $("#txtSourceApplication").removeAttr('disabled');
        $("#ddlArchiveFile").removeAttr('disabled');
    }
    else if (scheduler_enabled == "Y" && dropzone_enabled == "Y") {
        $('#txtMinute').removeAttr('disabled');
        $('#txtHour').removeAttr('disabled');
        $('#txtDayofMonth').removeAttr('disabled');
        $('#txtMonth').removeAttr('disabled');
        $('#txtWeekday').removeAttr('disabled');

        $('#txtDropzoneDirectory').removeAttr('disabled');
        $('#txtDropzoneFileName').removeAttr('disabled');
        $('#ddlFilePattern').removeAttr('disabled');
        $('#ddlDropzone').removeAttr('disabled');

        $('#ddlDropzone').val('SDFC');
        $("#ddlDropzone").attr('disabled', 'disabled');

        $('#txtMultiplePublishJMS').removeAttr('disabled');


        $("#txtSourceFtpType").attr('disabled', 'disabled');
        $("#txtSourceHostName").attr('disabled', 'disabled');
        $("#txtSourcePort").attr('disabled', 'disabled');
        $("#txtSourceUserName").attr('disabled', 'disabled');
        $("#txtSourcePassword").attr('disabled', 'disabled');



        $("#ddlSource").attr('disabled', 'disabled');
        $("#ddlSourceFileMode").attr('disabled', 'disabled');
        $("#txtSourceInputLocation").attr('disabled', 'disabled');
        $("#txtSourceFileName").attr('disabled', 'disabled');


        $("#txtFileNameUsage").attr('disabled', 'disabled');
        $("#txtFileNameUsageGuide").attr('disabled', 'disabled');

        $("#txtActivePassive").attr('disabled', 'disabled');
        $("#ddlSourcePostAction").attr('disabled', 'disabled');
        $("#txtSourceArchive").attr('disabled', 'disabled');

        /* $("#source_archive_filename").attr('disabled', 'disabled');*/

        $("#ddlAlert").attr('disabled', 'disabled');
        //$("#source_force_post_action").attr('disabled', 'disabled');
        //$("#source_correlated_file").attr('disabled', 'disabled');
        $("#txtUniqueMatchFile").attr('disabled', 'disabled');
        $("#ddlExactFileName").attr('disabled', 'disabled');
        $("#ddlSearchSub").attr('disabled', 'disabled');
        $("#txtSourceSystem").attr('disabled', 'disabled');
        $("#txtSourceApplication").attr('disabled', 'disabled');
        $("#ddlArchiveFile").attr('disabled', 'disabled');
    }
    else if (scheduler_enabled == "N" && dropzone_enabled == "Y") {
        $('#txtMinute').attr('disabled', 'disabled');
        $('#txtHour').attr('disabled', 'disabled');
        $('#txtDayofMonth').attr('disabled', 'disabled');
        $('#txtMonth').attr('disabled', 'disabled');
        $('#txtWeekday').attr('disabled', 'disabled');


        $('#txtDropzoneDirectory').removeAttr('disabled');
        $('#txtDropzoneFileName').removeAttr('disabled');
        $('#ddlFilePattern').removeAttr('disabled');
        $('#ddlDropzone').removeAttr('disabled');

        $('#ddlDropzone').val('SDFC');
        $("#ddlDropzone").attr('disabled', 'disabled');

        $('#txtMultiplePublishJMS').removeAttr('disabled');

        $("#txtSourceFtpType").attr('disabled', 'disabled');
        $("#txtSourceHostName").attr('disabled', 'disabled');
        $("#txtSourcePort").attr('disabled', 'disabled');
        $("#txtSourceUserName").attr('disabled', 'disabled');
        $("#txtSourcePassword").attr('disabled', 'disabled');

        $("#ddlSource").attr('disabled', 'disabled');
        $("#ddlSourceFileMode").attr('disabled', 'disabled');
        $("#txtSourceInputLocation").attr('disabled', 'disabled');
        $("#txtSourceFileName").attr('disabled', 'disabled');

        $("#txtFileNameUsage").attr('disabled', 'disabled');
        $("#txtFileNameUsageGuide").attr('disabled', 'disabled');


        $("#txtActivePassive").attr('disabled', 'disabled');
        $("#ddlSourcePostAction").attr('disabled', 'disabled');
        $("#txtSourceArchive").attr('disabled', 'disabled');


        /* $("#source_archive_filename").attr('disabled', 'disabled');*/
        $("#ddlAlert").removeAttr('disabled');
        //$("#source_force_post_action").attr('disabled', 'disabled');
        //$("#source_correlated_file").attr('disabled', 'disabled');

        $("#txtUniqueMatchFile").attr('disabled', 'disabled');
        $("#ddlExactFileName").attr('disabled', 'disabled');
        $("#ddlSearchSub").attr('disabled', 'disabled');
        $("#txtSourceSystem").attr('disabled', 'disabled');
        $("#txtSourceApplication").attr('disabled', 'disabled');
        $("#ddlArchiveFile").attr('disabled', 'disabled');
    }
    else if (scheduler_enabled == "N" && dropzone_enabled == "N")
    {
        $('#txtDropzoneDirectory').attr('disabled', 'disabled');
        $('#txtDropzoneFileName').attr('disabled', 'disabled');
        $('#ddlFilePattern').attr('disabled', 'disabled');
        $('#ddlDropzone').attr('disabled', 'disabled');
        //$("#which_dropzone option:selected").attr('disabled','disabled')
        $('#txtMultiplePublishJMS').attr('disabled', 'disabled');

        $('#txtMinute').attr('disabled', 'disabled');
        $('#txtHour').attr('disabled', 'disabled');
        $('#txtDayofMonth').attr('disabled', 'disabled');
        $('#txtMonth').attr('disabled', 'disabled');
        $('#txtWeekday').attr('disabled', 'disabled');

        $("#txtSourceFtpType").attr('disabled', 'disabled');
        $("#txtSourceHostName").attr('disabled', 'disabled');
        $("#txtSourcePort").attr('disabled', 'disabled');
        $("#txtSourceUserName").attr('disabled', 'disabled');
        $("#txtSourcePassword").attr('disabled', 'disabled');

        $("#ddlSource").attr('disabled', 'disabled');
        $("#ddlSourceFileMode").attr('disabled', 'disabled');
        $("#txtSourceInputLocation").attr('disabled', 'disabled');
        $("#txtSourceFileName").attr('disabled', 'disabled');

        $("#txtFileNameUsage").attr('disabled', 'disabled');
        $("#txtFileNameUsageGuide").attr('disabled', 'disabled');

        $("#txtActivePassive").attr('disabled', 'disabled');
        $("#ddlSourcePostAction").attr('disabled', 'disabled');
        $("#txtSourceArchive").attr('disabled', 'disabled');
       /* $("#source_archive_filename").attr('disabled', 'disabled');*/

        $("#ddlAlert").attr('disabled', 'disabled');

        //$("#source_force_post_action").attr('disabled', 'disabled');
        //$("#source_correlated_file").attr('disabled', 'disabled');

        $("#txtUniqueMatchFile").attr('disabled', 'disabled');
        $("#ddlExactFileName").attr('disabled', 'disabled');

        $("#ddlSearchSub").attr('disabled', 'disabled');
        $("#txtSourceSystem").attr('disabled', 'disabled');
        $("#txtSourceApplication").attr('disabled', 'disabled');
        $("#ddlArchiveFile").attr('disabled', 'disabled');
    }

}

function clearAllFields() {

    $('#ddlsheduleEnable').removeAttr('disabled');
    $('#ddlJcapsServer').removeAttr('disabled');

    $('#txtMinute').removeAttr('disabled');
    $('#txtHour').removeAttr('disabled');
    $('#txtDayofMonth').removeAttr('disabled');
    $('#txtMonth').removeAttr('disabled');
    $('#txtWeekday').removeAttr('disabled');
    $('#txtDropzoneDirectory').removeAttr('disabled');
    $('#txtDropzoneFileName').removeAttr('disabled');
    $('#ddlFilePattern').removeAttr('disabled');
    $('#ddlDropzone').removeAttr('disabled');
    $('#txtMultiplePublishJMS').removeAttr('disabled');
    $("#txtSourceFtpType").removeAttr('disabled');
    $("#txtSourceHostName").removeAttr('disabled'); 
    $("#txtSourcePort").removeAttr('disabled');
    $("#txtSourceUserName").removeAttr('disabled');
    $("#txtSourcePassword").removeAttr('disabled');

    $("#ddlSource").removeAttr('disabled');
    $("#ddlSourceFileMode").removeAttr('disabled');
    $("#txtSourceInputLocation").removeAttr('disabled');
    $("#txtSourceFileName").removeAttr('disabled');

    $("#txtFileNameUsage").removeAttr('disabled');
    $("#txtFileNameUsageGuide").removeAttr('disabled');
    $("#txtActivePassive").removeAttr('disabled');
    $("#ddlSourcePostAction").removeAttr('disabled');
    $("#txtSourceArchive").removeAttr('disabled');
    $("#ddlAlert").removeAttr('disabled');
    $("#txtUniqueMatchFile").removeAttr('disabled');
    $("#ddlExactFileName").removeAttr('disabled');
    $("#ddlSearchSub").removeAttr('disabled');
    $('#txtWarnEmaiTo').removeAttr('disabled');
    $('#txtAlertEmailTo').removeAttr('disabled');
    $('#txtLogEmailTo').removeAttr('disabled');
}
