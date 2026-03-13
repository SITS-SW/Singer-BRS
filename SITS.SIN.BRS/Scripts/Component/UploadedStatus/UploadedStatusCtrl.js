app.controller('UploadedStatusCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedBank = null;
    $scope.SelectedType = null
    $scope.Submitted = false;
    $scope.ActiveBankList = [];
    $scope.DocumentStatusList = [];
    $scope.fromDate = "";
    $scope.toDate = "";
    $scope.itemId = 0;
    $scope.StatementTypeList = [{ id: "1", type: "Bank Statement" }, { id: "2", type: "Merchant Statement" }, { id: "3", type: "Credit Card Statement" }];
    var init = function () {
        $scope.GetActivebankList();

    };

    $scope.GetActivebankList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UploadedStatus/GetActiveBankMaster",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ActiveBankList = [];
            $scope.ActiveBankList = response.data;
           

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
 
    $scope.ClearForm = function () {
        $scope.SelectedBank = null;
        $scope.SelectedType = null
        $scope.Submitted = false;
        $scope.DocumentStatusList = [];
        $scope.fromDate = "";
        $scope.toDate = "";
    }

    $scope.ValidateAndGetStatus = function () {
        switch ($scope.FormValidateUploadedStatus()) {
            case 0:
                $scope.ProcessUploadStatus();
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
                    "Please Select a Statement Type !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select From Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Select To Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Invalid Date Range",
                    false,
                    "red",
                    "btn-red");
                break;

        }
    }

    $scope.ProcessUploadStatus = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UploadedStatus/ProcessUploadStatus",
            dataType: 'json',
            data: { bank: $scope.SelectedBank.ID, type: $scope.SelectedType.type, fromdate: $scope.fromDate, todate: $scope.toDate},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.DocumentStatusList = [];
            $scope.DocumentStatusList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.FormValidateUploadedStatus = function () {
        if ($scope.SelectedBank == null) {
            return 1;

        }
        if ($scope.SelectedType == null) {
            return 2;

        }
        if ($scope.fromDate == "") {
            return 3;

        }
        if ($scope.toDate == "") {
            return 4;

        }
        if (new Date($scope.toDate) < new Date($scope.fromDate)) {
            return 5;

        }
        if (new Date($scope.toDate) > new Date()) {
            return 6;

        }
       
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

    init();
});