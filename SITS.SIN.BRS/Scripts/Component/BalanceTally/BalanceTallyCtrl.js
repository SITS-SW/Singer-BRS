app.controller('BalanceTallyCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SourceList = [{id: "1", type: "Cash Book"}, {id: "2", type: "Bank Statement"}];
    $scope.SelectedSource = null;
    $scope.DocumentNo = "";
    $scope.Lyear = "";
    $scope.Lmonth = "";
    $scope.SelectedAccount = null;
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.TransactionInquiryList = [];
    $scope.YearList = [{ id: 1, year: "2017" },
        { id: 2, year: "2018" }, { id: 3, year: "2019" }, { id: 4, year: "2020" }, { id: 5, year: "2021" }, { id: 6, year: "2022" }, { id: 7, year: "2023" }, { id: 8, year: "2024" }, { id: 8, year: "2025" }];

    $scope.MonthList = [{ id: 1, month: "January" },
        { id: 2, month: "February" }, { id: 3, month: "March" }, { id: 4, month: "April" }, { id: 5, month: "May" }, { id: 6, month: "June" }, { id: 7, month: "July" }, { id: 8, month: "August" }, { id: 9, month: "September" }, { id: 10, month: "October" }, { id: 11, month: "November" }, { id: 12, month: "December" }];
    $scope.Amount = 0;
    $scope.SelectedMonth = null;
    $scope.SelectedYear = null;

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

        $scope.SelectedSource = null;
        $scope.SelectedAccount = null;
        $scope.SelectedMonth = null;
        $scope.SelectedYear = null;
        $scope.StartDate = "";
        $scope.Amount = 0;
        $scope.Lyear = "";
        $scope.Lmonth = "";
    }

  
  

    $scope.SourceChange = function () {
        $scope.SelectedAccount = null;
        $scope.SelectedMonth = null;
        $scope.SelectedYear = null;
        $scope.StartDate = "";
        $scope.Amount = 0;
        $scope.Lyear = "";
        $scope.Lmonth = "";
    }

    $scope.ClearAll = function () {
        $scope.SelectedAccount = null;
        $scope.SelectedSource = null;
        $scope.SelectedMonth = null;
        $scope.SelectedYear = null;
        $scope.StartDate = "";
        $scope.Amount = 0;
    }
    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BalanceTally/GetActiveBankMaster",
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

    $scope.BankChange = function () {
        var source = "";
        if ($scope.SelectedSource == null) {
            source = "";
        }
        else {
            source = $scope.SelectedSource.type;
        }

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BalanceTally/BankChange",
            dataType: 'json',
            data: { BankId: $scope.SelectedAccount.ID, Source: source },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Lyear = response.data.YEAR;
            $scope.Lmonth = response.data.MONTH;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.ValidateAndProcess = function () {

        if ($scope.SelectedSource == null) {
            $scope.MSGAlert("",
                "Please Select Source Type !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedAccount == null) {
            $scope.MSGAlert("",
                "Please select a Bank !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.Amount == 0 || $scope.Amount == "" || $scope.Amount == null) {
            $scope.MSGAlert("",
                "Please enter valid amount !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedYear == null) {
            $scope.MSGAlert("",
                "Please Select an Year !",
                false,
                "red",
                "btn-red");

        }
        else if ($scope.SelectedMonth == "") {
            $scope.MSGAlert("",
                "Please Select a Month !",
                false,
                "red",
                "btn-red");

        }
        else {
            var bankid;
            if ($scope.SelectedAccount == null) {
                bankid = 0;
            }
            else {
                bankid = $scope.SelectedAccount.ID;
            }

            if ($scope.Amount == "" || $scope.Amount == null) {
                $scope.Amount = 0;
            }
            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "BalanceTally/ValidateAndProcess",
                dataType: 'json',
                data: { Source: $scope.SelectedSource.type, Syear: $scope.SelectedYear.year, Smonth: $scope.SelectedMonth.id, BankId: bankid, Amount: $scope.Amount },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                var tot = 0;
                var test = response.data;
                if (response.data == 'allreadyallied' ) {
                    $scope.MSGAlert("",
                        "Balance Allready Tallied !",
                        false,
                        "red",
                        "btn-red");
                }
                else if (response.data == 'prevmonthnottallied') {
                    $scope.MSGAlert("",
                        "Previous Month Not Tallied !",
                        false,
                        "red",
                        "btn-red");
                }
                else if (response.data == 'rslnotfreazed') {
                    $scope.MSGAlert("",
                        "RSL Periods Not Freezed !",
                        false,
                        "red",
                        "btn-red");
                }
                else if (response.data == 'baldiff') {
                    $scope.MSGAlert("",
                        "Balance Not Tallied !",
                        false,
                        "red",
                        "btn-red");
                } else if (response.data == 'Error') {
                    $scope.MSGAlert("",
                        "Submit Failed !",
                        false,
                        "red",
                        "btn-red");
                }
                else if (response.data == 'success') {
                    $scope.MSGAlert("",
                        "Balance Succesfully Tallied !",
                        false,
                        "green",
                        "btn-green");
                    $scope.ClearAll();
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