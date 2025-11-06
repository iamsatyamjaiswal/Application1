
    $(document).ready(function () {
        $("#input-file").change(function () {
            var fileExtension = ['txt'];
            if ($.inArray($(this).val().split('.').pop().toLowerCase(), fileExtension) == -1) {
                alert("Only formats are allowed : " + fileExtension.join(', '));
                $(this).val(null);
            }
            else if ($(this)[0].files[0].size <= 0) {
                alert("Uploaded file is empty");
                $(this).val(null);
            }
        });
    $("#btnUploadFile").click(function () {
            if ($('#input-file')[0].files[0] === undefined) {
        alert("Please upload file");
    return false
            }

    var fileUpload = $('#input-file').get(0);
    var files = fileUpload.files;
    var formData = new FormData();
    formData.append("destination", $("input[name='ChooseDestination']:checked").val());
    formData.append("formFile", files[0]);
    $.ajax({
        type: "POST",
    url: "/WebUi/WebUploadFile/PostFileUpload",
    beforeSend: function () {
        $("#dvOverlay").show();
                },
    data: formData,
    dataType: "json",
    contentType: false,
    processData: false,

    success: function (response) {
        $('#input-file').val(null);
    alert(response.statusMessage);
                },
    error: function (error) {
        console.log(error);
                },
    complete: function () {
        $("#dvOverlay").hide();
                },
            });
        });
    })
