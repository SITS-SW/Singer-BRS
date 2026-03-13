app.controller('BankStatementUploadCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedBank = null;
    $scope.listbankAccount = [];
    $scope.SelectedRSLPeriod = null;
    $scope.listRSL = [];
    $scope.RunningBalance = 0;
    $scope.UploadDate = "";
    $scope.submitted = false;
    $scope.visibleBalance = false;
    $scope.LastStmtUploadDate = "";
    $scope.OpeningBal = 0;


    $scope.init = function () {
       $scope.GetBankMasterList();
       $scope.GetRSLPeriodList();
    }

    $scope.GetBankMasterList = function() {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankStatementUpload/GetBankMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function(response) {
            $scope.listbankAccount = response.data;
        });
        post.error(function(data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetRSLPeriodList = function() {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankStatementUpload/GetRSLPeriodList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function(response) {
            $scope.listRSL = response.data;
        });
        post.error(function(data, status) {
            $scope.submitted = false;

        });

    }

    $scope.UploadFile = function () {
        $scope.submitted = true;
        var y = document.getElementById("dataFile");
        var formdata = new FormData();
        formdata.append("test", y.files[0]);
        formdata.append("RSL_PeriodID", $scope.SelectedRSLPeriod.ID);
        formdata.append("bankID", $scope.SelectedBank.ID);
        formdata.append("RunningBalance", $scope.RunningBalance);
        formdata.append("UploadDate", $scope.UploadDate);

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankStatementUpload/UploadStatement",
            dataType: 'json',
            data: formdata,
            headers: { "Content-Type": undefined }
        });
        post.success(function(data, status) {
            if (data.ErrorStatus === 100) {
                $scope.submitted = false;
                var fileElement = angular.element('#dataFile');
                angular.element(fileElement).val(null);
                $scope.ClearForm();
                $scope.MSGAlert("", "file Successfully Uploaded !", false, "green", "btn-green");
                
            }
            else {
                $scope.submitted = false;
                $scope.ClearForm();
                $scope.MSGAlert("", data.ErrorDescription, false, "red", "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", data.ErrorDescription, false, "red", "btn-red");
        });
    }


    $scope.ValidatAndUploadBS = function() {

        switch ($scope.FormValidateBS_Upload()) {
            case 0:
                $scope.UploadFile();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select RSL Period !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 2:
                $scope.MSGAlert("",
                    "Please Select a Bank !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select Upload Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter Running Balance !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please select a file before upload !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Enter valid document total amount ! !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }


    $scope.BankChange = function (id) {
        $scope.visibleBalance = false;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankStatementUpload/GetLastStatementUploadDtlls",
            dataType: 'json',
            data: { ID: id },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data != "") {
                $scope.visibleBalance = true;
                $scope.LastStmtUploadDate = response.data.UPLOAD_DATE;
                $scope.OpeningBal = response.data.BALANCE_AMOUNT;
               
            }
            else {
                $scope.visibleBalance = false;
                $scope.LastStmtUploadDate = "";
                $scope.OpeningBal = 0;
            }
        });
        post.error(function (data, status) {

        });
    }

    $scope.FormValidateBS_Upload = function() {

        var documentTotalRegex = /-?[0-9]+/;
        var doc = document.getElementById("dataFile");
        if ($scope.SelectedRSLPeriod === null) {
            return 1;
        }
        if ($scope.SelectedBank === null) {
            return 2;
        }
        if ($scope.UploadDate === "") {
            return 3;
        }
        if ($scope.RunningBalance === null) {
            return 4;
        }
        if (!doc.files[0]) {
            return 5;
        }
        else if (!documentTotalRegex.test($scope.RunningBalance)) {
            return 6;
        }
        return 0;
    }

    $scope.ClearForm = function () {
        $scope.SelectedRSLPeriod = null;
        $scope.SelectedBank = null;
        $scope.UploadDate = "";
        $scope.RunningBalance = 0;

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