app.controller('OverSixMonthMatchingCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SelectedMode = null;
    $scope.SelectedAccount = null;
    $scope.Remarks = "";
    $scope.TransactionGLList = [];
    $scope.TransactionStatementList = [];
    $scope.CBTotal = 0;
    $scope.STMTTotal = 0;
    $scope.FilterdGLTransList = [];
    $scope.FilterdSTMTTransList = [];
    $scope.OverSixMonthMatchedList = [];
    $scope.ReferenceNo = "";
    $scope.SelectedBank = null;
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

        });
        post.error(function (data, status) {

        });


    };


    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "OverSixMonthBatch/GetActiveBankMaster",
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
    window.onbeforeunload = function (event) {
        var confirmationMessage = 'if you leave this page you are going to lose all unsaved changes, are you sure you want to leave?';
        $scope.ClearReservation();
        (event || window.event).returnValue = confirmationMessage;
        return confirmationMessage;
    }

    $scope.ClearButtonClicked = function () {

        $scope.SelectedMode = null;
        $scope.ReferenceNo = "";
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
    }


    $scope.ClearAllButtonClicked = function () {
        $scope.SelectedMode = null;
        $scope.ReferenceNo = "";
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
    }
    $scope.SelectedModeChange = function () {

        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
    }

    $scope.OSClearButtonClicked = function () {

       $scope.EndDate = "";
       $scope.StartDate = "";
    }


    $scope.ClearPLSentClicked = function () {

        $scope.EndDate = "";
        $scope.StartDate = "";
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
        $scope.OverSixMonthMatchedList = [];
    }
    $scope.BankChange = function (bankId) {
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
        $scope.OverSixMonthMatchedList = [];
    }


    $scope.ValidateAndSearch = function () {

        if ($scope.ReferenceNo == "") {
            $scope.MSGAlert("",
                "Please Enter Reference No !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "OverSixMonthMatching/RetrieveAdjustmentTrans",
                dataType: 'json',
                data: {BatchNo: $scope.ReferenceNo },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                var tot = 0;
                $scope.STMTTotal = 0;
                $scope.TransactionStatementList = [];
                $scope.TransactionStatementList = response.data;
                if ($scope.TransactionStatementList.length > 0) {
                    $scope.RetrieveRecGLTrans();

                    for (var i = 0; i < $scope.TransactionStatementList.length; i++) {
                        $scope.STMTTotal = $scope.STMTTotal + $scope.TransactionStatementList[i].Amount;
                    }
                }
                else {
                    $scope.STMTTotal = 0;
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

        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "OverSixMonthMatching/RetrieveRGLTransActions",
            dataType: 'json',
            data: {BatchNo: $scope.ReferenceNo },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.CBTotal = 0;
            $scope.TransactionGLList = [];
            $scope.TransactionGLList = response.data;

            if ($scope.TransactionGLList.length > 0) {
                for (var i = 0; i < $scope.TransactionGLList.length; i++) {
                    $scope.CBTotal = $scope.CBTotal + $scope.TransactionGLList[i].Amount;
                }
            }
            else {
                $scope.CBTotal = 0;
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



    $scope.OSValidateAndSearch = function () {


        if ($scope.StartDate == "") {
            $scope.MSGAlert("",
                "Please Enter From Date !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.EndDate == "") {
            $scope.MSGAlert("",
                "Please Enter To Date !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedBank == null) {
            $scope.MSGAlert("",
                "Please Select a Bank !",
                false,
                "red",
                "btn-red");
        }
        else if (new Date($scope.EndDate) < new Date($scope.StartDate)) {
            $scope.MSGAlert("",
                "Invalid Date Range !",
                false,
                "red",
                "btn-red");
        }
       

        else {

            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "OverSixMonthMatching/RetrieveMatchedTrans",
                dataType: 'json',
                data: { StartDate: $scope.StartDate, EndDate: $scope.EndDate,BankId: $scope.SelectedBank.ID },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                $scope.OverSixMonthMatchedList = [];
                $scope.OverSixMonthMatchedList = response.data;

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

    $scope.ValidateAndSentPL = function () {


        $scope.FilterdTransList = $filter('filter')($scope.OverSixMonthMatchedList, { IsSelected: true });
        $scope.FilteredColumnList = [];

        $scope.FilterdTransList.forEach(function (entry) {
            $scope.FilteredColumnList.push({ ItemId: entry.ID });
        });
        if ($scope.FilterdTransList.length < 1) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }
      
        else {
            $scope.ProcessPLTransActions();
        }

    }

    $scope.ProcessPLTransActions = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "OverSixMonthMatching/ProcessPLTransActions",
            dataType: 'json',
            data: { FiteredIdList: $scope.FilteredColumnList},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == false) {
                $scope.MSGAlert("",
                    "Process Failed !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            else {
                $scope.MSGAlert("",
                    "Successfully Processed ! ",
                    false,
                    "green",
                    "btn-green");
            }
            $scope.Submitted = false;
            $scope.FilterdTransList = [];
            $scope.FilteredColumnList = [];
            $scope.OverSixMonthMatchedList = [];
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

    $scope.ValidateAndRemove = function () {


        $scope.FilterdTransList = $filter('filter')($scope.OverSixMonthMatchedList, { IsSelected: true });
        $scope.FilteredColumnList = [];

        $scope.FilterdTransList.forEach(function (entry) {
            $scope.FilteredColumnList.push({ ItemId: entry.ID });
        });
        if ($scope.FilterdTransList.length < 1) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }

        else {
            $scope.ProcessRemoveTransActions();
        }

    }

    $scope.ProcessRemoveTransActions = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "OverSixMonthMatching/ProcessRemoveTransActions",
            dataType: 'json',
            data: { FiteredIdList: $scope.FilteredColumnList},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == false) {
                $scope.MSGAlert("",
                    "Process Failed !",
                    false,
                    "red",
                    "btn-red");
                $scope.Submitted = false;
            }
            else {
                $scope.MSGAlert("",
                    "Successfully Processed ! ",
                    false,
                    "green",
                    "btn-green");
            }
            $scope.Submitted = false;
           
            $scope.FilterdTransList = [];
            $scope.FilteredColumnList = [];
            $scope.OverSixMonthMatchedList = [];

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


    $scope.ValidateAndMatch = function () {
        // $scope.STTot = parseFloat(Math.round($scope.STMTTotal * 10 ^ 2) / 10 ^ 2);
        // $scope.CBTot = parseFloat(Math.round($scope.CBTotal * 10 ^ 2) / 10 ^ 2);
        var IsEqual = true;
        var cbtotal = $scope.CBTotal * -1;
        //$scope.CBTotal = $scope.CBTotal * -1;
        $scope.STTot = $filter('number')($scope.STMTTotal, 2)
        $scope.CBTot = $filter('number')(cbtotal, 2)
        if ($scope.TransactionGLList.length < 1) {
            $scope.MSGAlert("",
                "No Cash Book Transaction(s) Found !",
                false,
                "red",
                "btn-red");

        }
        else if ($scope.TransactionStatementList.length < 1) {
            $scope.MSGAlert("",
                "No Adjustment Transaction(s) Found !",
                false,
                "red",
                "btn-red");

        }
        else if ($scope.TransactionGLList.length != $scope.TransactionStatementList.length) {
            $scope.MSGAlert("",
                "No of Transactions not equal !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.CBTot  != $scope.STTot) {
            $scope.MSGAlert("",
                "Total Amounts are not Matched !",
                false,
                "red",
                "btn-red");
        }
        else {
            for (var i = 0; i < $scope.TransactionStatementList.length; i++) {
                var bankId = $scope.TransactionStatementList[i].BankId;
                var amount = $scope.TransactionStatementList[i].Amount;
                var PendingSelectList = $filter('filter')($scope.TransactionGLList, function (value, index) { return value.BankId == bankId; });
                if (PendingSelectList.length > 0) {

                    var stAmount = PendingSelectList[0].Amount * -1;
                    if (stAmount != amount) {
                        IsEqual = false;
                        break;
                    }
                }
                else {
                    IsEqual = false;
                    break;
                }
            }
            if (IsEqual == true) {

                $scope.ProcessTransActions();
            }
            else {
                $scope.MSGAlert("",
                    "Adjustments and Cash Book are Not Matched !",
                    false,
                    "red",
                    "btn-red");
            }
        }

    }

    $scope.ProcessTransActions = function () {
        $scope.Submitted = true;

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "OverSixMonthMatching/ProcessTransActions",
            dataType: 'json',
            data: { GLTransactioList: $scope.TransactionGLList, STMTTransactioList: $scope.TransactionStatementList, Remarks: $scope.Remark},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.Remarks = "";
            $scope.ReferenceNo = "";
            $scope.SelectedMode = null;
            $scope.TransactionGLList = [];
            $scope.TransactionStatementList = [];
            $scope.CBTotal = 0;
            $scope.STMTTotal = 0;
            $scope.MSGAlert("",
                "Successfully Processed !",
                false,
                "green",
                "btn-green");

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