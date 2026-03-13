app.controller('CashBookSyncControl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedAccount = null;
    $scope.selectedRslPeriod = null;
    $scope.Submitted = false;
    $scope.ActiveBankList = [];
    $scope.RSLPeriodList = [];
    $scope.BankBalance = 0;
    $scope.Submitted = false;
    $scope.Note = "";
    //$scope.today = new Date();
    //$scope.startDate = new Date();
    //$scope.endDate = new Date();
    var init = function () {
        $scope.GetActiveBankMaster();
        $scope.GetActiveRslPeriodList();

    };

    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CashBookSync/GetActiveBankMaster",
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

   

    //$scope.RslPeriodChange = function () {
    //    var GlCode = "";
    //    if ($scope.selectedRslPeriod != null) {
    //        if ($scope.SelectedAccount == null) {
    //            GlCode = "All"
    //        }
    //        else {
    //            GlCode = $scope.SelectedAccount.GLCODE;
    //        }
    //        var post = $http({
    //            method: "POST",
    //            url: WebApiBaseUri + "ReconcilationStartup/GetBankBalance",
    //            dataType: 'json',
    //            data: { GlCode: GlCode, RslPeriodId: $scope.selectedRslPeriod.ID },
    //            headers: { "Content-Type": "application/json" }
    //        });
    //        post.then(function (response) {
    //            $scope.BankBalance = 0
    //            $scope.BankBalance = response.data;

    //        });
    //        post.error(function (data, status) {
    //            $scope.Submitted = false;

    //        });
    //    }


    //}

    //$scope.AccountChange = function () {
    //    var GlCode = "";
    //    if ($scope.selectedRslPeriod != null) {
    //        if ($scope.SelectedAccount == null) {
    //            GlCode = "All"
    //        }
    //        else {
    //            GlCode = $scope.SelectedAccount.GLCODE;
    //        }

    //        var post = $http({
    //            method: "POST",
    //            url: WebApiBaseUri + "ReconcilationStartup/GetBankBalance",
    //            dataType: 'json',
    //            data: { GlCode: GlCode, RslPeriodId: $scope.selectedRslPeriod.ID },
    //            headers: { "Content-Type": "application/json" }
    //        });
    //        post.then(function (response) {
    //            $scope.BankBalance = 0
    //            $scope.BankBalance = response.data;


    //        });
    //        post.error(function (data, status) {
    //            $scope.Submitted = false;

    //        });
    //    }
    //}



    $scope.GetActiveRslPeriodList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CashBookSync/GetActiveRslPeriodList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.RSLPeriodList = [];
            $scope.RSLPeriodList = response.data;


        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }


    $scope.ClearForm = function () {
        $scope.SelectedAccount = null;
        $scope.SelectedMode = null;
        $scope.selectedRslPeriod = null;
        $scope.Submitted = false;
        $scope.ReconDate = "";
        $scope.BankBalance = "";
        $scope.Note = "";
    }


    $scope.ValidateAndSync = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/ReserveTransActionsCheck",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.ValidateAndSyncTran();
            }
            else {
                $scope.Submitted = false;
                $scope.MSGAlert("",
                    "Please Try Again Later, Outo Process is Ongoing!",
                    false,
                    "red",
                    "btn-red");

            }
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.ValidateAndSyncTran = function () {
        switch ($scope.FormValidateCashBookSync()) {
            case 0:
                $scope.ProcessCashBookSync();
                break;
            case 1:
                $scope.Submitted = false;
                $scope.MSGAlert("",
                    "Please Select RSL Period !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.Submitted = false;
                $scope.MSGAlert("",
                    "Please Select Bank Account  !",
                    false,
                    "red",
                    "btn-red");
                break;
                      
        }
    }

    $scope.ProcessCashBookSync = function () {
        $scope.Submitted = true;
       
       
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CashBookSync/ProcessCashBookSync",
            dataType: 'json',
            data: { FromDate: $scope.startDate, ToDate: $scope.endDate, GLACC_No: $scope.SelectedAccount.GLCODE, RslPeriodID: $scope.selectedRslPeriod.ID, BankId: $scope.SelectedAccount.ID, Note: $scope.Note},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.GetSyncSummery();
                
                $scope.MSGAlert("",
                    "Successfully Synced !",
                    false,
                    "green",
                    "btn-green");
                $scope.Submitted = false;
            }
            else  {
                $scope.MSGAlert("",
                    "Sync Failed !",
                    false,
                    "red",
                    "btn-red");
            }
            
        });
        post.error(function (data, status) {
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }


    $scope.GetSyncSummery = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CashBookSync/GetSyncSummery",
            dataType: 'json',
            data: { StartDate: $scope.startDate, BankId: $scope.SelectedAccount.ID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.SyncDetailList = [];
            $scope.SyncDetailList = response.data;


        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.RslPeriodChange = function (id) {
        $scope.SyncDetailList = [];
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CashBookSync/RslPeriodChange",
            dataType: 'json',
            data: {RSLId: id},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.SyncDetailList = [];
            $scope.SyncDetailList = response.data;


        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    

    $scope.FormValidateCashBookSync = function () {
        if ($scope.selectedRslPeriod == null) {
            return 1;
        }
        if ($scope.SelectedAccount == null) {
            return 2;
        }
        $scope.startDate = new Date(parseInt($scope.selectedRslPeriod.STARTDATE.substr(6)));
        $scope.endDate = new Date(parseInt($scope.selectedRslPeriod.ENDDATE.substr(6)));
      
       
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