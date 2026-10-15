app.controller('RecMerchantCCMatchingCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedBank = null;
    $scope.listbankAccount = [];
    $scope.RecFromDate = "";
    $scope.RecToDate = "";
    $scope.SelectedMatchStatus = null;
    $scope.listMatchStatus = [{ ID: "3", StatusDesc: "All" }, { ID: "1", StatusDesc: "Match" }, { ID: "2", StatusDesc: "UnMatch" }];
    $scope.RecMatchUnmatchTnxList = [];
    $scope.RecMatchUnmatchFilterList = [];
    $scope.merchantAmount = 0;
    $scope.SelectedAmount = 0.00;
    $scope.totalAmount = 0;
    $scope.Mcc_Status = 0;
    $scope.TransactionEntity = [];
    $scope.TransactionUnmatchStatus = [];
    $scope.DisableProcess = true;
    $scope.SelectedTotalAmount = 0.00;
    $scope.submitted = false;
    $scope.disableParam = false;

    $scope.init = function () {
        $scope.SelectedAmount = 0.00;
        $scope.SelectedTotalAmount = 0.00;
        $scope.GetBankMasterList();
    }

    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardMatching/GetBankMasterList",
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
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardMatching/GetRecMatchUnmatchTransactions",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID, RecFromDate: $scope.RecFromDate, RecToDate: $scope.RecToDate, MatchStatus: $scope.SelectedMatchStatus.ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.RecMatchUnmatchTnxList = [];
            $scope.RecMatchUnmatchTnxList = response.data;
            if (response.data.length === 0) {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
                $scope.DisableProcess = true;
                $scope.submitted = false;
                $scope.disableParam = false;
            }
            else {
                $scope.DisableProcess = false;
                $scope.submitted = false;
                $scope.disableParam = true;
            }

        });
        post.error(function (data, status) {
            $scope.MSGAlert("", "Get Data Faild !", false, "red", "btn-red");
        });


    }

    $scope.UnmatchClick = function (index) {
        $scope.TransactionUnmatchStatus = $scope.RecMatchUnmatchTnxList[index];
        if ($scope.TransactionUnmatchStatus.TblMerchantCCStatement.MatchStatus == 1015 || $scope.TransactionUnmatchStatus.TblMerchantCCStatement.MatchStatus == 1030) {
            $scope.TransactionUnmatchStatus.TblMerchantCCStatement.MatchStatus = 1025;
            $scope.TransactionUnmatchStatus.TblMerchantCCStatement.ManualUnMatchStatus = 1;
            $scope.TransactionUnmatchStatus.TblMerchantUmatchedStatement = [];
            $scope.TransactionUnmatchStatus.TblMerchantUmatchedStatement = $scope.TransactionUnmatchStatus.TblMerchantStatement;
            for (var i = 0; i < $scope.TransactionUnmatchStatus.TblMerchantUmatchedStatement.length; i++) {
                $scope.Mcc_Status = 1025;
                $scope.TransactionUnmatchStatus.TblMerchantUmatchedStatement[i].MCCMatchStatus = $scope.Mcc_Status;
            }
            $scope.TransactionUnmatchStatus.TblMerchantStatement = null;
            $scope.RecMatchUnmatchTnxList[index] = $scope.TransactionUnmatchStatus;
        }
    }

    $scope.ValidateAndProcess = function () {
        $scope.submitted = true;
        if ($filter('filter')($scope.RecMatchUnmatchTnxList, { IsSelected: true }).length === 0) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");
            $scope.submitted = false; 
        }
        else {
            $scope.IsOngoingMerchantMatching();
        }
    }

 $scope.IsOngoingMerchantMatching = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardMatching/IsOngoingMerchantMatching",
            dataType: 'json',
            data: {bankID: $scope.SelectedBank.ID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.ManualUpdateTransactions();
            }
            else {

                $scope.MSGAlert("",
                    "Please try again later. A matching process is ongoing.",
                    false,
                    "red",
                    "btn-red");
                 $scope.submitted = false;
                $scope.disableParam = false;
                $scope.ClearProcessed();
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
             $scope.disableParam = false;
                $scope.ClearProcessed();
        });

    }

    $scope.ManualUpdateTransactions = function () {
        $scope.FilteredUnMatchedList = $filter('filter')($scope.RecMatchUnmatchTnxList, { IsSelected: true });
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardMatching/ManualUpdateTransactions",
            dataType: 'json',
            data: {bankID: $scope.SelectedBank.ID, listTnxUnmatch: $scope.FilteredUnMatchedList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            if (response.data == true) {
                $scope.disableParam = false;
                $scope.ClearProcessed();
                $scope.MSGAlert("", "Transaction Matching Process has been Completed. !", false, "green", "btn-green");
                //$scope.GetRecBankMerchantDetails();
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

    $scope.FindClick = function (index) {
        $scope.SelectedTotalAmount = 0.00;
        $scope.TransactionUnmatchStatus = [];
        $scope.TransactionEntity = $scope.RecMatchUnmatchTnxList[index];
        if ($scope.TransactionEntity.TblMerchantCCStatement.ManualUnMatchStatus == 1) {

            $scope.TransactionUnmatchStatus[index] = $scope.TransactionEntity;
        }
        $scope.GetSuggestedTransList($scope.TransactionEntity.TblMerchantCCStatement.CCMerchantID, $scope.TransactionEntity.TblMerchantCCStatement.BankMasterID, index, $scope.TransactionEntity.TblMerchantCCStatement.MCCId);

    }

    $scope.GetSuggestedTransList = function (docNo, bankMasterID, index, MCCID) {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardMatching/GetSuggestedTransList",
            dataType: 'json',
            data: { DocumentNo: docNo, BankMasterID: bankMasterID, Index: index, MCCID: MCCID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.MatchingTransactionList = [];
            $scope.MatchingTransactionList = response.data;
            $scope.listFinalUnmatchTnx = [];
            if ($scope.TransactionUnmatchStatus.length > 0) {
                if ($scope.TransactionUnmatchStatus.TblMerchantUmatchedStatement != null > 0) {
                    $scope.TnxUnmatch = $scope.TransactionUnmatchStatus[index]
                    $scope.listFinalUnmatchTnx = $scope.MatchingTransactionList.concat($scope.TnxUnmatch.TblMerchantUmatchedStatement);
                    for (var i = 0; i < $scope.listFinalUnmatchTnx.length; i++) {

                        if ($scope.listFinalUnmatchTnx[i].IsSuggestSelected == true) {
                            $scope.listFinalUnmatchTnx[i].IsSuggestSelected = false;
                        }
                    }
                }
                else {
                    $scope.listFinalUnmatchTnx = $scope.MatchingTransactionList;
                }
            }
            else {
                $scope.listFinalUnmatchTnx = $scope.MatchingTransactionList;
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
        });

    }

    $scope.ClearReservation = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecMerchCreditCardMatching/ClearReservation",
            dataType: 'json',
            data: {},
            async: true,
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data) {
                $scope.TransactionEntity = [];
                $scope.DisableProcess = true;
                $scope.submitted = false;
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.ValidateAndProcessManualMatch = function () {
        if ($filter('filter')($scope.listFinalUnmatchTnx, { IsSuggestSelected: true }).length === 0) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.merchantAmount = 0;
            $scope.totalAmount = 0;
            $scope.FilTeredManualMatchlList = $filter('filter')($scope.listFinalUnmatchTnx, { IsSuggestSelected: true });
            if ($filter('filter')($scope.FilTeredManualMatchlList, { IsSuggestSelected: true }).length > 0) {
                if ($scope.FilTeredManualMatchlList.length > 0) {
                    for (var i = 0; i < $scope.FilTeredManualMatchlList.length; i++) {

                        $scope.merchantAmount = $scope.FilTeredManualMatchlList[i].MerchantAmount;
                        $scope.totalAmount = $scope.totalAmount + $scope.merchantAmount;
                    }
                }
                else {
                    $scope.totalAmount = 0;
                }

            }

            $scope.MCTot = 0;
            $scope.FTot = 0;
           
            $scope.MCTot = $filter('number')($scope.TransactionEntity.TblMerchantCCStatement.CCAmount, 2)
            $scope.FTot = $filter('number')($scope.totalAmount, 2)

            var ValueDif = 0.00;
            ValueDif = ($scope.totalAmount - $scope.TransactionEntity.TblMerchantCCStatement.CCAmount);
            if (ValueDif > 0.05 || ValueDif < -0.05) {
                $scope.MSGAlert("",
                    "Total manual matched amount different should be less than 0.05 !",
                    false,
                    "red",
                    "btn-red");
            }

            else {
                $scope.TransactionEntity.TblMerchantStatement = $scope.FilTeredManualMatchlList;
                if ($scope.TransactionEntity.TblMerchantCCStatement.MatchStatus == 1025 || $scope.TransactionEntity.TblMerchantCCStatement.MatchStatus == 1020) {
                    $scope.TransactionEntity.TblMerchantCCStatement.MatchStatus = 1030;
                    $scope.TransactionEntity.TblMerchantCCStatement.ManualUnMatchStatus = 2;
                    for (var i = 0; i < $scope.TransactionEntity.TblMerchantStatement.length; i++) {
                        $scope.Mcc_Status = 1030;
                        $scope.TransactionEntity.TblMerchantStatement[i].MCCMatchStatus = $scope.Mcc_Status;
                    }
                }
                $('#TransactionModel').modal('hide');
            }

        }
    }

    $scope.ChangeIsSelected = function () {
        $scope.SelectedAmount = 0.00;
        $scope.SelectedTotalAmount = 0.00;
        $scope.FilteredSelectedList = $filter('filter')($scope.listFinalUnmatchTnx, { IsSuggestSelected: true });
        if ($filter('filter')($scope.FilteredSelectedList, { IsSuggestSelected: true }).length > 0) {
            if ($scope.FilteredSelectedList.length > 0) {
                for (var i = 0; i < $scope.FilteredSelectedList.length; i++) {

                    $scope.SelectedAmount = $scope.FilteredSelectedList[i].MerchantAmount;
                    $scope.SelectedTotalAmount = $scope.SelectedTotalAmount + $scope.SelectedAmount;
                }
            }
            else {
                $scope.SelectedTotalAmount = 0;
            }

        }
    }

    window.onbeforeunload = function (event) {
        var confirmationMessage = 'if you leave this page you are going to lose all unsaved changes, are you sure you want to leave?';
        $scope.ClearReservation();
        (event || window.event).returnValue = confirmationMessage;
        return confirmationMessage;
    }

    $scope.ValidatAndGetMatchUnmatchData = function () {
        if ($scope.RecMatchUnmatchTnxList.length > 0) {
            $scope.ReserveMSGAlert();
        }
        else {
            $scope.ValidatAndGetReservedData();
        }

    }

    $scope.ClearButtonClicked = function () {
        if ($scope.RecMatchUnmatchTnxList.length > 0) {
            $scope.ClearMSGAlert();
        }
        else {
            $scope.ClearForm();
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
                $scope.GetRecBankMerchantDetails();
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

    $scope.ValidatAndGetReservedData = function () {

        switch ($scope.FormValidateRecBankMerchant()) {
            case 0:
                $scope.ReserveTransActionsCheck();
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
                    "Please Select a Transaction Type !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select Reconcilation From date !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 4:
                $scope.MSGAlert("",
                    "Please Select Reconcilation To date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "From Date and To Date Not Valid !",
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
        if ($scope.SelectedMatchStatus == null) {
            return 2;
        }
        if ($scope.RecFromDate == "") {
            return 3;
        }
        if ($scope.RecToDate == "") {
            return 4;
        }
        if ($scope.RecToDate < $scope.RecFromDate) {
            return 5;
        }
        return 0;
    }



    $scope.ClearProcessed = function () {

        $scope.RecMatchUnmatchTnxList = [];
        $scope.FilteredUnMatchedList = [];
        $scope.ClearReservation();
    }

    $scope.ClearForm = function () {
        $scope.disableParam = false;
        $scope.SelectedBank = null;
        $scope.SelectedMatchStatus = null;
        $scope.RecFromDate = "";
        $scope.RecToDate = "";
        $scope.RecMatchUnmatchTnxList = [];
        $scope.FilteredUnMatchedList = [];
        $scope.ClearReservation();
    }

    $scope.ClearMSGAlert = function () {
        $ngConfirm({
            title: '',
            icon: 'fa fa-info-circle',
            theme: 'material',
            content: 'Are you sure you want to clear data ?',
            animation: 'RotateXR',
            type: 'red',
            closeAnimation: 'scale',
            buttons: {
                Yes: {
                    btnClass: 'btn-red',
                    action: function () {
                        $scope.ClearForm();
                        return true;
                    }
                },
                No: {
                    btnClass: 'btn-green',
                    action: function () {

                        return true;
                    }
                }
            }
        });
    };

    $scope.ReserveMSGAlert = function () {
        $ngConfirm({
            title: '',
            icon: 'fa fa-info-circle',
            theme: 'material',
            content: 'Are you sure you want to reserve data ?',
            animation: 'RotateXR',
            type: 'red',
            closeAnimation: 'scale',
            buttons: {
                Yes: {
                    btnClass: 'btn-red',
                    action: function () {
                        $scope.ValidatAndGetReservedData();
                        return true;
                    }
                },
                No: {
                    btnClass: 'btn-green',
                    action: function () {

                        return true;
                    }
                }
            }
        });
    };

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