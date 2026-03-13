app.controller('CompanyMasterCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.CompanyName = "";
    $scope.BRNumber = "";
    $scope.TelephoneNo = "";
    $scope.Email = "";
    $scope.Address = "";
    $scope.ISACTIVE = true;
    $scope.ID = 0;
    $scope.Note = "";
    $scope.Submitted = false;

    $scope.SaveCompany = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CompanyMaster/SaveCompany",
            dataType: 'json',
            data: { ID: $scope.ID, CompanyName: $scope.CompanyName, BRNumber: $scope.BRNumber, TelephoneNo: $scope.TelephoneNo, Email: $scope.Email, Address: $scope.Address, Note: $scope.Note, IsActive: activestatus },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.init();
            $scope.MSGAlert("",
                "Company Detail Saved Successfully !",
                false,
                "green",
                "btn-green");

            $scope.ClearForm();
        });
        post.error(function (data, status) {

            $scope.submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }
    $scope.ClearForm = function ()
    {
        $scope.CompanyName = "";
        $scope.BRNumber = "";
        $scope.TelephoneNo = "";
        $scope.Email = "";
        $scope.Address = "";
        $scope.ISACTIVE = true;
        $scope.Note = "";
    }
    $scope.ValidatAndSaveCompany = function () {

        switch ($scope.FormValidateCompanyMaster()) {
            case 0:
                $scope.SaveCompany();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Enter Company Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Enter BR Number !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter Telephone Number !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter Email !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Enter Address !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Enter Valid Contact No !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Please Enter Valid Email !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }


    $scope.FormValidateCompanyMaster = function (actionEvent) {
        var mobileregexp = /^[\s()+-]*([0-9][\s()+-]*){6,20}$/;
        var emailregexp = /^[a-zA-Z0-9.!#$%&’*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/;
        if ($scope.CompanyName == "") {
            return 1;

        }
        if ($scope.BRNumber == "") {
            return 2;
        }
        if ($scope.TelephoneNo == "") {
            return 3;
        }
        if ($scope.Email == "") {
            return 4;
        }

        if ($scope.Address=="")
            return 5;

        if (!mobileregexp.test($scope.TelephoneNo))
            return 6;

        if ($scope.Email !== "" && !emailregexp.test($scope.Email))
            return 7;

        return 0;
    }



    $scope.init = function () {
        var url = window.location.href;
        var type = url.split('/');
        var id = '';
        // alert(type.length);
        if (WebApiBaseUri === "/") {
            if (type.length > 1) {
                id = type[5];
            }
        } else {
            if (type.length > 1) {
                id = type[6];
            }
        }

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CompanyMaster/GetCompanyDetail",
            dataType: "json",
            data: {},
            headers: { "Content-Type": "application/json" }
        });

        post.then(function (response) {
            if (response.data == "") {
                $scope.ID =0;
                $scope.CompanyName = "";
                $scope.BRNumber = "";
                $scope.TelephoneNo = "";
                $scope.Email = "";
                $scope.Address = "";
                $scope.Note = "";
                $scope.Submitted = false;
            }
            else {
                $scope.ID = response.data.ID;
                $scope.CompanyName = response.data.NAME;
                $scope.BRNumber = response.data.BRN;
                $scope.TelephoneNo = response.data.TELEPHONENO;
                $scope.Email = response.data.EMAIL;
                $scope.Address = response.data.ADDRESS;
                $scope.Note = response.data.NOTE;
                if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
                else $scope.ISACTIVE = false;
                $scope.Submitted = false;
            }
          
        });
        post.error(function (data, status) {
            
        });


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

});