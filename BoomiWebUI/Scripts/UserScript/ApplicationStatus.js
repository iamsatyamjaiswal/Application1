$(document).ready(function () {
    getApplicationInterfaceSummary();
});

function getApplicationInterfaceSummary() {

    var Todaydate = GetTodayDate();
    $.ajax({
        type: "POST",
        url: '/ApplicationStatus/GetTransactionSummary',
        beforeSend: function () { $("#dvOverlay").show(); },
        data: {

            sFromDate: Todaydate, sToDate: Todaydate,

        },
        success: function (response) {
            if (response.statusCode == 1) {
                var tableHTML = '';
                tableHTML += '<tr><td>TOTAL NO. OF INTERFACES RUNNING:</td><td>' + response.summaryList[0] + '</td></tr>';
                tableHTML += '<tr><td>NO. OF INTERFACES SCHEDULED TO RUN TODAY:</td><td>TBD</td></tr>';
                tableHTML += '<tr><td>INTERFACE STATISTICS:</td><td>' + Todaydate + '</td></tr>';
                tableHTML += '<tr><td>NO. OF INTERFACES RAN SO FAR:</td><td>' + response.summaryList[1] + '</td></tr>';
                tableHTML += '<tr><td>NO. OF INTERFACES FAILED:</td><td>' + response.summaryList[2] + '</td></tr>';
                tableHTML += '<tr><td>NO. OF TRANSACTION:</td><td>' + response.summaryList[3] + '</td></tr>';
                tableHTML += '<tr><td>SUCCESS COUNT:</td><td>' + response.summaryList[4] + '</td><td>' + response.summaryList[5] + '%</td></tr>';
                tableHTML += '<tr><td>WARN COUNT:</td><td>' + response.summaryList[6] + '</td><td>' + response.summaryList[7] + '%</td></tr>';
                tableHTML += '<tr><td>ALTER COUNT:</td><td>' + response.summaryList[8] + '</td><td>' + response.summaryList[9] + '%</td></tr>';
                tableHTML += '<tr><td>REPROCESS COUNT:</td><td>' + response.summaryList[10] + '</td></tr>';
                $("#tblBODY").html(tableHTML);
            }
        }
        , complete: function () { $("#dvOverlay").hide(); },
    });
}
function GetTodayDate() {
    var today = new Date().toISOString().split('T')[0];
    return today;

}