
$(function () {
    $('#fromDate').datepicker({
        dateFormat: 'yy-mm-dd',

    });
    $('#icnFromDate').on('click', function () {
        $('#fromDate').focus();
    })

    $('#endDate').datepicker({
        dateFormat: 'yy-mm-dd',
    });
    $('#icnEndDate').on('click', function () {
        $('#endDate').focus();
    })
});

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

        var ddlaction = $('#ddlAction').val();
        if (ddlaction == 'IGNORE' || ddlaction == 'REPROCESS') {
            $('#btnReprocess').hide();
            $('#btnIgnore').hide();
            $('.no-sort').hide();
            BindDataTable_ignor_reprocess();

        }
        else {
            $('#btnReprocess').show();
            $('#btnIgnore').show();
            $('.no-sort').show();
            BindDataTable();
        }

        $('#dvloader').hide();
    }
}
var BindDataTable = function (response) {
    var identifier = $('#txtIDENTIFIER').val();
    var fromdate, todate;
    var selinterfaceValue = $('#ddlInterface').val();
    var selProjectValue = $('#ddlProject').val();
    var selactionValue = $('#ddlAction').val();

    FillInterfaceDropDown();
    FillProjectKeyDropDown();


    $('#tblPagingTable tbody').empty();


    $("#tblPagingTable").DataTable({
        'processing': true,
        'language': {
            'loadingRecords': '&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;',
            'processing': '<span style="color :green;font-weight:bold;margin-top:50px;Font-size:16px">Loading...</span>'
        },
        "bServerSide": true,
        searching: false, "sortable": false,
        "sAjaxSource": "/Reprocess/GetProject?",
        "fnServerParams": function (aoData) {
            aoData.push(
                { "name": "identifier", "value": identifier },

                { "name": "reprocess_context", "value": $('#txtREPROCESS_CONTEXTS').val() },
                { "name": "reprocess_context_Desc", "value": $('#txtREPROCESS_CONTEXT_DESCRIPTIONS').val() },

                { "name": "reprocess_Req_Msg", "value": $('#REPROCESS_REQUEST_MESSAGE').val() },
                { "name": "fromdate", "value": $('#fromDate').val() },
                { "name": "todate", "value": $('#endDate ').val() },

                { "name": "Reqaction", "value": selactionValue },
                { "name": "interfacekey", "value": selinterfaceValue },
                { "name": "project", "value": selProjectValue },
            )
        },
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
            { "mData": "IDENTIFIER", "sortable": false },


            { "mData": "Project" },
            { "mData": "KEY" },



            { "mData": "IDENTIFIER" },



            { "mData": "REPROCESS_CONTEXTS", "sortable": false },

            {
                "mData": "REPROCESS_CONTEXT_DESCRIPTIONS", "sortable": false
            },

            {
                "mData": "CREATE_DATE_TIME"
            },
            {
                "mData": "REQUIRED_ACTION", "sortable": false
            },
            {
                "mData": "TAKEN_ACTION_STATUS", "sortable": false
            },
            {
                "mData": "TAKEN_ACTION_DATE_TIME", "sortable": false
            },
            { "mData": "REPROCESSED_BY", "sortable": false },
            { "mData": "MES_ID" },

        ],
        "aoColumnDefs": [{
            "targets": 0,
            "bSortable": false, "sortable": false,
            "mRender": function (data, type, full, meta) {
                $('#imgselect').attr("src", "/images/deselect_multiple.gif");
                return '<input type="checkbox" class="chk_reprocess" onclick="checkboxclick()"  name="chk_reprocess" value=' + data + '/>';
            }
        }],

    });
    $("#tblPagingTable_processing").css({ "margin-top": "-70px" });


}
var BindDataTable_ignor_reprocess = function (response) {

    var identifier = $('#txtIDENTIFIER').val();
    var fromdate, todate;
    var selinterfaceValue = $('#ddlInterface').val();
    var selProjectValue = $('#ddlProject').val();
    var selactionValue = $('#ddlAction').val();

    FillInterfaceDropDown();
    FillProjectKeyDropDown();

    fromdate = $('#fromDate').val(), todate = $('#endDate').val()
    $('#tblPagingTable tbody').empty();
    var urlParam = 'identifier=' + identifier + '&reprocess_context=' + $('#txtREPROCESS_CONTEXTS').val() + '&reprocess_context_Desc=' + $('#txtREPROCESS_CONTEXT_DESCRIPTIONS').val() + '&reprocess_Req_Msg=' + $('#REPROCESS_REQUEST_MESSAGE').val() + '&fromdate=' + fromdate + '&todate=' + todate + '&Reqaction=' + selactionValue + '&interfacekey=' + selinterfaceValue + '&project=' + selProjectValue;

    $("#tblPagingTable").DataTable({
        'processing': true,
        'language': {
            'loadingRecords': '&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;',
            'processing': '<span style="color :green;font-weight:bold;margin-top:50px;Font-size:16px">Loading...</span>'
        },
        "bServerSide": true,
        searching: false, "sortable": false,
        "sAjaxSource": "/Reprocess/GetProject?" + urlParam,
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

            { "mData": "Project", "sortable": false },
            { "mData": "KEY" },
            { "mData": "IDENTIFIER" },


            { "mData": "REPROCESS_CONTEXTS", "sortable": false },

            {
                "mData": "REPROCESS_CONTEXT_DESCRIPTIONS", "sortable": false
            },

            {
                "mData": "CREATE_DATE_TIME"
            },
            {
                "mData": "REQUIRED_ACTION", "sortable": false
            },
            {
                "mData": "TAKEN_ACTION_STATUS", "sortable": false
            },
            {
                "mData": "TAKEN_ACTION_DATE_TIME", "sortable": false
            },
            { "mData": "REPROCESSED_BY", "sortable": false },
            { "mData": "MES_ID" },
        ],
        "aoColumnDefs": [{

            "bSortable": false, "sortable": false,
            "mRender": function (data, type, full, meta) {


                return '<input type="text" value=' + data + '/>';
            }
        }],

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
    $("#ddlInterface").find('option').not(':first').remove();
    $.ajax({
        type: "POST",
        url: '/Reprocess/GetInterface',
        data: {

            // fromdate: '2021-01-01', todate: '2021-01-20',
            fromdate: $('#fromDate').val(), todate: $('#endDate').val(), Reqaction: $('#ddlAction').val()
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

        }
    });
}
function FillProjectKeyDropDown() {

    var selProjectValue = $('#ddlProject').val();
    $("#ddlProject").find('option').not(':first').remove();
    $.ajax({
        type: "POST",
        url: '/Reprocess/GetProjectKey',
        data: {

            // fromdate: '2021-01-01', todate: '2021-01-20',
            fromdate: $('#fromDate').val(), todate: $('#endDate').val()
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

        }
    });
}

$('#imgselect').click(function () {

    var images = $(this).attr('src');
    if (images == "/images/deselect_multiple.gif") {
        $(this).attr("src", "/images/select_multiple.gif");
        $('input:checkbox').prop('checked', true);
    }
    if (images == "/images/select_multiple.gif") {
        $('input:checkbox').prop('checked', false);
        $(this).attr("src", "/images/deselect_multiple.gif");
    }
});

$('#btnReprocess').click(function () {
    var Currentfromdate, Currenttodate;
    Currentfromdate = $('#fromDate').val(), Currenttodate = $('#endDate').val();

    $('#imgselect').attr("src", "/images/deselect_multiple.gif");
    var programming = $("input[name='chk_reprocess']:checked").map(function () {
        return this.value.replace("/", "");
    }).get().join(', ');

    if (!programming) {
        alert("Please select atleast one checkbox");
    }
    else {

        var confirmationmessage = "Are you sure you want to reprocess this identifier " + programming;
        if (!confirm(confirmationmessage)) {

            resetCheckbox();
            // !confirm == the user did not confirm. Therefore stop the form submission.
            event.preventDefault(); // --> This stops the form submit from happening.

        } else {

            $("#dvOverlay").show();

            // The user agreed. There is no else block needed, then normal form submission may occur.
            $.ajax({
                type: "POST",
                url: '/Reprocess/Reprocess_identifier',
                data: { Identifiers: programming },
                //dataType: 'json',   
                success: function (response) {

                    if (response.success) {
                        //alert(response.responseText);
                        $('#successModalMessage').modal('show');
                        $('#successMsg').html(response.responseText);

                        $('#fromDate').val(Currentfromdate);
                        $('#endDate').val(Currenttodate);
                        NewSearch();
                    }
                    else {
                        alert(response.responseText);
                    }
                    $("#dvOverlay").hide();
                    resetCheckbox();

                },
                error: function (data) {
                    alert("Error " + data.d.toString());
                    $("#dvOverlay").hide();
                    resetCheckbox();
                }
            });
        }
    }

});

$('#btnIgnore').click(function () {

    var Currentfromdate, Currenttodate;
    Currentfromdate = $('#fromDate').val(), Currenttodate = $('#endDate').val();

    $('#imgselect').attr("src", "/images/deselect_multiple.gif");
    var programming = $("input[name='chk_reprocess']:checked").map(function () {
        return this.value.replace("/", "");
    }).get().join(', ');

    if (!programming) {
        alert("Please select atleast one checkbox");
    }
    else {

        var confirmationmessage = "Are you sure you want to ignore this identifier " + programming;
        if (!confirm(confirmationmessage)) {

            resetCheckbox();
            // !confirm == the user did not confirm. Therefore stop the form submission.
            event.preventDefault(); // --> This stops the form submit from happening.

        } else {

            $("#dvOverlay").show();
            // The user agreed. There is no else block needed, then normal form submission may occur.
            $.ajax({
                type: "POST",
                url: '/Reprocess/Ignore_identifier',
                data: { Identifiers: programming },
                //dataType: 'json',   
                success: function (response) {

                    if (response.success) {
                        //alert(response.responseText);
                        $('#successModalMessage').modal('show');
                        $('#successMsg').html(response.responseText);

                        $('#fromDate').val(Currentfromdate);
                        $('#endDate').val(Currenttodate);
                        NewSearch();
                    }
                    else {
                        alert(response.responseText);
                    }
                    $("#dvOverlay").hide();
                    resetCheckbox();

                },
                error: function (data) {
                    alert("Error " + data.d.toString());
                    $("#dvOverlay").hide();
                    resetCheckbox();
                }
            });
        }
    }
});

function checkboxclick() {

    var totalcheckbox = $('.chk_reprocess').length;

    var checkedcnt = 0;
    $("input:checkbox[class=chk_reprocess]:checked").each(function () {
        checkedcnt = checkedcnt + 1
    });
    if (totalcheckbox == checkedcnt) {
        $('#imgselect').attr("src", "/images/select_multiple.gif");
    }
    else {
        $('#imgselect').attr("src", "/images/deselect_multiple.gif");
    }
}

function resetCheckbox() {
    $(".chk_reprocess").prop("checked", false);
    $('#imgselect').attr("src", "/images/deselect_multiple.gif");

}

function fn_ShowLargeText(modal_title, modal_body) {
    var textstr = "";
    if (modal_body.includes(")(")) {
        var result1 = modal_body.replaceAll(')(', ')*(').split('*');
        for (var i = 0; i < result1.length; i++) {
            textstr += result1[i] + "</br>";
        }
    }
    else {
        var result2 = modal_body.replaceAll('.(', '.&(').split('&');
        for (var i = 0; i < result2.length; i++) {
            textstr += result2[i] + "</br>";
        }
    }

    $(".modal-title").text(modal_title);
    $(".modal-body").html(textstr);
    $("#modalLargeText").modal("show");
}

/*----Hide the building Codes modal-----*/
function fn_CloseLargeText() {
    $(".modal-title").text('');
    $(".modal-body").text('');
    $("#modalLargeText").modal("hide");
}
function fn_MesDetails(mesid) {
    $(".modal-title").text('');
    $(".modal-body").text('');

    fn_ShowMesDetails(mesid);
    $("#dvMesDetails").text('');
    $("#hdMesID").text(mesid);
    $("#modalMesDetails").modal("show");


   // alert(mesid)
}
function fn_CloseMesDetails() {
    $(".modal-title").text('');
    $(".modal-body").text('');
    $("#modalMesDetails").modal("hide");
}
/*----Get Role Master-----*/




function fn_ShowMesDetails(mesid) {


    $('#dvMesDetails').html('')
    var table = "<table class='table table-striped' style='margin-top: 20px'>"
    table += "<thead style='background: #58595b;color: white;'><tr><th>IDENTIFIER</th><th>KEY</th><th>STATUS</th><th>MES_PAYLOAD</th></tr></thead>"
    $.ajax({
        type: "POST",
        url: '/Reprocess/ShowMesDetails',
        data: { mesid: mesid },
        success: function (data) {

            if (data.length > 0) {
                table += "<tbody>"
                for (var i = 0; i < data.length; i++) {

                    table += "<tr><td>" + data[i].IDENTIFIER + "</td><td>" + data[i].KEY + "</td><td>" + data[i].STATUS + "</td><td>" + data[i].MES_PAYLOAD + "</td></tr>"
                }

                table += "</tbody>"
            } else {

                table += "<tr><td colspan='4' style='text-align:center'>No record found<td></tr>";
            }
            $('#dvMesDetails').html(table)

        }
    });
}
