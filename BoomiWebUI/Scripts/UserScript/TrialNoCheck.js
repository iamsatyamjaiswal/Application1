$(document).ready(function () {
   
    $("#btnSearch").click(function () {

        if ($('#txtTRIALNO').val() == '') {
            alert("Please enter identifier");
            return false;
        }
        searchTrialno();
    })
    $("#dvOverlay").hide();
 });

function searchTrialno() {
    $('#rowhideing').css('display', 'block');
    $('#dvtabletrial').html('')
    var table = "<table class='table table-striped'>"
    table += "<thead style='background: #58595b;color: white;'><tr><th>IDENTIFIER</th><th>KEY</th><th>TRANSACTION_ID</th><th>MES_ID</th><th>TRANSACTION_IN_TIME</th><th>MES_PAYLOAD</th></tr></thead> "
    $.ajax({
        type: "POST",
        url: '/TrailNo/GetTrialNoDetail',
        beforeSend: function () { $("#dvOverlay").show(); },
        data: { identifier: $('#txtTRIALNO').val() },
        success: function (data) {
            if (data.length > 0) {
               
                table += "<tbody>"
                for (var i = 0; i < data.length; i++)
                {
                    
                    table += "<tr><td>" + data[i].IDENTIFIER + "</td><td>" + data[i].KEY + "</td><td>" + data[i].TRANSACTION_ID + "</td><td>" + data[i].MES_ID + "</td><td>" + data[i].TRANSACTION_IN_TIME + "</td><td>" + data[i].MES_PAYLOAD + "</td></tr>"
                }
                
                table += "</tbody>"
                $("#dvOverlay").hide();
            }

            else {
                $("#dvOverlay").hide();
                table += "<tr><td colspan='5' style='text-align:center'>No record found<td></tr>";
            }
            $('#dvtabletrial').html(table)

        }
    });
}


//var table = "<table class=\"table table-bordered table - condensed table - hover table - striped\">< thead ><tr><th>Id</th><th>Name</th><th>City</th><th>Address</th></tr></thead ><tbody></tbody></table >"