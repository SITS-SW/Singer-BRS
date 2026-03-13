app.controller('TransRemoveCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SelectedAccount = null;
    $scope.Remarks = "";
    $scope.DocumentNo = "";
    $scope.VoucherNo = "";
    $scope.SelectedRSLPeriod = null;
    $scope.TransactionList = [];
    $scope.FilterdTransList = [];
    $scope.FilteredColumnList = [];
    $scope.SelectedSource = null;
    $scope.Remarks = "";
    $scope.SourceList = [{ id: 1, type: "Cash Book" }, { id: 2, type: "Bank Statement" }, { id: 3, type: "CC Statement" }, { id: 4, type: "Merchant Statement" }];
    $scope.ddDefault = "Select";
    $scope.sourceId = 0;
    $scope.BankId = 0;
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

    $scope.GetActiveRslByTypeBank = function (sId,bId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransRemove/GetActiveRslByTypeBank",
            dataType: 'json',
            data: { SourceId: sId, BankId: bId},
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

    $scope.ClearButtonClicked = function () {


        $scope.SelectedAccount = null;
        $scope.SelectedRSLPeriod = null;
        $scope.TransactionList = [];
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
        $scope.SelectedSource = null;
        $scope.DocumentNo = "";
        $scope.VoucherNo = "";
    }


    $scope.ClearAllButtonClicked = function () {
        $scope.Remarks = "";
        $scope.SelectedAccount = null;
        $scope.SelectedRSLPeriod = null;
        $scope.SelectedSource = null;
        $scope.TransactionList = [];
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
        $scope.DocumentNo = "";
        $scope.VoucherNo = "";
    }
    $scope.SourceChange = function (typeId) {
        if (typeof (typeId) == "undefined") {
            $scope.sourceId = 0;
        }
        else {
            $scope.sourceId = typeId;
        }
        

       
        $scope.GetActiveRslByTypeBank($scope.sourceId, $scope.BankId);
        $scope.TransactionList = [];
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
    }

    $scope.BankChange = function (bankId) {
        if (typeof (bankId) == "undefined") {
            $scope.BankId = 0;
        }
        else {
            $scope.BankId = bankId;
        }
        $scope.GetActiveRslByTypeBank($scope.sourceId, $scope.BankId);
        $scope.TransactionList = [];
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
    }
    $scope.RslChange = function () {
        $scope.TransactionList = [];
        $scope.FilterdTransList = [];
        $scope.FilteredColumnList = [];
    }

    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransRemove/GetActiveBankMaster",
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

  

    $scope.ValidateAndReserveTransActions = function () {


        if ($scope.SelectedSource == null) {
            $scope.MSGAlert("",
                "Please Select a Source !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedAccount == null) {
            $scope.MSGAlert("",
                "Please Select an Account !",
                false,
                "red",
                "btn-red");
        }
        else if (($scope.SelectedRSLPeriod == null)) {
            $scope.MSGAlert("",
                "Please Select a RSL Period !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.ValidateTransReserve();   
        }


       
    }

    $scope.ValidateTransReserve = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransRemove/ValidateTransReserve",
            dataType: 'json',
            data: { BankId: $scope.SelectedAccount.ID, RSLId: $scope.SelectedRSLPeriod.ID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.RetrieveTransActions();
            }
            else {

                $scope.MSGAlert("",
                    "Please Try Again Later, Matching Process is Ongoing!",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }


  

    $scope.RetrieveTransActions = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransRemove/RetrieveTransActions",
            dataType: 'json',
            data: { TypeId: $scope.SelectedSource.id, BankId: $scope.SelectedAccount.ID, RSLId: $scope.SelectedRSLPeriod.ID, DocNo:$scope.DocumentNo,VoucherNo:$scope.VoucherNo},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            var tot = 0;
            $scope.TransactionList = [];
            $scope.TransactionList = response.data;
            if ($scope.TransactionList.length > 0) {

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







    $scope.ValidateAndSave = function () {


        $scope.FilterdTransList = $filter('filter')($scope.TransactionList, { IsSelected: true });
        $scope.FilteredColumnList = [];

        $scope.FilterdTransList.forEach(function (entry) {
            $scope.FilteredColumnList.push({ ItemId: entry.ID });
        });
        if ($scope.FilterdTransList.length < 1) {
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
            url: WebApiBaseUri + "TransRemove/ProcessTransActions",
            dataType: 'json',
            data: { FiteredIdList: $scope.FilteredColumnList, TypeId: $scope.SelectedSource.id, BankId: $scope.SelectedAccount.ID, RSLId: $scope.SelectedRSLPeriod.ID, DocNo: $scope.DocumentNo, VoucherNo: $scope.VoucherNo, Remarks: $scope.Remarks},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.Remarks = "";
            $scope.TransactionList = [];
            $scope.FilterdTransList = [];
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