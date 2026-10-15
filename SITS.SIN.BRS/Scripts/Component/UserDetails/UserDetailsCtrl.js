app.controller('UserDetailsCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.ID = 0;
    $scope.UserId = "";
    $scope.IfsUserName = "";
    $scope.FirstName = "";
    $scope.LastName = "";
    $scope.ContactNo = "";
    $scope.Email = "";
    $scope.Department = "";
    $scope.Designation = "";
    $scope.ISACTIVE = true;
    $scope.Submitted = false;
    $scope.isFetchingUserData = false;
    $scope.Statements = [];
    $scope.SelectedEmpType = null;
    $scope.buttonText = "Save";
    //$scope.SaveUser = function () {
    //    var activestatus = "";
    //    if ($scope.ISACTIVE == true)
    //        activestatus = 1;
    //    else
    //        activestatus = 0;

    //    $scope.Submitted = true;

    //    var post = $http({
    //        method: "POST",
    //        url: WebApiBaseUri + "UserDetails/SaveUserDetails",
    //        dataType: 'json',
    //        data: { ID: $scope.ID, UserId: $scope.UserId, IfsUserName: $scope.IfsUserName, FirstName: $scope.FirstName, LastName: $scope.LastName, ContactNo: $scope.ContactNo, Email: $scope.Email, Department: $scope.Department, Designation: $scope.Designation, IsActive: activestatus},
    //        headers: { "Content-Type": "application/json" }
    //    });
    //    post.then(function (response) {
    //        $scope.submitted = false;
    //        //$scope.init();
    //        if ($scope.ID === 0) {
    //            $scope.MSGAlert("",
    //                "User Detail Saved Successfully !",
    //                false,
    //                "green",
    //                "btn-green");
    //        } else {
    //            $scope.MSGAlert("",
    //                "User Detail Updated Successfully !",
    //                false,
    //                "green",
    //                "btn-green");
    //        }


    //        $scope.ClearForm();
    //    });
    //    post.error(function (data, status) {

    //        $scope.submitted = false;
    //        $scope.MSGAlert("",
    //            "Submit Failed !",
    //            false,
    //            "red",
    //            "btn-red");
    //    });

    //}

    $scope.EmployeeType = [{ Id: 1, Value: "Finance" }, { Id: 2, Value: "Tresury" }, { Id: 3, Value: "Admin" },{ Id: 4, Value: "Branch" }];

    $scope.SaveUser = function () {
        var activestatus = $scope.ISACTIVE ? 1 : 0;
        $scope.Submitted = true;

        // Check if user exists
        var checkUser = $http({
            method: "POST",
            url: WebApiBaseUri + "UserDetails/CheckUserExists",
            dataType: 'json',
            data: { ID: $scope.ID, UserId: $scope.UserId },
            headers: { "Content-Type": "application/json" }
        });

        checkUser.then(function (response) {
            if (response.data.exists) {
                $scope.Submitted = false;
                $scope.MSGAlert("", "User already exists!", false, "red", "btn-red");
            } else {
                // Proceed with saving user
                var post = $http({
                    method: "POST",
                    url: WebApiBaseUri + "UserDetails/SaveUserDetails",
                    dataType: 'json',
                    data: {
                        ID: $scope.ID,
                        UserId: $scope.UserId,
                        IfsUserName: $scope.IfsUserName,
                        FirstName: $scope.FirstName,
                        LastName: $scope.LastName,
                        ContactNo: $scope.ContactNo,
                        Email: $scope.Email,
                        Department: $scope.SelectedEmpType.Value,
                        Designation: $scope.Designation,
                        IsActive: activestatus,
                        ExpDate: $scope.ExpirationDate ? $scope.ExpirationDate : null
                        //$scope.ExpirationDate
                    },
                    headers: { "Content-Type": "application/json" }
                });

                post.then(function (response) {
                    $scope.Submitted = false;
                    if ($scope.ID === 0) {
                        // Check if email failed
                        if (response.data.emailFailed) {
                            $scope.MSGAlert("Warning", response.data.message, false, "orange", "btn-orange");
                        } else {
                            $scope.MSGAlert("Success", response.data.message, false, "green", "btn-green");
                        }
                    } else {
                        if (!response.data.success) {
                            $scope.MSGAlert("Warning", response.data.message, false, "orange", "btn-orange");
                        } else {
                             $scope.MSGAlert("Success", "User Detail Updated Successfully!", false, "green", "btn-green");
                        }
                       
                    }
                    $scope.ClearForm();
                }, function (error) {
                    $scope.Submitted = false;
                    $scope.MSGAlert("Error", "Submit Failed!", false, "red", "btn-red");
                });
            }
        }, function (error) {
            $scope.Submitted = false;
            $scope.MSGAlert("Error", "Error checking user existence!", false, "red", "btn-red");
        });
    }



    $scope.ClearForm = function () {
        $scope.ID = 0;
        $scope.UserId = "";
        $scope.IfsUserName = "";
        $scope.FirstName = "";
        $scope.LastName = "";
        $scope.ContactNo = "";
        $scope.Email = "";
        $scope.Department = "";
        $scope.Designation = "";
        $scope.ISACTIVE = true;
        $scope.ExpirationDate = "";
        $scope.Submitted = false;
        $scope.getUserId = "";
        $scope.isFetchingUserData = false;
        $scope.EmployeeType = [{ Id: 1, Value: "Finance" }, { Id: 2, Value: "Tresury" }, { Id: 3, Value: "Admin" },{ Id: 4, Value: "Branch" }];
        $scope.buttonText = "Save";
    }

    $scope.getUserData = function () {

        $scope.isFetchingUserData = true;//disable userId textbox

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserDetails/GetUserDatailsByUserId",
            dataType: "json",
            data: { userId: $scope.getUserId },
            headers: { "Content-Type": "application/json" }
        });

        post.then(function (response) {
            console.log(response.data);

            if (response.data.USERID === "" || response.data.USERID === null) {
                // Clear previous data
                $scope.ID = 0;
                $scope.UserId = "";
                $scope.IfsUserName = "";
                $scope.FirstName = "";
                $scope.LastName = "";
                $scope.ContactNo = "";
                $scope.Email = "";
                $scope.Department = "";
                $scope.Designation = "";
                $scope.ExpirationDate = "";
                $scope.ISACTIVE = true;
                $scope.isFetchingUserData = false;
                $scope.buttonText = "Save";

                // Show message alert
                $scope.MSGAlert(
                    "",
                    "No Results Found for Given User ID!",
                    false,
                    "red",
                    "btn-red"
                );
            } else {
                // Populate data from response
                $scope.ID = response.data.ID;
                $scope.UserId = response.data.USERID;
                $scope.IfsUserName = response.data.IFSUSERNAME;
                $scope.FirstName = response.data.FIRSTNAME;
                $scope.LastName = response.data.LASTNAME;
                $scope.ContactNo = response.data.CONTACTNO;
                $scope.Email = response.data.EMAIL;
                $scope.SelectedEmpType = $scope.EmployeeType.find(function (item) {
                    return item.Value === response.data.DEPARTMENT;
                });
                 $scope.Designation = response.data.DESIGNATION;
             // $scope.ExpirationDate = parseJsonDate(response.data.EXPIRATIONDATE);
                $scope.ExpirationDate = response.data.EXPIRATIONDATE 
                ? parseJsonDate(response.data.EXPIRATIONDATE) : null;
                // Convert ISACTIVE to boolean
                $scope.ISACTIVE = response.data.ISACTIVE === 1;
                $scope.Submitted = false;
                $scope.buttonText = "Edit";
            }
        }).catch(function (error) {
            // Handle error
            console.error("Error occurred:", error);
        });
    };

    // Helper function to parse the .NET date format
    function parseJsonDate(jsonDate) {
        return new Date(parseInt(jsonDate.substr(6)));
    }


    $scope.ValidatAndSaveUser = function () {

        switch ($scope.FormValidateUserDatails()) {
            case 0:
                $scope.SaveUser();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Enter User Id !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Enter IFS User Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter First Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter Last Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Enter Valid Contact No !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Enter Valid Email!",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Please Enter Department !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 8:
                $scope.MSGAlert("",
                    "Please Enter Designation !",
                    false,
                    "red",
                    "btn-red");
                break;
            //case 9:
            //    $scope.MSGAlert("",
            //        "The expiration date need to be above today's date !",
            //        false,
            //        "red",
            //        "btn-red");
            //    break;
        }
    }

    $scope.FormValidateUserDatails = function (actionEvent) {
        var mobileregexp = /^[0-9]{10}$/;
        var emailregexp = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
        //var mobileregexp = /^[\s()+-]*([0-9][\s()+-]*){6,20}$/;
        //var emailregexp = /^[a-zA-Z0-9.!#$%&’*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/;



        // Get today's date
        var today = new Date();
        today.setHours(0, 0, 0, 0);  // Set the time to midnight to only compare dates

        // Convert $scope.ExpirationDate to a Date object
        var expirationDate = new Date($scope.ExpirationDate);
        expirationDate.setHours(0, 0, 0, 0);  // Set the time to midnight to only compare dates

        if ($scope.UserId == "") {
            return 1;
        }
        if ($scope.IfsUserName == "") {
            return 2;
        }
        if ($scope.FirstName == "") {
            return 3;
        }
        if ($scope.LastName == "") {
            return 4;
        }
        if (!$scope.ContactNo || !mobileregexp.test($scope.ContactNo)) {
            return 5;
        }
        if ($scope.Email !== "" && !emailregexp.test($scope.Email)) {
            return 6;
        }
        if ($scope.SelectedEmpType == null) {
            return 7;
        }
        if ($scope.Designation == "") {
            return 8;
        }

        //if (isNaN(expirationDate.getTime()) || expirationDate <= today) {  // Check if the date is valid and not in the past
        //    return 9;  // Return a new code for expiration date validation failure
        //}

        return 0;
    }


    $scope.MSGAlert = function (msgTitle, msgContent, isRedirectHome, msgType, msgButton) {
        $ngConfirm({
            title: msgTitle,
            icon: 'fa fa-info-circle',
            theme: 'material',
            content: msgContent,
            animation: 'RotateXR',
            type: msgType,
            closeAnimation: 'scale',
            buttons: {
                OK: {
                    btnClass: msgButton,
                    action: function () {
                        if (isRedirectHome)
                            $scope.RedirectToHome();
                        return true;
                    }
                }
            }
        });
    };

    // Convert UserId to uppercase in real-time
    $scope.$watch('UserId', function (newVal, oldVal) {
        if (newVal && newVal !== newVal.toUpperCase()) {
            $scope.UserId = newVal.toUpperCase();
        }
    });

    //$scope.init = function () {
    //    var url = window.location.href;
    //    var type = url.split('/');
    //    var id = '';
    //    // alert(type.length);
    //    if (WebApiBaseUri === "/") {
    //        if (type.length > 1) {
    //            id = type[5];
    //        }
    //    } else {
    //        if (type.length > 1) {
    //            id = type[6];
    //        }
    //    }

    //    //var post = $http({
    //    //    method: "POST",
    //    //    url: WebApiBaseUri + "CompanyMaster/GetCompanyDetail",
    //    //    dataType: "json",
    //    //    data: {},
    //    //    headers: { "Content-Type": "application/json" }
    //    //});

    //    post.then(function (response) {
    //        if (response.data == "") {
    //            $scope.ID = 0;
    //            $scope.CompanyName = "";
    //            $scope.BRNumber = "";
    //            $scope.TelephoneNo = "";
    //            $scope.Email = "";
    //            $scope.Address = "";
    //            $scope.Note = "";
    //            $scope.Submitted = false;
    //        }
    //        else {
    //            $scope.ID = response.data.ID;
    //            $scope.CompanyName = response.data.NAME;
    //            $scope.BRNumber = response.data.BRN;
    //            $scope.TelephoneNo = response.data.TELEPHONENO;
    //            $scope.Email = response.data.EMAIL;
    //            $scope.Address = response.data.ADDRESS;
    //            $scope.Note = response.data.NOTE;
    //            if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
    //            else $scope.ISACTIVE = false;
    //            $scope.Submitted = false;
    //        }

    //    });
    //    post.error(function (data, status) {

    //    });


    //}
});