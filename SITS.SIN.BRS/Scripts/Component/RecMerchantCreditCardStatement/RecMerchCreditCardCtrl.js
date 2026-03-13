app.controller('RecMerchCCStatementCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedBank = null;
    $scope.listbankAccount = [];
    $scope.RecDate = "";
    $scope.RecToDate = "";
    $scope.IsPanelView = false;
    $scope.SelectedMatchStatus = null;
    $scope.listMatchStatus = [{ ID: "3", StatusDesc: "All" }, { ID: "1", StatusDesc: "Match" }, { ID: "2", StatusDesc: "UnMatch" }];
    $scope.RecMatchUnmatchTnxList = [];
    $scope.RecMatchUnmatchFilterList = [];
    $scope.submitted = false;
    $scope.init = function () {
        $scope.GetBankMasterList();
    }

    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardStatement/GetBankMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listbankAccount = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }


 $scope.IsOngoingMerchantMatching = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardStatement/IsOngoingMerchantMatching",
            dataType: 'json',
            data: {bankID: $scope.SelectedBank.ID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.UpdateMerchantCCTransactions();
            }
            else {

                $scope.MSGAlert("",
                    "Please try again later. A matching process is ongoing.",
                    false,
                    "red",
                    "btn-red");
                 $scope.submitted = false;
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
        });

    }

    $scope.UpdateMerchantCCTransactions = function () {
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardStatement/UpdateMerchantCCTransactions",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID, RecDate: $scope.RecDate, RecToDate: $scope.RecToDate },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.submitted = false;
                $scope.MSGAlert("", "Process has been Completed Successfully !", false, "green", "btn-green");
                $scope.ClearForm();
            }
            else {
                $scope.submitted = false;
                $scope.MSGAlert("", "No Data Found !", false, "red", "btn-red");
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Get Data Faild !", false, "red", "btn-red");
        });
    }

    $scope.TnxTypeChange = function (id) {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardStatement/GetRecMatchUnmatchTransactions",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID, RecDate: $scope.RecDate },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.RecMatchUnmatchTnxList = [];
            $scope.RecMatchUnmatchTnxList = response.data;
            if (response.data.length === 0) {
                $scope.IsPanelView = false;
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
            }
            else {
                $scope.IsPanelView = true;
                $scope.RecMatchUnmatchFilterList = $scope.RecMatchUnmatchTnxList;

                if (id == 1) {

                    $scope.RecMatchUnmatchTnxList = $filter('filter')($scope.RecMatchUnmatchFilterList, { MatchStatus: id });
                    $scope.IsPanelView = true;
                }
                if (id == 2) {

                    $scope.RecMatchUnmatchTnxList = $filter('filter')($scope.RecMatchUnmatchFilterList, { MatchStatus: id });
                    $scope.IsPanelView = true;
                }
                if (id == 3) {

                    $scope.IsPanelView = true;
                }
            }

        });
        post.error(function (data, status) {
            $scope.MSGAlert("", "Get Data Faild !", false, "red", "btn-red");
        });


    }

    $scope.ValidatAndGetMatchUnmatchData = function () {

       $scope.submitted = true;
        switch ($scope.FormValidateRecCreditCardMerchant()) {
            case 0:
                $scope.ReserveTransActionsCheck();
                break;
            case 1:
                $scope.submitted = false;
                $scope.MSGAlert("",
                    "Please Select a Bank !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 2:
                $scope.submitted = false;
                $scope.MSGAlert("",
                    "Please Select Reconcilation date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.submitted = false;
                $scope.MSGAlert("",
                    "Please Select Reconcilation To date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4: 
                $scope.submitted = false;
                $scope.MSGAlert("",
                    "From Date and To Date Not Valid !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.submitted = false;
                $scope.MSGAlert("",
                    "Maximum Date Duration Should be 5 Days !",
                    false,
                    "red",
                    "btn-red")

        }
    }

    $scope.ReserveTransActionsCheck = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/ReserveTransActionsCheck",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.IsOngoingMerchantMatching();
            }
            else {

                $scope.MSGAlert("",
                    "Please Try Again Later, Outo Process is Ongoing!",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
        });

    }


    $scope.FormValidateRecCreditCardMerchant = function () {
        if ($scope.SelectedBank == null) {
            return 1;
        }
        if ($scope.RecDate == "") {
            return 2;
        }
        if ($scope.RecToDate == "") {
            return 3;
        }
        if ($scope.RecToDate < $scope.RecDate) {
            return 4;
        }
        var endDay = new Date($scope.RecToDate);
        var startDay = new Date($scope.RecDate);
        var duration = endDay - startDay;
        var diffDate = (endDay - startDay) / (1000 * 60 * 60 * 24);
        var days = Math.round(diffDate);
        if (days > 5) {
            return 5;
        }
        return 0;
    }

    $scope.ClearForm = function () {
        $scope.SelectedBank = null;
        $scope.fromDate = "";
        $scope.GetBankMasterList();
        $scope.RecMatchUnmatchTnxList = [];
        $scope.RecMatchUnmatchFilterList = [];
        $scope.IsPanelView = false;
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