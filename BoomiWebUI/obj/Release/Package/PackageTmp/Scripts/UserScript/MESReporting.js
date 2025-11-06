
$(document).ready(function () {
    FillInterfaceKey();
});

function FillInterfaceKey() {
    try {
        $('#ddlInterfaceKey').empty();
        $('#ddlInterfaceKey').append('<option selected = "selected" value="0">---Select Interface Key---</option>');
        $.ajax({
            url: '/MESReporting/FillInterfaceKey',
            contentType: "application/json",
            data: {},
            type: 'GET',
            cache: false,
            beforeSend: function () {

            },
            complete: function () {

            },
            success: function (result) {
                if (result != null) {
                    $(result).each(function (index, value) {
                        $('#ddlInterfaceKey').append('<option value=' + result[index].InterfaceKey + ' text=' + result[index].InterfaceKey + '>' + result[index].InterfaceKey + '</option>');
                    });
                }
            },
            error: function (err) {
                console.log(err);
            }
        });
    } catch (e) {

    }
}

function OnInterfacekeyChange() {

    FillSite($('#ddlInterfaceKey').val());
}

function FillSite(interfacekey) {
    try {
        $('#ddlSite').empty();

        $.ajax({
            url: '/MESReporting/FillSiteName',
            contentType: "application/json",
            data: { interfacekey: interfacekey },
            type: 'GET',
            cache: false,
            beforeSend: function () {

            },
            complete: function () {

            },
            success: function (result) {
                if (result != null) {
                    $(result).each(function (index, value) {
                        $('#ddlSite').append('<option value=' + result[index].PlanName + ' text=' + result[index].PlanName + '>' + result[index].PlanName + '</option>');
                    });
                }
            },
            error: function (err) {
                console.log(err);
            }
        });
    } catch (e) {

    }
}

function DownloadMesReport() {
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
    else if ($('#ddlInterfaceKey').val() == '0') {
        alert('Please select Interface Key ');
    }
    else {
        $("#dvOverlay").show();
        var frmdate = $('#fromDate').val();
        var todate = $('#endDate').val();
        var Errortype = $('#ddlErrorType').val();
        var actionstatus = $('#ddlAction').val()
        var Key = $('#ddlInterfaceKey').val();
        var site = $('#ddlSite').val();
       

        var dl = document.createElement('a');
        dl.setAttribute('href', '/WebUi/MESReporting/DownloadMesReport?fromdate=' + frmdate + '&todate=' + todate + '&errortype=' + Errortype + '&actionstatus=' + actionstatus + '&Key=' + Key + '&site=' + site);
        dl.setAttribute('Run', 'ExportData.xlsx');
        dl.click();
        $("#dvOverlay").hide();

    }
}
function ResetControl() {
   
    $('#fromDate').val('');
    $('#endDate').val('');
    $('#ddlErrorType').val('ALL');
    $('#ddlAction').val('ALL');
    $('#ddlInterfaceKey').val('0');

    $('#ddlSite').val('');
    $('#ddlSite').empty()
}