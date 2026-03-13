app.controller('BankAdjustmentMatchCntrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SelectedMode = null;
    $scope.SelectedAccount = null;
    $scope.ModeList = [{ id: 1, type: "Bank difference" }, { id: 2, type: "Value difference" }, { id: 3, type: "CC Commision" }];
    $scope.Remarks = "";
    $scope.TransactionGLList = [];
    $scope.TransactionStatementList = [];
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

   


   

    $scope.ValidateAndSearch = function () {

        if ($scope.ReferenceNo == "") {
            $scope.MSGAlert("",
                "Please Enter Reference No !",
                false,
                "red",
                "btn-red");
        }
      
        else if ($scope.SelectedMode == null) {
            $scope.MSGAlert("",
                "Please Select a Reference Mode !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "BankAdjustmentMatch/RetrieveAdjustmentTrans",
                dataType: 'json',
                data: { ModeId: $scope.SelectedMode.id, BatchNo:$scope.ReferenceNo  },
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
            url: WebApiBaseUri + "BankAdjustmentMatch/RetrieveRGLTransActions",
            dataType: 'json',
            data: { ModeId: $scope.SelectedMode.id, BatchNo: $scope.ReferenceNo  },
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

  

    

  

    $scope.ValidateAndMatch = function () {
        // $scope.STTot = parseFloat(Math.round($scope.STMTTotal * 10 ^ 2) / 10 ^ 2);
        // $scope.CBTot = parseFloat(Math.round($scope.CBTotal * 10 ^ 2) / 10 ^ 2);
        var IsEqual = true;
        $scope.STTot = $filter('number')($scope.STMTTotal, 2)
        $scope.CBTot = $filter('number')($scope.CBTotal, 2)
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
        else if ($scope.CBTot != $scope.STTot) {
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

                    var stAmount = PendingSelectList[0].Amount;
                    if (stAmount != amount) {
                        IsEqual = false;
                        break;
                    }
                }
                else
                {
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
            url: WebApiBaseUri + "BankAdjustmentMatch/ProcessTransActions",
            dataType: 'json',
            data: { GLTransactioList: $scope.TransactionGLList, STMTTransactioList: $scope.TransactionStatementList, Remarks: $scope.Remarks, selectedMode: $scope.SelectedMode.id},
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