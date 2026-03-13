app.controller('RemoveHPBookCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SelectedAccount = null;
    $scope.ExportList = [];
    $scope.Remarks = "";
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.PendingBatchDetailList = [];
    $scope.IFSSentBatchList = [];
    $scope.visibleSend = true;
    $scope.visibelExport = false;
    $scope.FilterdPendingTransList = [];
    $scope.FilterdIFSTransList = [];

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



    $scope.ClearButtonClicked = function () {


        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.TransactionMatchingEntityList = [];
        $scope.PendingBatchDetailList = [];
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.PendingBatchDetailList = [];
        $scope.FilteredAppColumnList = [];
    }




    $scope.ClearAllButtonClicked = function () {
        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.TransactionMatchingEntityList = [];
        $scope.PendingBatchDetailList = [];
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.PendingBatchDetailList = [];
        $scope.FilteredAppColumnList = [];
    }


    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RemoveHPBooking/GetActiveBankMaster",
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


    $scope.ReserveTransActions = function () {

        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RemoveHPBooking/ReserveTransActions",
            dataType: 'json',
            data: { BankId: $scope.SelectedAccount.ID, StartDate: $scope.StartDate, EndDate: $scope.EndDate },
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
                    "Please Select From Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select To Date !",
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
    $scope.ViewClick = function (index) {
        var TransactionEntity = $scope.TransactionMatchingEntityList[index];
        $scope.GetSuggestedTransList(TransactionEntity.ID);

    }


    $scope.GetSuggestedTransList = function (ID) {


        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RemoveHPBooking/GetSuggestedTransList",
            dataType: 'json',
            data: { ID: ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.PendingBatchDetailList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }


    $scope.ValidateAndSent = function () {


        $scope.FilterdAppList = $filter('filter')($scope.TransactionMatchingEntityList, { IsSelected: true });
        $scope.FilteredAppColumnList = [];

        $scope.FilterdAppList.forEach(function (entry) {
            $scope.FilteredAppColumnList.push({ ItemId: entry.ID });
        });
        if ($scope.FilterdAppList.length < 1) {
            $scope.MSGAlert("",
                "Please Select Transaction to Process !",
                false,
                "red",
                "btn-red");

        }
        else {
            $scope.RemoveHpBook();
        }

    }


    $scope.RemoveHpBook = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RemoveHPBooking/RemoveHpBook",
            dataType: 'json',
            data: { FilteredPendinList: $scope.FilteredAppColumnList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            // $scope.PendingBatchDetailList = response.data;
            $scope.Submitted = false;
           
           $scope.ClearAllButtonClicked();
           $scope.MSGAlert("",
               "Successfully Processed !",
               false,
               "green",
               "btn-green");

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    

 

   

    $scope.ValidateDateRange = function () {
        var endDay = new Date($scope.EndDate);
        var startDay = new Date($scope.StartDate);
        var duration = endDay - startDay;
        var diffDate = (endDay - startDay) / (1000 * 60 * 60 * 24);
        var days = Math.round(diffDate);
        if (days > 30) {
            return true;
        }
        return false;
    }



    $scope.ChangIsSelected = function (selectAll) {
        if (selectAll) {
            $scope.TransactionList.forEach(function (entry) {
                entry.IsSelected = true;
            });
        }
        else {
            $scope.TransactionList.forEach(function (entry) {
                entry.IsSelected = false;
            });
        }

    }


    $scope.ValidateAndProcess = function () {


        $scope.FilterdTransList = $filter('filter')($scope.TransactionList, { IsSelected: true });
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