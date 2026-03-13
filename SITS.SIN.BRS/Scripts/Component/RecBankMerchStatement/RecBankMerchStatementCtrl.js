app.controller('RecBankMerchStatementCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {
    $scope.SelectedBank = null;
    $scope.listbankAccount = [];
    $scope.RecFromDate = "";
    $scope.RecToDate = "";
    $scope.RecMatchUnmatchTnxList = [];
    $scope.SelectedMatchStatus = null;
    $scope.listMatchStatus = [{ ID: "3", StatusDesc: "All" }, { ID: "1", StatusDesc: "Match" }, { ID: "2", StatusDesc: "UnMatch" }];
    $scope.IsPanelView = false;
    $scope.RecMatchUnmatchFilterList = [];
    $scope.submitted = false;
    $scope.init = function () {
        $scope.GetBankMasterList();
    }

    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchStatement/GetBankMasterList",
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

    $scope.GetRecBankMerchantDetails = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchStatement/GetRecMatchUnmatchTransactions",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID, RecFromDate: $scope.RecFromDate, RecToDate: $scope.RecToDate },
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
            }

        });
        post.error(function (data, status) {
            $scope.MSGAlert("", "Get Data Faild !", false, "red", "btn-red");
        });
    }

    $scope.ValidateAndProcess = function () {
        if ($filter('filter')($scope.RecMatchUnmatchTnxList, { IsSelected: true }).length === 0) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.ManualUpdateTransactions();
        }
    }



 $scope.IsOngoingMerchantMatching = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchStatement/IsOngoingMerchantMatching",
            dataType: 'json',
            data: {bankID: $scope.SelectedBank.ID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.UpdateBankMerchantStatement();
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

    $scope.ManualUpdateTransactions = function () {
        $scope.submitted = true;
        $scope.FilteredUnMatchedList = $filter('filter')($scope.RecMatchUnmatchTnxList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchStatement/ManualUpdateTransactions",
            dataType: 'json',
            data: { listTnxUnmatch: $scope.FilteredUnMatchedList},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.submitted = false;
                $scope.GetRecBankMerchantDetails();
            }
            else {
                $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

        });

    }

    $scope.UnmatchClick = function (index) {
        var TransactionUnmatchStatus = $scope.RecMatchUnmatchTnxList[index];
        if (TransactionUnmatchStatus.TblBankMerchantStatement.STATUS === 1000) {
            TransactionUnmatchStatus.TblBankMerchantStatement.STATUS = 1010;
            }
    }

    $scope.UpdateBankMerchantStatement = function () {
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchStatement/UpdateBankMerchantStatementMaching",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID, RecFromDate: $scope.RecFromDate, RecToDate: $scope.RecToDate },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.submitted = false;
                $scope.MSGAlert("", "Process has been Completed Successfully !", false, "green", "btn-green");
                $scope.ClearForm();
                //$scope.GetRecBankMerchantDetails();
            }
            else {
                $scope.submitted = false;
                $scope.MSGAlert("", "No Data Found !", false, "red", "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

        });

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


    $scope.ValidatAndGetMatchUnmatchData = function () {
         $scope.submitted = true;
        switch ($scope.FormValidateRecBankMerchant()) {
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
                    "Please Select Reconcilation From date !",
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
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateRecBankMerchant = function () {
        if ($scope.SelectedBank == null) {
            return 1;
        }
        if ($scope.RecFromDate == "") {
            return 2;
        }
        if ($scope.RecToDate == "") {
            return 3;
        }
        if ($scope.RecToDate < $scope.RecFromDate ) {
            return 4;
        }
        var endDay = new Date($scope.RecToDate);
        var startDay = new Date($scope.RecFromDate);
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
        $scope.RecFromDate = "";
        $scope.RecToDate = "";
        //$scope.GetBankMasterList();
        //$scope.RecMatchUnmatchTnxList = [];
        //$scope.IsPanelView = false;
    }

    $scope.TnxTypeChange = function (id) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchStatement/GetRecMatchUnmatchTransactions",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID, RecFromDate: $scope.RecFromDate, RecToDate: $scope.RecToDate },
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
                $scope.RecMatchUnmatchFilterList = $scope.RecMatchUnmatchTnxList;
                $scope.IsPanelView = true;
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