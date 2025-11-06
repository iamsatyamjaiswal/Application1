
var isUserExists = false;

/*----Get Role Master-----*/
function fn_ShowRoleMaster() {
    try {
        $('#ddlRoleMaster').empty();
        $('#ddlRoleMaster').append('<option selected = "selected" value="0">---Select Role---</option>');
        $.ajax({
            url: '/AdminRoleMaster/ShowRoleMaster',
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
                        $('#ddlRoleMaster').append('<option value=' + result[index].Role_Id + ' text=' + result[index].Role_Name + '>' + result[index].Role_Name + '</option>');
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

/*----Add/Update User Role-----*/
function fn_AddNewUserRole() {
    try {

        if (fn_FormsControlsValidation() == false) {
            return false;
        }
        else
        {
            var confirmationMsg = "Are you sure you want save record ?"
            var opt = "adduser";
            var ID = 0;
            var SaveValue = $("#btnSubmit").val();
            if (SaveValue == "update") {
                opt = "updateuser";
                ID = $('#hdnID').val();
                //confirmationMsg = "Are you sure you want update record ?"
            }
            var cdsid = $("#txtCDSID").val().trim();
            var role_id = $('#ddlRoleMaster').val();

            //var isConfirm = confirm(confirmationMsg);
            //if (isConfirm) {
            $.ajax(
                {
                    url: '/AdminRoleMaster/AddUser',
                    contentType: "application/json",
                    dataType: "json",
                    data: JSON.stringify({ cdsid: cdsid, role_id: role_id, opt: opt, ID: ID }),
                    type: 'POST',
                    cache: false,
                    beforeSend: function () {
                    },
                    complete: function () {
                    },
                    success: function (result) {
                        if (result.Result == "Y") {
                            $("#myModal").modal("hide");
                            fn_ResetControls();
                            alert(result.Message);
                            location.reload();
                        } else if (result.Result == "E" || result.Result == "N") {
                            alert(result.Message);
                        }
                    },
                    error: function (err) {
                        console.log(err);
                    }
                });
            // }
        }
    } catch (e) {
        console.log(e);
    }
}

/*----Delete User-----*/
function DeleteUser(cdsid){
    try {
        //var cdsid = $("#txtCDSID").val();
        $.ajax({
            url: '/AdminRoleMaster/DeleteUser',
            contentType: "application/json",
            data: JSON.stringify({ cdsid: cdsid }),
            type: 'POST',
            cache: false,
            beforeSend: function () {

            },
            complete: function () {

            },
            success: function (result) {
                if (result.Result == "Y") {
                    alert(result.Message);
                    location.reload();
                }
            },
            error: function (err) {
                console.log(err);
            }
        });
    } catch (e) {

    }
}

/*----Confirmation to delete records-------*/
function fn_DeleteAdminUser(cdsid) {
    var isConfirm = confirm("Are you sure you want delete record (" + cdsid + ") ?");
    if (isConfirm) {
        DeleteUser(cdsid);
    }
}

/*----Add User Role Validation-----*/
function fn_FormsControlsValidation() {
    var flag = true;
    var cdsid = $('#txtCDSID').val().trim();
    if (cdsid == "") {
        alert("Please enter CDSID");
        flag = false;
    }
    else if (cdsid != "" && cdsid.length > 8) {
        alert("CDSID should not be greater than 8 character");
        flag = false;
    }
    else if ($('#ddlRoleMaster').val() == "0") {
        alert("Please select role");
        flag = false;
    }
   
    return flag;
}

/*----Validate the user -Action 1-----*/
function ValidateUser() {
    var SaveValue = $("#btnSubmit").val();

   
    try {
        if (fn_FormsControlsValidation() == false) {
            return false;
        }
        if (SaveValue != "update")
        {
            isUserExists = false;
            var cdsid = $("#txtCDSID").val();
            $.ajax({
                url: '/AdminRoleMaster/ValidateUser',
                contentType: "application/json",
                data: JSON.stringify({ cdsid: cdsid }),
                type: 'POST',
                cache: false,
                beforeSend: function () {

                },
                complete: function () {

                },
                success: function (result) {
                    if (result.Result == "Y") {
                        alert("User already exists");
                        isUserExists = true;
                        return false;
                    }
                    if (!isUserExists) {
                        fn_AddNewUserRole();
                    }
                },
                error: function (err) {
                    console.log(err);
                }
            });
        }
    } catch (e) {

    }
}

/*----Reset Controls-----*/
function fn_ResetControls() {
    $("#txtCDSID").val("");
    $('#ddlRoleMaster').val("0");
    $("#modelTitle").text("Add User");
    $("#hdnID").val(0);
    $("#btnSubmit").val("save");
    $("#txtCDSID").attr("disabled", false);

}

/*----Edit the records-----*/
function fn_EditRecords(cdsid, Role_Id,ID) {
    fn_ResetControls()
    $("#modelTitle").text("Edit User");
    $("#btnSubmit").val("update");
    $("#txtCDSID").val(cdsid);
    $("#txtCDSID").attr("disabled", true);
    $('#ddlRoleMaster').val(Role_Id);
 
    $("#hdnID").val(ID);

    $("#myModal").modal("show");
}


