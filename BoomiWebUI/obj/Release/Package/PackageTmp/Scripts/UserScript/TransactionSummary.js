$(document).ready(function () {

    $("#dvOverlay").show();
    var today = new Date().toISOString().split('T')[0];

    $("#fromDate").val(today);

    $("#endDate").val(today);
    $("#dvOverlay").hide();

    //$("#btnView").click(function () {
    //    getTransactionSummary();
    //})
    $("#btnView").click(function () {
        // getTransactionSummary();
        var formdate = $('#fromDate').val();
        var todate = $('#endDate').val();



        if (!formdate && !todate) {
            alert("Please select the valid Date Range !!!");
        }
        else if (!formdate) {
            alert('Please select From Date !!!');
        }
        else if (!todate) {
            alert('Please select To Date !!!');
        }
        else if ((Date.parse(formdate) > Date.parse(todate))) {
            alert("Please select the valid Date Range !!!");
        }
        else {
            getTransactionSummary();
        }
    })
});

function getTransactionSummary() {
    $.ajax({
        type: "POST",
        url: '/TransactionSummary/GetTransactionSummary',
        beforeSend: function () { $("#dvOverlay").show(); },
        data: {

            // fromdate: '2021-01-01', todate: '2021-01-20',
            sFromDate: $('#fromDate').val(), sToDate: $('#endDate').val()
        },
        success: function (response) {
            if (response.statusCode == 1) {
                var tableHTML = '';
                tableHTML += '<tr><td>Number Of Interfaces Ran:</td><td>' + response.summaryList[1] + '</td></tr>';
                tableHTML += '<tr><td>Number Of Interfaces Failed:</td><td>' + response.summaryList[2] + '</td></tr>';
                tableHTML += '<tr><td>Number type of Transaction:</td><td>' + response.summaryList[3] + '</td></tr>';
                tableHTML += '<tr><td>Success Count:</td><td>' + response.summaryList[4] + '</td><td>' + response.summaryList[5] + '%</td></tr>';
                tableHTML += '<tr><td>Warn Count:</td><td>' + response.summaryList[6] + '</td><td>' + response.summaryList[7] + '%</td></tr>';
                tableHTML += '<tr><td>Alter Count:</td><td>' + response.summaryList[8] + '</td><td>' + response.summaryList[9] + '%</td></tr>';
                tableHTML += '<tr><td>Reprocess Count:</td><td>' + response.summaryList[10] + '</td></tr>';
                $("#tblBODY").html(tableHTML);
            }
        }
        , complete: function () { $("#dvOverlay").hide(); },
    });
}