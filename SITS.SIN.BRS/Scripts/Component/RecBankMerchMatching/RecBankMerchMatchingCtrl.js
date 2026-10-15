app.controller('RecBankMerchMatchingCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {
    $scope.SelectedBank = null;
    $scope.listbankAccount = [];
    $scope.RecFromDate = "";
    $scope.RecToDate = "";
    $scope.SelectedMatchStatus = null;
    $scope.listMatchStatus = [{ ID: "3", StatusDesc: "All" }, { ID: "1", StatusDesc: "Match" }, { ID: "2", StatusDesc: "UnMatch" }];
    $scope.RecMatchUnmatchTnxList = [];
    $scope.submitted = false;
    $scope.disable = false;
    $scope.init = function () {
        $scope.GetBankMasterList();
    }

    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchMatching/GetBankMasterList",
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
            url: WebApiBaseUri + "RecBankMerchMatching/GetRecMatchUnmatchTransactions",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID, RecFromDate: $scope.RecFromDate, RecToDate: $scope.RecToDate, MatchStatus: $scope.SelectedMatchStatus.ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.RecMatchUnmatchTnxList = [];
            $scope.RecMatchUnmatchTnxList = response.data;
            if (response.data.length === 0) {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.MSGAlert("", "Get Data Faild !", false, "red", "btn-red");
        });
    }

    $scope.ValidateAndProcess = function () {
          $scope.submitted = true;
        if ($filter('filter')($scope.RecMatchUnmatchTnxList, { IsSelected: true }).length === 0) {
            $scope.submitted = false;
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");
        }
        else {
           $scope.IsOngoingMerchantMatching();
        }
    }


 $scope.IsOngoingMerchantMatching = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchMatching/IsOngoingMerchantMatching",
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
                 $scope.ClearProcessed();
                 $scope.submitted = false;

            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
        });

    }  

    $scope.ManualUpdateTransactions = function () {
        $scope.FilteredUnMatchedList = $filter('filter')($scope.RecMatchUnmatchTnxList, { IsSelected: true });
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchMatching/ManualUpdateTransactions",
            dataType: 'json',
            data: { bankID: $scope.SelectedBank.ID,listTnxUnmatch: $scope.FilteredUnMatchedList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.submitted = false;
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

    $scope.UnmatchClick = function (index) {
        var TransactionUnmatchStatus = $scope.RecMatchUnmatchTnxList[index];
        if (TransactionUnmatchStatus.TblBankMerchantStatement.STATUS === 1000 || TransactionUnmatchStatus.TblBankMerchantStatement.STATUS === 1035 || TransactionUnmatchStatus.TblBankMerchantStatement.STATUS === 1050) {
            TransactionUnmatchStatus.TblBankMerchantStatement.STATUS = 1040;
            TransactionUnmatchStatus.TblBankMerchantStatement.BSAMOUNT = 0;
            TransactionUnmatchStatus.TblBankMerchantStatement.BSTRANSACTIONDDATE = "";
            TransactionUnmatchStatus.TblBankMerchantStatement.DOCUMENTNO = "";
        }
    }

    $scope.FindClick = function (index) {
        var TransactionEntity = $scope.RecMatchUnmatchTnxList[index];
        $scope.GetSuggestedTransList(TransactionEntity.TblBankMerchantStatement.DRCRTYPE, TransactionEntity.TblBankMerchantStatement.DOCUMENTNO, index, TransactionEntity.TblBankMerchantStatement.TRANSACTIONBANKID, TransactionEntity.TblBankMerchantStatement.MSAMOUNT);

    }

    $scope.SelectTransaction = function (index) {
        var transActionChange = $scope.MatchingTransactionList[index];
        var transactionMatchEntity = $scope.RecMatchUnmatchTnxList[transActionChange.rawIndex];
        transactionMatchEntity.TblBankMerchantStatement.BANKSTATEMENTID = transActionChange.StatementiD;
        transactionMatchEntity.TblBankMerchantStatement.BSAMOUNT = transActionChange.AMOUNT;
        transactionMatchEntity.TblBankMerchantStatement.DOCUMENTNO = transActionChange.DOCUMENTNO;
        transactionMatchEntity.TblBankMerchantStatement.BSTRANSACTIONDDATE = transActionChange.TransactionDate;
        transactionMatchEntity.TblBankMerchantStatement.STATUS = 1050;
       
        $('#TransactionModel').modal('hide');
    }


    $scope.GetSuggestedTransList = function (drcrType, docNo, index,bankId,amount) {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecBankMerchMatching/GetSuggestedTransList",
            dataType: 'json',
            data: { DrCrType: drcrType, DocumentNo: docNo, Index: index, BankID: bankId, Amount: amount },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.MatchingTransactionList = [];
            $scope.MatchingTransactionList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;
        });

    }

    $scope.ClearProcessed = function () {

      
        $scope.RecMatchUnmatchTnxList = [];
        $scope.FilteredUnMatchedList = [];
    }


    $scope.ClearButtonClicked = function () {

        $scope.SelectedBank = null;
        $scope.SelectedMatchStatus = null;
        $scope.RecFromDate = "";
        $scope.RecToDate = "";
        $scope.RecMatchUnmatchTnxList = [];
        $scope.FilteredUnMatchedList = [];
        $scope.init();
    }

    $scope.ClearForm = function () {
        if ($scope.RecMatchUnmatchTnxList.length > 0) {
            $scope.ClearMSGAlert();
        }
        else {
            $scope.ClearButtonClicked();
        }


    }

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
                        $scope.ValidatAndGetMatchUnmatchData();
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
                        $scope.ClearButtonClicked();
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

   

    $scope.ResreveButtonClicked = function () {
        if ($scope.RecMatchUnmatchTnxList.length > 0) {
            $scope.ReserveMSGAlert();
        }
        else {
            $scope.ValidatAndGetMatchUnmatchData();
        }
    }

    $scope.ValidatAndGetMatchUnmatchData = function () {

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
                $scope.submitted = false;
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

    //$scope.ClearForm = function () {
    //    $scope.SelectedBank = null;
    //    $scope.SelectedMatchStatus = null;
    //    $scope.RecFromDate = "";
    //    $scope.RecToDate = "";
    //    $scope.RecMatchUnmatchTnxList = [];
    //    $scope.FilteredUnMatchedList = [];
    //}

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