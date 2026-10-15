app.controller('ReconsilationStartUpCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedAccount = null;
    $scope.SelectedMode = null;
    $scope.selectedRslPeriod = null;
    $scope.Submitted = false;
    $scope.ActiveBankList = [];
   
    $scope.PaymentTypeList = [];
    $scope.RSLPeriodList = [];
    $scope.RecFromDate = "";
    $scope.RecToDate = "";
    $scope.ReconDate = "";
    $scope.AllAccountList = [];
    $scope.ISMULTIPLE = false;
    $scope.BankBalance = 0;
    $scope.Submitted = false;
    $scope.ddDefault = "ALL";
    $scope.Note = "";
   
    var init = function () {
        $scope.GetActiveBankMaster();
        $scope.GetActivePaymentTypeList();
        $scope.GetActiveRslPeriodList();
        
    };

    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReconcilationStartup/GetActiveBankMaster",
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

    $scope.GetActivePaymentTypeList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReconcilationStartup/GetActivePaymentTypeList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.PaymentTypeList = [];
            $scope.PaymentTypeList = response.data;


        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.RslPeriodChange = function () {
        var GlCode = "";
        if ( $scope.selectedRslPeriod != null) {
            if ($scope.SelectedAccount==null) {
                GlCode="All"
            }
            else {
                GlCode = $scope.SelectedAccount.GLCODE;
            }
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "ReconcilationStartup/GetBankBalance",
                dataType: 'json',
                data: { GlCode: GlCode,RslPeriodId:$scope.selectedRslPeriod.ID},
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.BankBalance=0
                $scope.BankBalance = response.data;

            });
            post.error(function (data, status) {
                $scope.Submitted = false;

            });
        }
        

    }

    $scope.AccountChange = function () {
        var GlCode = "";
        if ($scope.selectedRslPeriod != null ) {
            if ($scope.SelectedAccount == null) {
                GlCode = "All"
            }
            else {
                GlCode = $scope.SelectedAccount.GLCODE;
            }

            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "ReconcilationStartup/GetBankBalance",
                dataType: 'json',
                data: { GlCode: GlCode,RslPeriodId: $scope.selectedRslPeriod.ID},
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.BankBalance = 0
                $scope.BankBalance = response.data;


            });
            post.error(function (data, status) {
                $scope.Submitted = false;

            });
        }
    }

    $scope.IsMultipleChange = function () {
        if ($scope.ISMULTIPLE== true) { 
            $scope.ddDefault = "Select";
        }
        else
        {
            $scope.ddDefault = "ALL";
        }                
    }

    $scope.RemoveAccount = function (index) {

   
        $scope.AllAccountList.splice(index, 1);
       

    }
   
    $scope.ValidateAddAccounts = function () {
        var paymentMode = "";
        if ($scope.SelectedAccount == null) {
            $scope.MSGAlert("",
                "Please Select an Account !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedMode == null) {
            $scope.MSGAlert("",
                "Please Select a Payment Mode !",
                false,
                "red",
                "btn-red");
        }
        else if ($filter('filter')($scope.AllAccountList, { AccountName: $scope.SelectedAccount.NAME, PaymentModeName: $scope.SelectedMode.NAME }).length != 0) {

            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Account Exist !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.AddAccounts();
        }

    }

    $scope.AddAccounts = function () {
        $scope.AllAccountList.push({ 'AccountID': $scope.SelectedAccount.ID, 'done': false, 'AccountName': $scope.SelectedAccount.NAME, 'done': false, 'GLCode': $scope.SelectedAccount.GLCODE, 'done': false, 'BankCode': $scope.SelectedAccount.BANKCODE, 'done': false, 'PaymentModeId': $scope.SelectedMode.ID, 'done': false, 'PaymentModeName': $scope.SelectedMode.NAME, 'done': false });
       
    }

    $scope.GetActiveRslPeriodList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReconcilationStartup/GetActiveRslPeriodList",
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
        $scope.RecFromDate = "";
        $scope.RecToDate = "";
        $scope.ReconDate = "";
        $scope.AllAccountList = [];
        $scope.ISMULTIPLE = false;
    }

    $scope.ValidateAndReconcile = function () {
        switch ($scope.FormValidateReconcileStartUp()) {
            case 0:
                $scope.ReserveTransActionsCheck();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select a RSL Period !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Select Reconcilation From date !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 3:
                $scope.MSGAlert("",
                    "Please Select Reconcilation To date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "From Date and To Date Not Valid !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Add Accounts to Process !",
                    false,
                    "red",
                    "btn-red");
                break;
          
            //case 5:
            //    $scope.MSGAlert("",
            //        "Please Enter Bank Balance !",
            //        false,
            //        "red",
            //        "btn-red");
            //    break;
            //case 6:
            //    $scope.MSGAlert("",
            //        "Invalid Bank Balance !",
            //        false,
            //        "red",
            //        "btn-red");
            //    break;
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
                if ($scope.SelectedMode == null && $scope.ISMULTIPLE == false) {
                    $scope.ProcessReconcileStartUPALL();
                }
                else if ($scope.SelectedMode.NAME == "Bank Slip" && $scope.ISMULTIPLE == false) {
                    $scope.ProcessReconcileBS();
                }
                else if ($scope.SelectedMode.NAME == "Cheque" && $scope.ISMULTIPLE == false) {
                    $scope.ProcessReconcileCH();
                }
                else if ($scope.SelectedMode.NAME == "Credit Card" && $scope.ISMULTIPLE == false) {
                    $scope.ProcessReconcileCC();
                }
                else if ($scope.SelectedMode.NAME == "Western Union" && $scope.ISMULTIPLE == false) {
                    $scope.ProcessReconcileWU();
                }
                else if ($scope.AllAccountList.length > 0  && $scope.ISMULTIPLE == true) {
                    $scope.ProcessReconcileMultiple();
                }
               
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
            $scope.Submitted = false;
        });

    }

    $scope.ProcessReconcileBS = function () {
        $scope.Submitted = true;
        var bankAccount = "";
        var shortCode = "";
        var bankAccountId = 0;
        var PaymentModeId = 0;
        var paymentMode = "";
        if ($scope.SelectedAccount==null) {
            bankAccount = "ALL";
            bankAccountId = 0;
        }
        else {
            bankAccount = $scope.SelectedAccount.GLCODE;
            shortCode = $scope.SelectedAccount.BANKCODE;
            bankAccountId = $scope.SelectedAccount.ID;
        }
        if ($scope.SelectedMode == null) {
            paymentMode = "ALL";
            PaymentModeId = 0;
        }
        else {
            paymentMode = $scope.SelectedMode.NAME;
            PaymentModeId = $scope.SelectedMode.ID;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReconcilationStartup/ProcessReconcileBS",
            dataType: 'json',
            data: { BankId: bankAccountId, RslPeriodId: $scope.selectedRslPeriod.ID, PaymentModeId: PaymentModeId, GlCode: bankAccount, ShortCode: shortCode, paymentMode: paymentMode, fromDate: new Date(parseInt($scope.selectedRslPeriod.STARTDATE.substr(6))), ReconDate: new Date(parseInt($scope.selectedRslPeriod.ENDDATE.substr(6))), bankBalance: $scope.BankBalance, note: $scope.Note},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data =="NoDataInIFS") {
                $scope.MSGAlert("",
                    "No data in IFS !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "NoUploadedData") {
                $scope.MSGAlert("",
                    "No Uploaded Statements !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "DataReserved") {
                $scope.MSGAlert("",
                    "Data Reserved !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "Error") {
                $scope.MSGAlert("",
                    "Process Failed !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }

            if (response.data == "") {
                $scope.MSGAlert("",
                    "Reconcile Startup Successfully Processed !",
                    false,
                    "green",
                    "btn-green");
                $scope.ClearForm();
            }
            $scope.DocumentStatusList = [];
            $scope.DocumentStatusList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    $scope.ProcessReconcileCH = function () {
        $scope.Submitted = true;
        var bankAccount = "";
        var shortCode = "";
        var bankAccountId = 0;
        var PaymentModeId = 0;
        var paymentMode = "";
        if ($scope.SelectedAccount == null) {
            bankAccount = "ALL";
            bankAccountId = 0;
        }
        else {
            bankAccount = $scope.SelectedAccount.GLCODE;
            shortCode = $scope.SelectedAccount.BANKCODE;
            bankAccountId = $scope.SelectedAccount.ID;
        }
        if ($scope.SelectedMode == null) {
            paymentMode = "ALL";
            PaymentModeId = 0;
        }
        else {
            paymentMode = $scope.SelectedMode.NAME;
            PaymentModeId = $scope.SelectedMode.ID;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReconcilationStartup/ProcessReconcileCH",
            dataType: 'json',
            data: { BankId: bankAccountId, RslPeriodId: $scope.selectedRslPeriod.ID, PaymentModeId: PaymentModeId, GlCode: bankAccount, ShortCode: shortCode, paymentMode: paymentMode, fromDate: new Date(parseInt($scope.selectedRslPeriod.STARTDATE.substr(6))), ReconDate: new Date(parseInt($scope.selectedRslPeriod.ENDDATE.substr(6))), bankBalance: $scope.BankBalance, note: $scope.Note },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == "NoDataInIFS") {
                $scope.MSGAlert("",
                    "No data in IFS !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "NoUploadedData") {
                $scope.MSGAlert("",
                    "No Uploaded Statements !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "DataReserved") {
                $scope.MSGAlert("",
                    "Data Reserved !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "Error") {
                $scope.MSGAlert("",
                    "Process Failed !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }

            if (response.data == "") {
                $scope.MSGAlert("",
                    "Reconcile Startup Successfully Processed !",
                    false,
                    "green",
                    "btn-green");
                $scope.ClearForm();
            }
            $scope.DocumentStatusList = [];
            $scope.DocumentStatusList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    $scope.ProcessReconcileCC = function () {
        $scope.Submitted = true;
        var bankAccount = "";
        var shortCode = "";
        var bankAccountId = 0;
        var PaymentModeId = 0;
        var paymentMode = "";
        if ($scope.SelectedAccount == null) {
            bankAccount = "ALL";
            bankAccountId = 0;
        }
        else {
            bankAccount = $scope.SelectedAccount.GLCODE;
            shortCode = $scope.SelectedAccount.BANKCODE;
            bankAccountId = $scope.SelectedAccount.ID;
        }
        if ($scope.SelectedMode == null) {
            paymentMode = "ALL";
            PaymentModeId = 0;
        }
        else {
            paymentMode = $scope.SelectedMode.NAME;
            PaymentModeId = $scope.SelectedMode.ID;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReconcilationStartup/ProcessReconcileCC",
            dataType: 'json',
            data: { BankId: bankAccountId, RslPeriodId: $scope.selectedRslPeriod.ID, PaymentModeId: PaymentModeId, GlCode: bankAccount, ShortCode: shortCode, paymentMode: paymentMode, fromDate: new Date(parseInt($scope.selectedRslPeriod.STARTDATE.substr(6))), ReconDate: new Date(parseInt($scope.selectedRslPeriod.ENDDATE.substr(6))), bankBalance: $scope.BankBalance, note: $scope.Note },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == "NoDataInIFS") {
                $scope.MSGAlert("",
                    "No data in IFS !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "NoUploadedData") {
                $scope.MSGAlert("",
                    "No Uploaded Statements !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "DataReserved") {
                $scope.MSGAlert("",
                    "Data Reserved !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "Error") {
                $scope.MSGAlert("",
                    "Process Failed !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }

            if (response.data == "") {
                $scope.MSGAlert("",
                    "Reconcile Startup Successfully Processed !",
                    false,
                    "green",
                    "btn-green");
                $scope.ClearForm();
            }
            $scope.DocumentStatusList = [];
            $scope.DocumentStatusList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    $scope.ProcessReconcileWU = function () {
        $scope.Submitted = true;
        var bankAccount = "";
        var shortCode = "";
        var bankAccountId = 0;
        var PaymentModeId = 0;
        var paymentMode = "";
        if ($scope.SelectedAccount == null) {
            bankAccount = "ALL";
            bankAccountId = 0;
        }
        else {
            bankAccount = $scope.SelectedAccount.GLCODE;
            shortCode = $scope.SelectedAccount.BANKCODE;
            bankAccountId = $scope.SelectedAccount.ID;
        }
        if ($scope.SelectedMode == null) {
            paymentMode = "ALL";
            PaymentModeId = 0;
        }
        else {
            paymentMode = $scope.SelectedMode.NAME;
            PaymentModeId = $scope.SelectedMode.ID;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReconcilationStartup/ProcessReconcileWU",
            dataType: 'json',
            data: { BankId: bankAccountId, RslPeriodId: $scope.selectedRslPeriod.ID, PaymentModeId: PaymentModeId, GlCode: bankAccount, ShortCode: shortCode, paymentMode: paymentMode, fromDate: new Date(parseInt($scope.selectedRslPeriod.STARTDATE.substr(6))), ReconDate: new Date(parseInt($scope.selectedRslPeriod.ENDDATE.substr(6))), bankBalance: $scope.BankBalance, note: $scope.Note },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == "NoDataInIFS") {
                $scope.MSGAlert("",
                    "No data in IFS !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "NoUploadedData") {
                $scope.MSGAlert("",
                    "No Uploaded Statements !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "DataReserved") {
                $scope.MSGAlert("",
                    "Data Reserved !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "Error") {
                $scope.MSGAlert("",
                    "Process Failed !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }

            if (response.data == "") {
                $scope.MSGAlert("",
                    "Reconcile Startup Successfully Processed !",
                    false,
                    "green",
                    "btn-green");
                $scope.ClearForm();
            }
            $scope.DocumentStatusList = [];
            $scope.DocumentStatusList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }
    

    $scope.ProcessReconcileMultiple = function () {
        $scope.Submitted = true;
        var bankAccount = "";
        var shortCode = "";
        var bankAccountId = 0;
        var PaymentModeId = 0;
        var paymentMode = "";
        if ($scope.SelectedAccount == null) {
            bankAccount = "ALL";
            bankAccountId = 0;
        }
        else {
            bankAccount = $scope.SelectedAccount.GLCODE;
            shortCode = $scope.SelectedAccount.BANKCODE;
            bankAccountId = $scope.SelectedAccount.ID;
        }
        if ($scope.SelectedMode == null) {
            paymentMode = "ALL";
            PaymentModeId = 0;
        }
        else {
            paymentMode = $scope.SelectedMode.NAME;
            PaymentModeId = $scope.SelectedMode.ID;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReconcilationStartup/ProcessReconcileMultiple",
            dataType: 'json',
            data: { RslPeriodId: $scope.selectedRslPeriod.ID, AccountList: $scope.AllAccountList, RecFromDate: $scope.RecFromDate, RecToDate: $scope.RecToDate, bankBalance: $scope.BankBalance, note: $scope.Note },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == "NoDataInIFS") {
                $scope.MSGAlert("",
                    "No data in IFS !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "NoUploadedData") {
                $scope.MSGAlert("",
                    "No Uploaded Statements !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "DataReserved") {
                $scope.MSGAlert("",
                    "Data Reserved !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "Error") {
                $scope.MSGAlert("",
                    "Process Failed !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }

            if (response.data == "") {
                $scope.MSGAlert("",
                    "Reconcile Startup Successfully Processed !",
                    false,
                    "green",
                    "btn-green");
                $scope.ClearForm();
            }
            $scope.DocumentStatusList = [];
            $scope.DocumentStatusList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    $scope.ProcessReconcileStartUPALL = function () {
        $scope.Submitted = true;
        var bankAccount = "";
        var shortCode = "";
        var bankAccountId = 0;
        var PaymentModeId = 0;
        var paymentMode = "";
        if ($scope.SelectedAccount == null) {
            bankAccount = "ALL";
            bankAccountId = 0;
        }
        else {
            bankAccount = $scope.SelectedAccount.GLCODE;
            shortCode = $scope.SelectedAccount.BANKCODE;
            bankAccountId = $scope.SelectedAccount.ID;
        }
        if ($scope.SelectedMode == null) {
            paymentMode = "ALL";
            PaymentModeId = 0;
        }
        else {
            paymentMode = $scope.SelectedMode.NAME;
            PaymentModeId = $scope.SelectedMode.ID;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReconcilationStartup/ProcessReconcileStartUPALL",
            dataType: 'json',
            data: { BankId: bankAccountId, RslPeriodId: $scope.selectedRslPeriod.ID, PaymentModeId: PaymentModeId, GlCode: bankAccount, ShortCode: shortCode, paymentMode: paymentMode, fromDate: new Date(parseInt($scope.selectedRslPeriod.STARTDATE.substr(6))), ReconDate: new Date(parseInt($scope.selectedRslPeriod.ENDDATE.substr(6))), bankBalance: $scope.BankBalance, note: $scope.Note },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == "NoDataInIFS") {
                $scope.MSGAlert("",
                    "No data in IFS !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "NoUploadedData") {
                $scope.MSGAlert("",
                    "No Uploaded Statements !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "DataReserved") {
                $scope.MSGAlert("",
                    "Data Reserved !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            if (response.data == "Error") {
                $scope.MSGAlert("",
                    "Process Failed !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }

            if (response.data == "") {
                $scope.MSGAlert("",
                    "Reconcile Startup Successfully Processed !",
                    false,
                    "green",
                    "btn-green");
                $scope.ClearForm();
            }
            $scope.DocumentStatusList = [];
            $scope.DocumentStatusList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    $scope.FormValidateReconcileStartUp = function () {

        var amountRegExp = /^[0-9]+(\.[0-9]{1,2})?$/;
        if ($scope.selectedRslPeriod == null) {
            return 1;
        }
        if ($scope.RecFromDate == "" && $scope.ISMULTIPLE==true) {
            return 2;
        }
        if ($scope.RecToDate == "" && $scope.ISMULTIPLE==true) {
            return 3;
        }
        if ($scope.RecToDate < $scope.RecFromDate && $scope.ISMULTIPLE==true) {
            return 4;
        }
        if ($scope.AllAccountList.length ==0 && $scope.ISMULTIPLE == true) {
            return 5;
        }
       
      //  var reconDate = new Date($scope.ReconDate);
        //var startDate = new Date(parseInt($scope.selectedRslPeriod.STARTDATE.substr(6)));
        //var endDate = new Date(parseInt($scope.selectedRslPeriod.ENDDATE.substr(6)));
        //var today = new Date();
        //if (endDate > today) {
        //    return 2;
        //}

        //if (reconDate <= startDate || reconDate > endDate) {
        //    return 4;
        //}
        //if (typeof ($scope.BankBalance) == "undefined" || $scope.BankBalance=="") {
        //    return 5;
        //}
        //if (!amountRegExp.test($scope.BankBalance)) {
        //    return 6;
        //}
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