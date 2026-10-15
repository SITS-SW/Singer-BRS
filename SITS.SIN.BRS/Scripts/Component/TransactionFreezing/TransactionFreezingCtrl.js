app.controller('TransactionFreezingCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedBank = null;
    $scope.listbankAccount = [];
    $scope.SelectedPaymentMode = null;
    $scope.listPaymentMode = [];
    $scope.SelectedRoles = null;
    $scope.listRoles = [];
    $scope.SelectedRSLPeriod = null;
    $scope.listRSLPeriod = [];
    $scope.FreezeDate = "";
    $scope.CurrentUserId = "";
    $scope.EmployeeType = "";
    $scope.CurrentUserBranch = "";
    $scope.submitted = false;

    $scope.init = function () {


        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Authentication/GetLayoutControlDetail",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });

        post.then(function (response) {

            $scope.CurrentUserId = response.data.UserId;
            $scope.CurrentUserBranch = response.data.EmployeeType;
            if (response.data.length != 0) {
                $scope.GetBankMasterList();
                $scope.GetPaymentModeList();
                //$scope.GetRolesList();
                $scope.GetRSLPeriod();
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
        });
    }

    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionFreezing/GetBankMasterList",
            dataType: 'json',
            data: { department: $scope.CurrentUserBranch },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listbankAccount = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetPaymentModeList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionFreezing/GetPaymentModeList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listPaymentMode = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetRolesList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionFreezing/GetRolesList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listRoles = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetRSLPeriod = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionFreezing/GetRSLPeriod",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listRSLPeriod = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.FormValidateTnxFreezing = function () {
        if ($scope.SelectedBank == null) {
            return 1;
        }
        if ($scope.SelectedPaymentMode == null) {
            return 2;
        }
        if ($scope.CurrentUserBranch == "Tresury") {
            if ($scope.SelectedRSLPeriod == null) {
                return 3;
            }
        }
        if ($scope.CurrentUserBranch == "Finance") {
            if ($scope.FreezeDate == "") {
                return 4;
            }
        }
        return 0;
    }

    $scope.ValidatAndUpdateTnxBooking = function () {

        switch ($scope.FormValidateTnxFreezing()) {
            case 0:
                if ($scope.CurrentUserBranch == "Tresury") {
                    $scope.UpdateTransActionFrezzing();
                }
                else if ($scope.CurrentUserBranch == "Finance") {

                    $scope.UpdateTransActionFrezzingFinance();
                }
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
                    "Please Select Payment Mode !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select RSL Period !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 4:
                $scope.MSGAlert("",
                    "Please Select Freeze Date !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.UpdateTransActionFrezzing = function () {
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionFreezing/ValidateTransactionFreezing",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID, paymentMode: $scope.SelectedPaymentMode.ID, rslPeriodID: $scope.SelectedRSLPeriod.ID, department: $scope.CurrentUserBranch },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == "NOTMCHCOUNT") {
                $scope.submitted = false;
                $scope.ClearForm();
                $scope.MSGAlert("", "All The Data Should be Matched Or Attained Before Freezing!", false, "red", "btn-red");
            }
            if (response.data == "") {
                var post = $http({
                    method: "POST",
                    url: WebApiBaseUri + "TransactionFreezing/UpdateTransactionFreezing",
                    dataType: 'json',
                    data: { bankID: $scope.SelectedBank.ID, paymentMode: $scope.SelectedPaymentMode.ID, rslPeriodID: $scope.SelectedRSLPeriod.ID, department: $scope.CurrentUserBranch },
                    headers: { "Content-Type": "application/json" }
                });
                post.then(function (response) {
                    $scope.submitted = false;
                    $scope.ClearForm();
                    $scope.MSGAlert("", "Transaction Freezing by Tresury Successfully Saved !", false, "green", "btn-green");
                });
                post.error(function (data, status) {
                    $scope.submitted = false;
                    $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

                });
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Validation Failed !", false, "red", "btn-red");

        }); 
    }

    $scope.UpdateTransActionFrezzingFinance = function () {
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionFreezing/UpdateTransactionFreezingFinance",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID, paymentMode: $scope.SelectedPaymentMode.ID, FreezeDate: $scope.FreezeDate, department: $scope.CurrentUserBranch },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.ClearForm();
            $scope.MSGAlert("", "Transaction Freezing by Finance Successfully Saved !", false, "green", "btn-green");
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

        });
    }

    $scope.ClearForm = function () {
        $scope.SelectedBank = null;
        $scope.SelectedPaymentMode = null;
        if ($scope.CurrentUserBranch == "Tresury") {
            $scope.SelectedRSLPeriod = null;
        }
        if ($scope.CurrentUserBranch == "Finance") {
            $scope.FreezeDate = "";
        }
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