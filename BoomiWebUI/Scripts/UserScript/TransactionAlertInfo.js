
$(document).ready(function () {

    var today = new Date().toISOString().split('T')[0];

    $("#fromDate").val(today);

    $("#endDate").val(today);
    NewSearch();

   
});


function NewSearch() {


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
        $('#dvScrollLeft').scrollLeft(0);
        var table = $('#tblPagingTable').DataTable();
        if ($.fn.DataTable.isDataTable('#tblPagingTable')) {



            table.destroy();
        }
        $('#dvloader').show();
        BindDataTable();
        $('#dvloader').hide();
    }
}
var BindDataTable = function (response) {    
    var fromdate, todate;
    var selinterfaceValue = $('#ddlInterface').val();
    var selProjectValue = $('#ddlProject').val();
    var sExceptionCode = $('#ddlExceptionCode').val();
    var sExceptionName = $('#ddlExceptionName').val();
    var sExceptionDescription = $('#ddlExceptionDescription').val();

    FillInterfaceDropDown();
    FillProjectKeyDropDown();
   FillDropDowns();
    fromdate = $('#fromDate').val(), todate = $('#endDate').val()
    $('#tblPagingTable tbody').empty();
    var urlParam = 'sFromDate=' + fromdate + '&sToDate=' + todate + '&sInterfaceId=' + selinterfaceValue + '&sProjectName=' + selProjectValue + '&sExceptionCode=' + sExceptionCode + '&sExceptionName=' + sExceptionName + '&sExceptionDescription=' + sExceptionDescription;

    $("#tblPagingTable").DataTable({
        'processing': true,
        'language': {
            'loadingRecords': '&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;',
            'processing': '<span style="color :green;font-weight:bold;margin-top:50px;Font-size:16px">Loading...</span>'
        },
        "bServerSide": true,
        searching: false, "sortable": false,
        "sAjaxSource": "/TransactionSummary/GetTransactionAlertInfo?" + urlParam,
        "fnServerData": function (sSource, aoData, fnCallback) {
            $.ajax({
                type: "Get",
                data: aoData, url: sSource
                , url: sSource,
                success: fnCallback
            })
        },
        /*"aaSorting": [[3, 'desc']],*/
        "aoColumns": [
           
            { "mData": "PROJECT" },
            { "mData": "INTERFACE_ID" },
            { "mData": "CMSFAPI_CREATE_DATE_TIME" },
            { "mData": "SOURCE_SYSTEM" },
            { "mData": "SOURCE_APPLICATION" },
            { "mData": "TARGET_SYSTEM" },
            {
                "mData": "IDENTIFIER"
            },

            {
                "mData": "EXCEPTION_CODE"
            },
            {
                "mData": "EXCEPTION_NAME"
            },
            {
                "mData": "EXCEPTION_DESCRIPTION"
            },
            {
                "mData": "EXCEPTION_MESSAGE"
            }

        ],
       

    });
    $("#tblPagingTable_processing").css({ "margin-top": "-70px" });


}
$(document).on('click', '.paginate_button', function (e) {
   
    $('#dvScrollLeft').scrollLeft(0);



    var clickclass = $(this).attr('class');

    if (clickclass.indexOf("disabled") > -1 || clickclass.indexOf("current") > -1) {
    }
    else {
        $('#imgselect').attr("src", "/images/deselect_multiple.gif");
    }


});
function Imagechange() {
    var prevclass = $('#tblPagingTable_previous').attr('class');
    var nextclass = $('#tblPagingTable_next').attr('class');

    if (prevclass.indexOf("disabled") != -1) {
        $('#imgselect').attr("src", "/images/deselect_multiple.gif");
    }
    if (nextclass.indexOf("disabled") != -1) {
        $('#imgselect').attr("src", "/images/deselect_multiple.gif");
    }
    $('#imgselect').attr("src", "/images/deselect_multiple.gif");

};
function FillInterfaceDropDown() {    
    
    var selinterfaceValue = $('#ddlInterface').val();
    var selProjectValue = $('#ddlProject').val();
    $("#ddlInterface").find('option').not(':first').remove();

    $.ajax({
        type: "POST",
        url: '/TransactionSummary/GetInterface',
        //async: false,
        //beforeSend: function () {
        //    $('#dvloader').show();
        //},
        data: {

            // fromdate: '2021-01-01', todate: '2021-01-20',
            fromdate: $('#fromDate').val(), todate: $('#endDate').val(), info: 2
        },
        success: function (data) {

            if (data.length > 0) {
                var ddlInterface = $("#ddlInterface");
                $(data).each(function () {
                    var option = $("<option />");

                    //Set Customer Name in Text part.
                    option.html(this.KEY);

                    //Set Customer CustomerId in Value part.
                    option.val(this.KEY);

                    //Add the Option element to DropDownList.
                    ddlInterface.append(option);

                });

                $("#ddlInterface").val(selinterfaceValue);

            }

        },
        //complete: function () {
        //    $('#dvloader').hide();
        //}
    });
}
function FillProjectKeyDropDown() {

    var selinterfaceValue = $('#ddlInterface').val();
    var selProjectValue = $('#ddlProject').val();
    $("#ddlProject").find('option').not(':first').remove();
    $.ajax({
        type: "POST",
        url: '/TransactionSummary/GetProjectKey',
        //beforeSend: function () {
        //    $('#dvloader').show();
        //},
        data: {

            // fromdate: '2021-01-01', todate: '2021-01-20',
            fromdate: $('#fromDate').val(), todate: $('#endDate').val(),info:2
        },
        success: function (data) {

            if (data.length > 0) {
                var ddlInterface = $("#ddlProject");
                $(data).each(function () {
                    var option = $("<option />");

                    //Set Customer Name in Text part.
                    option.html(this.Project);

                    //Set Customer CustomerId in Value part.
                    option.val(this.Project);

                    //Add the Option element to DropDownList.
                    ddlInterface.append(option);

                });

                $("#ddlProject").val(selProjectValue);

            }

        },
        //complete: function () {
        //    $('#dvloader').hide();
        //}
    });
}
function FillDropDowns() {
    var selinterfaceValue = $('#ddlInterface').val();
    var selProjectValue = $('#ddlProject').val();
    var ddlExceptionCode = $("#ddlExceptionCode").val();
    var ddlExceptionName = $("#ddlExceptionName").val();
    var ddlExceptionDescription = $("#ddlExceptionDescription").val();
    $("#ddlExceptionCode").find('option').not(':first').remove();
    $("#ddlExceptionName").find('option').not(':first').remove();
    $("#ddlExceptionDescription").find('option').not(':first').remove();
    $.ajax({
        type: "POST",
        url: '/TransactionSummary/GetDropdowns',
        //async: false,
        //beforeSend: function () {
        //    $('#dvloader').show();
        //},
        data: {

            // fromdate: '2021-01-01', todate: '2021-01-20',
            fromdate: $('#fromDate').val(), todate: $('#endDate').val(), sProjectName: selProjectValue, sInterfaceId: selinterfaceValue
        },
        success: function (data) {
            if (data != '') {
                $("#ddlExceptionCode").append(data.Exception_Code);
                $("#ddlExceptionName").append(data.Exception_Name);
                $("#ddlExceptionDescription").append(data.Exception_Description);
                $("#ddlExceptionCode").val(ddlExceptionCode);
                $("#ddlExceptionName").val(ddlExceptionName);
                $("#ddlExceptionDescription").val(ddlExceptionDescription);
            }
        },
        //complete: function () {
        //    $('#dvloader').hide();
        //}
    });
}
