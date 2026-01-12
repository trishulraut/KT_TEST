$(document).ready(function () {
    $("span").css("font-weight", "bold");
    GetEmpData();
});

$(document).on('input', '.years', function () {
    var value = $(this).val();
    if (!/^\d{0,5}(\.\d{0,2})?$/.test(value)) {
        $(this).val(value.slice(0, -1));
    }
});
$(document).on('input', '#txtEmpnumber', function () {
    var value = $(this).val();
    if (!/^\d{0,10}?$/.test(value)) {
        $(this).val(value.slice(0, -1));
    }
});

var EmpExpericeDetaila = function () {

    $("#expGrid tbody").append(`
          <tr>
            <td><input class='form-control company' placeholder="e.g. Rahul Sharma" /></td>
            <td><input class='form-control start'  type="date"placeholder="e.g. 05-05-2012"/></td>
            <td><input class='form-control end'  type="date"placeholder="e.g. 05-05-2022"/></td>
            <td><input class='form-control years'  placeholder="e.g. 10.6" /></td>
            <td><button class='btn btn-lg btn-danger remove'>X</button></td>
          </tr>
        `);
}

$("#btnReport").click(function () {
    Report();
    $("#reportModal").modal("show");
})
$("#btnAddExp").click(function () {
    EmpExpericeDetaila();
});

$(document).on("click", ".remove", function () {
    $(this).closest("tr").remove();
});

$(document).on("change", ".start", function () {
    $(this).closest('tr').find(".end").val("");
});

$(document).on("change", ".end", function () {
    var startDate = $(this).closest('tr').find(".start").val();
    var endDate = $(this).val();
    var start = new Date(startDate);
    var end = new Date(endDate);
    if (start > end) {
        alert("Start Date cannot be greater than End Date!");
        $(this).val("");
    }
});

$("#btnAdd").click(function () {
    ClearData();
    $("#expGrid tbody").empty();
    $("#EmployeeId").val(0);
    EmpExpericeDetaila();
    $("#empModal").modal("show");
});

$("#btnSave").click(function () {
    SaveEmpData();
});

var SaveEmpData = function () {
    if ($("#txtEmpName").val().trim() == "") {
        alert("Please Enter Name")
        return false;
    }
    if ($("#txtEmpcity").val().trim() == "") {
        alert("Please Enter City")
        return false;
    }
    if ($("#txtEmpemail").val().trim() == "") {
        alert("Please Enter Email")
        return false;
    }
    if ($("#txtEmpDob").val().trim() == "") {
        alert("Please Enter Date of Birth")
        return false;
    }
    if ($("#txtEmpnumber").val().trim() == "") {
        alert("Please Enter Number")
        return false;
    }

    var regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!regex.test($("#txtEmpemail").val())) {
        alert("Please enter a valid Email");
        $("#txtEmpemail").focus();
        return false;
    }

    if ($("#txtEmpnumber").val().length != 10) {
        alert("Please Enter valid Number")
        return false;
    }

    var Experience = [];
    $("#expGrid tbody tr").each(function () {
        Experience.push({
            CompanyName: $(this).find(".company").val(),
            StartDate: $(this).find(".start").val(),
            EndDate: $(this).find(".end").val(),
            YearofExperince: $(this).find(".years").val(),
            ExperienceId: $(this).find("[id^='hdnexperid']").val()
        });
    });

    if (Experience.length == 0) {
        alert("Please Enter Experince Details")
        return false;
    }
    if (Experience.filter(c => c.CompanyName == "").length != 0) {
        alert("Please Enter CompanyName")
        return false;
    }
    if (Experience.filter(c => c.StartDate == "").length != 0) {
        alert("Please Select StartDate")
        return false;
    }
    if (Experience.filter(c => c.EndDate == "").length != 0) {
        alert("Please Select EndDate")
        return false;
    }
    if (Experience.filter(c => c.YearofExperince == "").length != 0) {
        alert("Please Enter Year of Experince")
        return false;
    }


    var obj = {
        EmployeeId: $("#EmployeeId").val(),
        Name: $("#txtEmpName").val(),
        City: $("#txtEmpcity").val(),
        Email: $("#txtEmpemail").val(),
        DateofBrith: $("#txtEmpDob").val(),
        ContactNo: $("#txtEmpnumber").val(),
        EmpExperience: Experience
    };
    console.log(obj);
    $.ajax({
        url: "/EmployeeDetails/SaveEmpDetails",
        type: "POST",
        data: JSON.stringify(obj),
        contentType: "application/json",
        success: function (res) {
            alert(res);
            if (res == "Added Successfully" || res == "Updated Successfully") {
                ClearData();
                GetEmpData();
                $("#empModal").modal("hide");
            }
        }
    });
}

