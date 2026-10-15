app.controller('UnderRemitenceRemoveCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SelectedMode = null;
    $scope.SelectedAccount = null;
    $scope.Remarks = "";
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.TransactionGLList = [];
  
    $scope.FilterdGLTransList = [];
    $scope.ddDefault = "ALL";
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



    $scope.ClearButtonClicked = function () {


        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.FilterdGLTransList = [];
    }

   
    $scope.ClearAllButtonClicked = function () {
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.FilterdGLTransList = [];
    }
    $scope.PaymentModeChange = function () {

        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.FilterdGLTransList = [];
    }

    $scope.BankChange = function () {
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.FilterdGLTransList = [];
    }

    $scope.ClearReservation = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UnderRemitenceRemove/ClearButtonClicked",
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
            url: WebApiBaseUri + "UnderRemitenceRemove/GetActiveBankMaster",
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
            url: WebApiBaseUri + "UnderRemitenceRemove/GetActivePaymentTypeList",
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

    $scope.ReserveTransActions = function () {


        if ($scope.StartDate == "" ) {
            $scope.MSGAlert("",
                "Please Enter Start Date !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.EndDate == "") {
            $scope.MSGAlert("",
                "Please Enter End Date !",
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
            var SelectedModeId;
            var selectedBankId;
            $scope.Submitted = true;
            //var SelectedModeId;
            if ($scope.SelectedMode == null) {
                SelectedModeId = 0;
            }
            else {
                SelectedModeId = $scope.SelectedMode.ID;
            }
            if ($scope.SelectedAccount == null) {
                selectedBankId = 0;
            }
            else {
                selectedBankId = $scope.SelectedAccount.ID;
            }
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "UnderRemitenceRemove/RetrieveRGLTransActions",
                dataType: 'json',
                data: { BankId: selectedBankId, ModeId: SelectedModeId, StartDate: $scope.StartDate, EndDate: $scope.EndDate },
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
                        "No Data Found !",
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

    $scope.ChangIsSelected = function (selectAll) {
        if (selectAll) {
            $scope.TransactionGLList.forEach(function (entry) {
                entry.IsSelected = true;
            });
        }
        else {
            $scope.TransactionGLList.forEach(function (entry) {
                entry.IsSelected = false;
            });
        }

    }

  

   



    $scope.ValidateAndSave = function () {
       

        $scope.FilterdGLTransList = $filter('filter')($scope.TransactionGLList, { IsSelected: true });
        if ($scope.FilterdGLTransList.length < 1) {
            $scope.MSGAlert("",
                "Please Select Cash Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }
        else if ($scope.Remarks == "") {

            $scope.MSGAlert("",
                "Please Enter Note !",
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
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UnderRemitenceRemove/ProcessTransActions",
            dataType: 'json',
            data: { GLTransactioList: $scope.FilterdGLTransList, Remarks: $scope.Remarks },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.Remarks = "";
            $scope.TransactionGLList = [];
            $scope.FilterdGLTransList = [];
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