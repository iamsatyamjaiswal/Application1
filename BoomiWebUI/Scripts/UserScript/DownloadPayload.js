
$(document).ready(function () {
    
    $("#btnDownload").click(function () {
        
        if ($('#txtIDENTIFIER').val() == '') {
            alert("Please enter identifier");
            return false;
        }
        downloadFile();        
    })
    $("#dvOverlay").hide();
});
function downloadFile() {
    $.ajax({
        type: "POST",
        url: "/DownloadPayload/GetPayload",
        /*async: false,*/
        beforeSend: function () { $("#dvOverlay").show(); },
        data: {
            identifier: $('#txtIDENTIFIER').val()
        },
        success: function (response) {
            //$("#dvError").text("");

            if (response.statusCode == 1) {

                //var content = content of file;
                var dl = document.createElement('a');
                dl.setAttribute('href', '/WebUi/DownloadPayload/DownloadPayloadFile?identifier=' + $('#txtIDENTIFIER').val());
                dl.setAttribute('download', 'filename.txt');
                dl.click();
                $("#dvOverlay").hide();
                /*window.location.reload();*/
            }

            else {
                $("#dvOverlay").hide();
                alert(response.statusMessage);                
            }
               

        },
        /*complete: function () { $("#dvOverlay").hide(); },*/
        error: function (error) {
            alert("Error in file downloading");
            $("#dvOverlay").hide();
        }
    });
}