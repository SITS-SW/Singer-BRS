app.controller('CreditCardUpload', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {
    $scope.SelectedBank = null;
    $scope.BankMasterList = [];
    $scope.fromDate = "";
    $scope.toDate = "";
    $scope.DocumentTotal = 0;
    $scope.files = [];
    $scope.submitted = false;
    $scope.init = function () {
        $scope.GetBankMasterList();
    };

    $scope.UploadFile = function () {
        $scope.submitted = true;
        var y = document.getElementById("dataFile");
        var formdata = new FormData();
        formdata.append("test", y.files[0]);
        formdata.append("bankID", $scope.SelectedBank.ID);
        formdata.append("fromDate", $scope.fromDate);
        formdata.append("toDate", $scope.toDate);
        formdata.append("DocumentTotal", $scope.DocumentTotal);
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CreditCardStatement/UploadCreditCardStatement",
            dataType: 'json',
            data: formdata,
            headers: { "Content-Type": undefined }
        });
        post.success(function (data, status) {
            if (data.ErrorStatus === 100) {
                $scope.submitted = false;
                var fileElement = angular.element('#dataFile');
                angular.element(fileElement).val(null);
                $scope.ClearForm();
                $scope.MSGAlert("", "file Successfully Uploaded !", false, "green", "btn-green");
            }
            else {
                $scope.submitted = false;
                $scope.MSGAlert("", data.ErrorDescription, false, "red", "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", data.ErrorDescription, false, "red", "btn-red");
        });
    }

    $scope.ValidatAndUploadCC = function () {

        switch ($scope.FormValidateCC_Upload()) {
            case 0:
                $scope.UploadFile();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select a Bank !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 2:
                $scope.MSGAlert("",
                    "Please Select a from date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select a to Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter document total  !",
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
                    "Please Enter Valid Document Total !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateCC_Upload = function () {
        var documentTotalRegex = /-?[0-9]+/;
        var doc = document.getElementById("dataFile");
        if ($scope.SelectedBank == null) {
            return 1;
        }
        if ($scope.fromDate == "") {
            return 2;
        }
        if ($scope.toDate == "") {
            return 3;
        }
        if ($scope.DocumentTotal == null) {
            return 4;
        }
        if (!doc.files[0]) {
            return 5;
        }
        else if (!documentTotalRegex.test($scope.DocumentTotal)) {
            return 6;
        }
        return 0;
    }

    $scope.ClearForm = function () {
        $scope.SelectedBank = null;
        $scope.fromDate = "";
        $scope.toDate = "";
        $scope.DocumentTotal = 0;
    }

    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CreditCardStatement/GetBankMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.BankMasterList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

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