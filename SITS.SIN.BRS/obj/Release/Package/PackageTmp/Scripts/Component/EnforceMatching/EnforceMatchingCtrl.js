app.controller('EnforceMatchingCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SelectedMode = null;
    $scope.DocumentNo = "";
    $scope.SelectedAccount = null;
    $scope.Remarks = "";
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.TransactionGLList = [];
    $scope.TransactionStatementList = [];
    $scope.Amount = 0;
    $scope.CBTotal = 0;
    $scope.STMTTotal = 0;
    $scope.FilterdGLTransList = [];
    $scope.FilterdSTMTTransList = [];

    var init = function () {

        var url = window.location.href;
        var type = url.split('/');
        var id = '';
        // alert(type.length);
        if (WebApiBaseUri === "/") {
            if (type.length > 1) {
                id = type[5];
            }
        } else {
            if (type.length > 1) {
                id = type[6];
            }
        }

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Authentication/GetLayoutControlDetail",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });

        post.then(function (response) {

            $scope.CurrentUserId = response.data.UserId;
            $scope.CurrentUserName = response.data.FirstName;
            $scope.CurrentUserEmployeeType = response.data.EmployeeType;
            $scope.CurrentUserDept = response.data.Department;
            $scope.GetActiveBankMaster();
            $scope.GetActivePaymentTypeList();

        });
        post.error(function (data, status) {

        });


    };

    window.onbeforeunload = function (event) {
        var confirmationMessage = 'if you leave this page you are going to lose all unsaved changes, are you sure you want to leave?';
        $scope.ClearReservation();
        (event || window.event).returnValue = confirmationMessage;
        return confirmationMessage;
    }

    $scope.ClearButtonClicked = function () {


        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.TransactionInquiryList = [];
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.Amount = 0;
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        $scope.ClearReservation();
    }

    $scope.StartDateChange = function () {

        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        $scope.ClearReservation();
    }
    $scope.EndDateChange = function () {

        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        $scope.ClearReservation();
    }

    $scope.STStartDateChange = function () {

        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        $scope.ClearReservation();
    }
    $scope.STEndDateChange = function () {

        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        $scope.ClearReservation();
    }
    $scope.ClearAllButtonClicked = function () {
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        $scope.ClearReservation();
    }
    $scope.PaymentModeChange = function () {

        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        $scope.ClearReservation();
    }

    $scope.BankChange = function () {
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        $scope.ClearReservation();
    }

    $scope.ClearReservation = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "EnforceMatching/ClearButtonClicked",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            $scope.Submitted = false;
            $scope.Remarks = "";
            $scope.TransactionGLList = [];
            $scope.TransactionStatementList = [];
            $scope.CBTotal = 0;
            $scope.STMTTotal = 0;
            $scope.FilterdGLTransList = [];
            $scope.FilterdSTMTTransList = [];

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }
    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "EnforceMatching/GetActiveBankMaster",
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
            url: WebApiBaseUri + "EnforceMatching/GetActivePaymentTypeList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if ($scope.CurrentUserEmployeeType == "Finance") {
                $scope.PaymentTypeList = [];
                $scope.PaymentTypeList = response.data;
            }
            else if ($scope.CurrentUserEmployeeType == "Admin") {
                $scope.PaymentTypeList = [];
                $scope.PaymentTypeList = [{ ID: 1, NAME: "Credit Card" }, { ID: 5, NAME: "Other" }]
            }



        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.ReserveTransActions = function () {


        if ($scope.StartDate == "" && $scope.EndDate == "" && $scope.SelectedAccount == null && ($scope.Amount == 0 || $scope.Amount == "" || $scope.Amount == null)) {
            $scope.MSGAlert("",
                "Please Enter CB from Date !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.EndDate == "") {
            $scope.MSGAlert("",
                "Please Enter CB to Date !",
                false,
                "red",
                "btn-red");
        }
        else if (new Date($scope.EndDate) < new Date($scope.StartDate)) {
            $scope.MSGAlert("",
                "Invalid Cash Book Date Range !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.STStartDate == "") {
            $scope.MSGAlert("",
                "Please Enter Statement from Date !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.STEndDate == "") {
            $scope.MSGAlert("",
                "Please Enter Statement to Date !",
                false,
                "red",
                "btn-red");
        }
        else if (new Date($scope.STEndDate) < new Date($scope.STStartDate)) {
            $scope.MSGAlert("",
                "Invalid Statement Date Range !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedAccount == null) {
            $scope.MSGAlert("",
                "Please Select a Bank !",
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

        else {
            var SelectedModeId;
          
            $scope.Submitted = true;
            //var SelectedModeId;
            if ($scope.SelectedMode == null) {
                SelectedModeId = 0;
            }
            else {
                SelectedModeId = $scope.SelectedMode.ID;
            }
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "EnforceMatching/RetrieveStatementTrans",
                dataType: 'json',
                data: { BankId: $scope.SelectedAccount.ID, ModeId: SelectedModeId, STStartDate: $scope.STStartDate, STEndDate: $scope.STEndDate },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                var tot = 0;
                $scope.TransactionStatementList = [];
                $scope.TransactionStatementList = response.data;
                if ($scope.TransactionStatementList.length > 0) {
                    $scope.RetrieveRecGLTrans();
                }
                else {
                    $scope.MSGAlert("",
                        "No Data Found In Statement !",
                        false,
                        "red",
                        "btn-red");
                }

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
    }

    $scope.RetrieveRecGLTrans = function () {
        var SelectedModeId;
        if ($scope.SelectedMode == null) {
            SelectedModeId = 0;
        }
        else {
            SelectedModeId = $scope.SelectedMode.ID;
        }
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "EnforceMatching/RetrieveRGLTransActions",
            dataType: 'json',
            data: { BankId: $scope.SelectedAccount.ID, ModeId: SelectedModeId, StartDate: $scope.StartDate, EndDate: $scope.EndDate },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            var tot = 0;
            $scope.TransactionGLList = [];
            $scope.TransactionGLList = response.data;
            if ($scope.TransactionGLList.length > 0) {
              
            }
            else {
                $scope.MSGAlert("",
                    "No Data Found In Cash Book !",
                    false,
                    "red",
                    "btn-red");
            }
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

    $scope.ValidateAndProcess = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/ReserveTransActionsCheck",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.ReserveTransActions();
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

    $scope.ChangeGLIsSelected = function (selectGl) {
        $scope.CBTotal = 0;
        $scope.FilterdGLTransList = $filter('filter')($scope.TransactionGLList, { IsSelected: true });
        if ($scope.FilterdGLTransList.length > 0) {

            for (var i = 0; i < $scope.FilterdGLTransList.length; i++) {
                $scope.CBTotal = $scope.CBTotal + $scope.FilterdGLTransList[i].Amount;
            }
        }
        else {
            $scope.CBTotal = 0;
        }
    }

    $scope.ChangeSTMTIsSelected = function (selectSTMT) {
        $scope.STMTTotal = 0;
        $scope.FilterdSTMTTransList = $filter('filter')($scope.TransactionStatementList, { IsSelected: true });
        if ($scope.FilterdSTMTTransList.length > 0) {

            for (var i = 0; i < $scope.FilterdSTMTTransList.length; i++) {
                $scope.STMTTotal = $scope.STMTTotal + $scope.FilterdSTMTTransList[i].Amount;
            }
        }
        else {
            $scope.STMTTotal = 0;
        }
    }

    $scope.ValidateAndSave = function () {
        // $scope.STTot = parseFloat(Math.round($scope.STMTTotal * 10 ^ 2) / 10 ^ 2);
        // $scope.CBTot = parseFloat(Math.round($scope.CBTotal * 10 ^ 2) / 10 ^ 2);

        $scope.STTot = $filter('number')($scope.STMTTotal, 2)
        $scope.CBTot = $filter('number')($scope.CBTotal, 2)
        if ($scope.FilterdGLTransList.length < 1) {
            $scope.MSGAlert("",
                "Please Select Cash Book Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }
        else if ($scope.FilterdSTMTTransList.length < 1) {
            $scope.MSGAlert("",
                "Please Select Statement Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }
        else if ($scope.CurrentUserEmployeeType == "Finance" && ($scope.CBTot != $scope.STTot)) {
            $scope.MSGAlert("",
                "Cash Book Amount should be Equal to Statement Amount!",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.ProcessTransActions();
        }

    }

    $scope.ProcessTransActions = function () {
        $scope.Submitted = true;
        var SelectedModeId;
        if ($scope.SelectedMode == null) {
            SelectedModeId = 0;
        }
        else {
            SelectedModeId = $scope.SelectedMode.ID;
        }
        var matchedType = "";
        if ($scope.CurrentUserEmployeeType == "Finance") {
            matchedType = "MM"
        }
        else if ($scope.CurrentUserEmployeeType == "Admin") {
            matchedType = "EM"
        }
        var ChangeAmount = $scope.CBTotal - $scope.STMTTotal;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "EnforceMatching/ProcessTransActions",
            dataType: 'json',
            data: { GLTransactioList: $scope.FilterdGLTransList, STMTTransactioList: $scope.FilterdSTMTTransList, BankId: $scope.SelectedAccount.ID, PaymetMode: SelectedModeId, MatchedType: matchedType, ChgangeAmount: ChangeAmount, Remarks: $scope.Remarks, StartDate: $scope.StartDate, EndDate: $scope.EndDate },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true)
            {
                $scope.Submitted = false;
                $scope.Remarks = "";
                $scope.TransactionGLList = [];
                $scope.TransactionStatementList = [];
                $scope.CBTotal = 0;
                $scope.STMTTotal = 0;
                $scope.FilterdGLTransList = [];
                $scope.FilterdSTMTTransList = [];
                $scope.ClearReservation();
                $scope.MSGAlert("",
                    "Successfully Processed !",
                    false,
                    "green",
                    "btn-green");
            }
            else {
                $scope.Submitted = false;
                $scope.Remarks = "";
                $scope.TransactionGLList = [];
                $scope.TransactionStatementList = [];
                $scope.CBTotal = 0;
                $scope.STMTTotal = 0;
                $scope.FilterdGLTransList = [];
                $scope.FilterdSTMTTransList = [];
                $scope.ClearReservation();
                $scope.MSGAlert("",
                    "Process Unsuccessfull !",
                    false,
                    "red",
                    "btn-red");
            }
           

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Process Unsuccessfull !",
                false,
                "red",
                "btn-red");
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





    init();



    /**
     * Redirect the browser to the URL given.
     * Used to download the image by passing a dataURL string
     */

});