
$(document).ready(function () {
    MasterInterfaceKey();

    $("#btnReset").click(function () {
        $("#txtCDSID").val('');
        OnReset();
    })
    //$("#btnSubmit").click(function () {
    //    $("#txtCDSID").val('');
    //$("#dvMasterinterface").val('');
    //   OnSubmit();
    //})
    //dvMasterinterface

});


function ResetControl() {

    $('#fromDate').val('');
    $('#endDate').val('');
    $('#ddlErrorType').val('ALL');
    $('#ddlAction').val('ALL');
    $('#ddlInterfaceKey').val('0');

    $('#ddlSite').val('');
    $('#ddlSite').empty()
}
function NewFunction() {
    //allInterfaceKey();

    checkedInterfaceKey();


}
function MasterInterfaceKey() {
    try {
        $('#dvMasterinterface').html('');
        $.ajax({
            url: '/MESReportingAccess/GetMasterInterfaceKey',
            contentType: "application/json",
            data: { cdsid: $('#txtCDSID').val() },
            type: 'GET',
            success: function (result) {
                if (result != null) {
                    $(result).each(function (index, value) {

                        $('#dvMasterinterface').append('<div class="list col-xs-12 col-md-3"><label class="checkbox-group"><input type="checkbox" id=' + result[index].ID + ' class="cdsfields"><i class="icon"></i><span class="box-highlight"></span> <h6>' + result[index].InterfaceKey + '</h6></label></div>');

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
//function allInterfaceKey() {
//    try {
//        $('#dvMasterinterface').html('');
//            $.ajax({
//                url: '/MESReportingAccess/GetInterfaceKey',
//                contentType: "application/json",
//                data: { cdsid: $('#txtCDSID').val() },
//                type: 'GET',
//                //cache: false,
//                //beforeSend: function () {

//                //},
//                //complete: function () {

//                //},
//                success: function (result) {
//                    if (result != null) {
//                        $(result).each(function (index, value) {

//                            $('#dvMasterinterface').append('<div class="list col-xs-12 col-md-3"><label class="checkbox-group"><input type="checkbox" id=' + result[index].InterfaceKey + ' class="cdsfields"><i class="icon"></i><span class="box-highlight"></span> <h6>' + result[index].InterfaceKey + '</h6></label></div>');

//                        });
//                    }
//                },
//                error: function (err) {
//                    console.log(err);
//                }
//            });
//        } catch (e) {

//        }
//}

function checkedInterfaceKey() {
    OnReset();

    if ($('#txtCDSID').val() === undefined || $('#txtCDSID').val().trim() == "") {
        $("#errorMessage").text("Please enter CDSID");
        $('#errmodal').modal('show');
        return false;
    }

    //alert('checkedInterfaceKey');
    $.ajax({
        type: "POST",
        url: '/MESReportingAccess/BindConfigCheckbox',
        beforeSend: function () {
            $("#dvOverlay").show();
        },
        data: { cdsid: $('#txtCDSID').val() },
        success: function (response) {
            if (response.statusCode == 404) {
                OnReset();
                $("#errorMessage").text(response.data);
                $('#errmodal').modal('show');
            }
            else if (response.data !== undefined && response.data != null && response.data.trim() != "") {
                var config = response.data;
                var configarr = config.split(',').filter(element => {
                    if (element === "")
                        return false;
                    else
                        return true;
                });
                for (var i = 0; i < configarr.length; i++) {

                   
                    $('#' + configarr[i]).prop('checked', true);

                }
            }
            else {
                OnReset();
            }
        },
        complete: function () {
            $("#dvOverlay").hide();
        }
    });
}
function OnSubmit(isconfirm) {
    var chkids = "";
    var a = $('#txtCDSID').val();
    if ($('#txtCDSID').val() === undefined || $('#txtCDSID').val().trim() == "") {
        $("#errorMessage").text("Please enter CDSID");
        $('#errmodal').modal('show');
       // $("#errorMessagess").text("CDSID deleted successfully");
        //$('#Confirmmodal').modal('show');
        return false;

    }
    if (!isconfirm && $(".checklist-wrap").find('input[type=checkbox]:checked').length == 0) {
        $('#Confirmmodal').modal('show');
        //$('#modals').modal('show');

    }
    else {
        $(".checklist-wrap").find('input[type=checkbox]:checked').each(function () {
            chkids = chkids + "'" + $(this).attr("id") + "',";

        });

        /*if (chkids != null && chkids.length > 0) {*/
        chkids = chkids.replace(/,\s*$/, "");
        //sessionStorage.setItem("ConfigureFields", chkids);
        SaveSumbit(chkids);
        




        /*}*/
        //else {
        //    //alert('Please select at least one check box')
        //    $("#errorMessage").text("Please select at least one check box");
        //    $('#errmodal').modal('show');
        //}
    }

}

function SaveSumbit(data) {
    
    $.ajax({
        type: "POST",
        url: '/MESReportingAccess/UpdateConfigField',
        beforeSend: function () {
            $("#dvOverlay").show();
        },

        data: { cdsid: $('#txtCDSID').val(), interfaceIds: data },
        success: function (data) {
            //if (response.statusCode == -101) {
            //    OnSubmit();

            if (data != null && data !== undefined && data.statusCode > 0) {
                $("#txtCDSID").val('');
                OnReset();
                //$("#errorMessagess").text(data.statusMessage);
                //$('#errorMessagess').modal('show');
                $('#modal').modal('show');
                //$("#errorMessagess").text(data.statusMessage);
               // $('#errorMessagess').modal('show');

            }
            else {
                $("#errorMessage").text(data.statusMessage);
                $('#errmodal').modal('show');
                //OnSubmit();
            }


        },


        complete: function () {
            $("#dvOverlay").hide()
        }

    });
}
//function OnSubmit() {
//    var chkids = "";
//    $("input:checkbox[class=cdsfields]:checked").each(function () {
//        chkids = chkids + $(this).attr("id") + ",";
//    });
//    if (chkids != null && chkids.length > 0) {
//        chkids = chkids.replace(/,\s*$/, "");
//        sessionStorage.setItem("ConfigureFields", chkids);


//        $.ajax({
//            type: "POST",
//            url: '/MESReportingAccess/UpdateConfigField',
//            //url: '@Url.Action("UpdateConfigField","Configure")',
//            data: { fields: chkids },
//            success: function (data) {
//                $('#modal').modal('show');
//            }

//        });

//    }
//    else {
//        //alert('Please select at least one check box')
//        $('#errmodal').modal('show');
//    }
//}
function OnReset() {
    $(".checklist-wrap").find('input[type=checkbox]').prop('checked', false);
}
//function OnSubmit() {
//    $(".checklist-wrap").find('input[type=checkbox]').prop('checked', false);
//}

//function GetMasterInterfaceKey() {
//    try {
//        $.ajax({
//            url: '/MESReportingAccess/GetInterfaceKey',
//            contentType: "application/json",
//            data: { cdsid: $('#txtCDSID').val() },
//            type: 'GET',
//            //cache: false,
//            //beforeSend: function () {

//            //},
//            //complete: function () {

//            //},
//            success: function (result) {
//                if (result != null) {
//                    $(result).each(function (index, value) {

//                        $('#dvMasterinterface').append('<div class="list col-xs-12 col-md-3"><label class="checkbox-group"><input type="checkbox" id=' + result[index].InterfaceKey + ' class="cdsfields"><i class="icon"></i><span class="box-highlight"></span> <h6>' + result[index].InterfaceKey + '</h6></label></div>');

//                    });
//                }
//            },
//            error: function (err) {
//                console.log(err);
//            }
//        });
//    } catch (e) {

//    }
//}

//function SearchAd() {
//    var result = "";
//    if ($('#txtCDSID').val() != '') {
//        $('#dvSearchAD').html('')
//        $.ajax({
//            type: "POST",
//            url: '/MESReportingAccess/GetDetails',

//            data: { cdsid: $('#txtCDSID').val() },
//            success: function (data) {
//                if (data) {

//                    result = (data.toString().length);

//                }
//                else {

//                    return false;
//                }

//            }
//        });

//    }
//    else {
//        alert("Please enter CDSID")
//    }
//    return result;
//}
