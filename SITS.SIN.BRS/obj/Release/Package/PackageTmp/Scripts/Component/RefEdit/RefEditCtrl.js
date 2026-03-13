app.controller('RefEditCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedAccount = null;
    $scope.Submitted = false;
    $scope.ActiveBankList = [];
    $scope.MatchingTransactionList = [];
    $scope.TransactionMatchingEntityList = [];
    $scope.DisableProcess = true;
    $scope.disableParam = false;
    $scope.TransactionMatching = false;
    $scope.ValidView = false;
    $scope.ReserveEnable = false;
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.DocNo = "";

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
            url: WebApiBaseUri + "RefNoEdit/GetActiveBankMaster",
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






    $scope.ClearForm = function () {

        $scope.SelectedAccount = null;
        $scope.SelectedMode = null;
        $scope.selectedRslPeriod = null;
        $scope.SelectedSite = null;
        $scope.SelectedTransType = null;
        $scope.Submitted = false;
        $scope.TransactionMatchingEntityList = [];
        $scope.disableParam = false;
        $scope.DisableProcess = true;
        $scope.TotalAmount = 0.0;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.DocNo = "";
    }






    $scope.ValidateAndResreve = function () {
        switch ($scope.FormValidateTransactionResreve()) {
            case 0:
                $scope.ReserveTransActions();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select a Bank Account !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 2:
                $scope.MSGAlert("",
                    "Please Select Start Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select End Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Invalid Date Range !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateTransactionResreve = function () {


        if ($scope.SelectedAccount == null) {
            return 1;
        }

        if ($scope.StartDate == "") {
            return 2;

        }
        if ($scope.EndDate == "") {
            return 3;

        }
        if (new Date($scope.EndDate) < new Date($scope.StartDate)) {
            return 4;

        }

        return 0;

    }


    $scope.ReserveTransActions = function () {

        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RefNoEdit/ReserveTransActions",
            dataType: 'json',
            data: { BankId: $scope.SelectedAccount.ID, StartDate: $scope.StartDate, EndDate: $scope.EndDate, DocumentNo: $scope.DocNo },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.TransactionMatchingEntityList = [];
            $scope.TransactionMatchingEntityList = response.data;
            if ($scope.TransactionMatchingEntityList.length > 0) {

                $scope.DisableProcess = false;
                $scope.Submitted = false;
                $scope.disableParam = true;
            }
            else {
                $scope.DisableProcess = true;
                $scope.disableParam = false;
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
        $scope.SelectedMatchingList = $filter('filter')($scope.TransactionMatchingEntityList, { IsSelected: true });
        if ($filter('filter')($scope.TransactionMatchingEntityList, { IsSelected: true }).length === 0) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }
        else {
            $scope.UnderRemitanceList = $filter('filter')($scope.SelectedMatchingList, { NEWDOCUMENTNO: null }) || $filter('filter')($scope.SelectedMatchingList, { NEWDOCUMENTNO: "" });
            if ($scope.UnderRemitanceList.length === 0) {
                $scope.ProcessTransActions();
            }
            else {
                $scope.MSGAlert("",
                    "Please Check Ref no Correction !",
                    false,
                    "red",
                    "btn-red");
            }

        }

    }

    $scope.ProcessTransActions = function () {
        $scope.Submitted = true;
        $scope.FilterdTransList = $filter('filter')($scope.TransactionMatchingEntityList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RefNoEdit/ProcessTransActions",
            dataType: 'json',
            data: { TransactioList: $scope.FilterdTransList, bankId: $scope.SelectedAccount.ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.Submitted = false;
                $scope.DisableProcess = true;
                $scope.disableParam = false;
                $scope.MSGAlert("",
                    "Successfully Processed !",
                    false,
                    "green",
                    "btn-green");

                $scope.Submitted = false;
                $scope.TransactionMatchingEntityList = [];
                $scope.TotalAmount = 0.0;
            }
            else {
                $scope.Submitted = false;
                $scope.TotalAmount = 0.0;
                $scope.MSGAlert("",
                    "Process Unsuccessfull !",
                    false,
                    "red",
                    "btn-red");
            }

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.TotalAmount = 0.0;
            $scope.MSGAlert("",
                "Process Unsuccessfull !",
                false,
                "red",
                "btn-red");
        });
    }

    $scope.ResreveButtonClicked = function () {

        $scope.ValidateAndResreve();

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