app.controller('HPBookingCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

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
            url: WebApiBaseUri + "HPBooking/GetActiveBankMaster",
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


  

    $scope.ValidateAndProcess = function () {

        if ($scope.SelectedAccount == null) {
            $scope.MSGAlert("",
                "Please Select a Bank !",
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
            url: WebApiBaseUri + "HPBooking/ProcessTransActions",
            dataType: 'json',
            data: { bankId: $scope.SelectedAccount.ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.Submitted = false;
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