var GetEmpData = function () {
    $.ajax({
        url: "/EmployeeDetails/GetEmpData",
        type: "GET",
        success: function (res) {
            $('#empTable').DataTable().destroy();
            $("#empTable tbody").empty();
            $.each(res, function (i, emp) {
                var html = `<tr>
                    <td>${emp.Name}</td>
                    <td>${emp.City}</td>
                    <td>${emp.Email}</td>
                    <td>${emp.ContactNo}</td>
                    <td>${emp.DateofBrith}</td>
                    <td>
                        <button class="btn btn-info btn-lg" onclick="EditEmployee(${emp.EmployeeId})">Edit</button>
                        <button class="btn btn-danger btn-lg" onclick="DeleteEmployee(${emp.EmployeeId})">Delete</button>
                    </td>
                </tr>`;
                $("#empTable tbody").append(html);
            });
            $('#empTable').DataTable({
                searching: true,
                paging: true,
                ordering: true,
                destroy: true
            });
        }
    });
}

var EditEmployee = function (id) {

    $.ajax({
        url: "/EmployeeDetails/GetEmployeeById?empId=" + id,
        type: "GET",
        success: function (res) {
            $("#empModal").modal("show");
            $("#EmployeeId").val(id);
            $("#txtEmpName").val(res.Name);
            $("#txtEmpcity").val(res.City);
            $("#txtEmpemail").val(res.Email);
            $("#txtEmpDob").val(res.DateofBrith);
            $("#txtEmpnumber").val(res.ContactNo);
            $("#expGrid tbody").empty();
            $.each(res.EmpExperience, function (i, ex) {
                $("#expGrid tbody").append(`
                        <tr>
                        <td><input type="hidden" value="${ex.ExperienceId}" id="hdnexperid"/><input class='form-control company'  value="${ex.CompanyName}" placeholder="e.g. Rahul Sharma" /></td>
                        <td><input class='form-control start' value="${ex.StartDate}"  type="date"placeholder="e.g. 05-05-2012"/></td>
                        <td><input class='form-control end'  value="${ex.EndDate}" type="date"placeholder="e.g. 05-05-2022"/></td>
                        <td><input class='form-control years' value="${ex.YearofExperince}"  placeholder="e.g. 10.6" /></td>
                        <td><button class='btn btn-lg btn-danger remove'>X</button></td>
                        </tr>
                        `);
            });

        }
    });

}

var ClearData = function () {
    $("#EmployeeId").val(0);
    $("#txtEmpName").val("");
    $("#txtEmpcity").val("");
    $("#txtEmpemail").val("");
    $("#txtEmpDob").val("");
    $("#txtEmpnumber").val("");
    $("#expGrid tbody").empty();
    EmpExpericeDetaila();
}

$("#btnClear").click(function () {
    $("#EmployeeId").val(0);
    $("#txtEmpName").val("");
    $("#txtEmpcity").val("");
    $("#txtEmpemail").val("");
    $("#txtEmpDob").val("");
    $("#txtEmpnumber").val("");
    $("#expGrid tbody").empty();
    EmpExpericeDetaila();
})

function DeleteEmployee(id) {
    if (confirm("Are you sure you want to delete this record?")) {
        $.ajax({
            url: "/EmployeeDetails/DeleteEmployee?empId=" + id,
            type: "Get",
            success: function (res) {
                alert(res);
                GetEmpData();
            }
        });
    }

}
function Report() {

    $.ajax({
        url: "/EmployeeDetails/GetReport",
        type: "Get",
        success: function (res) {

            $("#Reporttable tbody").empty();

            $.each(res, function (i, emp) {

                var row = `<tr>
                <td>${emp.EmployeeName}</td>
                <td>${emp.EmployeeCity}</td>
                <td>${emp.Email}</td>
                <td>${emp.ContactNo}</td>
                <td>${emp.dob}</td>
                <td>${emp.CompanyName}</td>
                <td>${emp.startDate}</td>
                <td>${emp.endDate}</td>
                <td>${emp.YearOfExperience}</td>              
                </tr>`;

                $("#Reporttable tbody").append(row);
            });
        }
    });
}

