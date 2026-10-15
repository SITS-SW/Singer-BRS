app.controller('RecApprovalCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedYear = null;
    $scope.SelectedMonth = null;
    $scope.SelectedBank = null;
    $scope.RecSummery = null;
    $scope.ItemId = 0;
    $scope.LE_BAL = 0;
    $scope.URAMOUNT = 0;
    $scope.CNPAMOUNT = 0;
    $scope.INTER_BANK_ADJ_BANK = 0;
    $scope.VALUECHANGTOT = 0;
    $scope.PLUSTOTAL = 0;
    $scope.DNRAMOUNT = 0;
    $scope.UPAMOUNT = 0;
    $scope.INTER_BANK_ADJ_CASHBOOK = 0;
    $scope.COMMISIONAMOUNT = 0;
    $scope.MINUSTOTAL = 0;
    $scope.LESSMINADDPLUSBALANCE = 0;
    $scope.BANKBALANCE = 0;
    $scope.DIFFERENCE = 0;
    $scope.IsAuthorized = false;
    $scope.Submitted = false;
    $scope.init = function () {
        //  $scope.GetBankMasterList();

        $scope.GetBankMasterList();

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
            $scope.CheckAuthorized();


        });
        post.error(function (data, status) {

        });

    }

    $scope.CheckAuthorized = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecApproval/CheckAuthorized",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.IsAuthorized = true;
                $scope.GetPendingApproval();
            }
            else {
                $scope.IsAuthorized = false;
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

    $scope.GetPendingApproval = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecApproval/GetPendingApproval",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ApprovalList = [];
            $scope.ApprovalList = response.data;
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

    $scope.ViewClick = function (index) {
        var ApproveEntity = $scope.ApprovalList[index];
        $scope.GetDetailList(ApproveEntity.Id);

    }

    $scope.GetDetailList = function (ID) {


        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecApproval/GetDetailList",
            dataType: 'json',
            data: { ItemId: ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ItemDetailList = null;
            $scope.ItemDetailList = response.data;
            $scope.ItemId = $scope.ItemDetailList.ItemId;
            $scope.LE_BAL = $scope.ItemDetailList.LE_BAL;
            $scope.URAMOUNT = $scope.ItemDetailList.URAMOUNT;
            $scope.CNPAMOUNT = $scope.ItemDetailList.CNPAMOUNT;
            $scope.INTER_BANK_ADJ_BANK = $scope.ItemDetailList.INTER_BANK_ADJ_BANK;
            $scope.VALUECHANGTOT = $scope.ItemDetailList.VALUECHANGTOT;
            $scope.PLUSTOTAL = $scope.ItemDetailList.PLUSTOTAL;
            $scope.DNRAMOUNT = $scope.ItemDetailList.DNRAMOUNT;
            $scope.UPAMOUNT = $scope.ItemDetailList.UPAMOUNT;
            $scope.INTER_BANK_ADJ_CASHBOOK = $scope.ItemDetailList.INTER_BANK_ADJ_CASHBOOK;
            $scope.COMMISIONAMOUNT = $scope.ItemDetailList.COMMISIONAMOUNT;
            $scope.MINUSTOTAL = $scope.ItemDetailList.MINUSTOTAL;
            $scope.LESSMINADDPLUSBALANCE = $scope.ItemDetailList.LESSMINADDPLUSBALANCE;
            $scope.BANKBALANCE = $scope.ItemDetailList.BANKBALANCE;
            $scope.DIFFERENCE = $scope.ItemDetailList.DIFFERENCE;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.loadYear = function (year) {
        if (year == 2018)
            $scope.SelectedYear = $scope.YearList[0];
        else if (year == 2019)
         $scope.SelectedYear = $scope.YearList[1];
        else if (year == 2020)
            $scope.SelectedYear = $scope.YearList[2];
        else if (year == 2021)
            $scope.SelectedYear = $scope.YearList[3];
        else if (year == 2022)
            $scope.SelectedYear = $scope.YearList[4];
 else if (year == 2023)
            $scope.SelectedYear = $scope.YearList[5];
 else if (year == 2024)
            $scope.SelectedYear = $scope.YearList[6];
 else if (year == 2025)
            $scope.SelectedYear = $scope.YearList[7];
 else if (year == 2026)
            $scope.SelectedYear = $scope.YearList[8];
    }

    $scope.loadMonth = function (month) {
        if (month == 1)
            $scope.SelectedMonth = $scope.MonthList[0];
        else if (month == 2)
            $scope.SelectedMonth = $scope.MonthList[1];
        else if (month == 3)
            $scope.SelectedMonth = $scope.MonthList[2];
        else if (month == 4)
            $scope.SelectedMonth = $scope.MonthList[3];
        else if (month == 5)
            $scope.SelectedMonth = $scope.MonthList[4];
        else if (month == 6)
            $scope.SelectedMonth = $scope.MonthList[5];
        else if (month == 7)
            $scope.SelectedMonth = $scope.MonthList[6];
        else if (month == 8)
            $scope.SelectedMonth = $scope.MonthList[7];
        else if (month == 9)
            $scope.SelectedMonth = $scope.MonthList[8];
        else if (month == 10)
            $scope.SelectedMonth = $scope.MonthList[9];
        else if (month == 11)
            $scope.SelectedMonth = $scope.MonthList[10];
        else if (month == 12)
            $scope.SelectedMonth = $scope.MonthList[11];

    }

    $scope.YearList = [{ Id: 0, Value: 2018 }, { Id: 1, Value: 2019 }, { Id: 2, Value: 2020 }, { Id: 3, Value: 2021 }, { Id: 4, Value: 2022 }, { Id: 5, Value: 2023 }, { Id: 6, Value: 2024 }, { Id: 7, Value: 2025 }, { Id: 8, Value: 2026 }]

    $scope.MonthList = [{ Name: "JANUARY", Value: 1 }, { Name: "FEBRUARY", Value: 2 }, { Name: "MARCH", Value: 3 }, { Name: "APRIL", Value: 4 }, { Name: "MAY", Value: 5 }, { Name: "JUNE", Value: 6 }, { Name: "JULY", Value: 7 }, { Name: "AUGUEST", Value: 8 }, { Name: "SEPTEMBER", Value: 9 }, { Name: "OCTOBER", Value: 10 }, { Name: "NOVEMBER", Value: 11 }, { Name: "DECEMBER", Value: 12 }]


    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecApproval/GetBankMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listbankAccount = response.data;
            $scope.submitted = false;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.ValidateAndView = function () {
        switch ($scope.FormValidateRecSumApprove()) {
            case 0:
                $scope.ValidateExistingApproval();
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

    $scope.FormValidateRecSumApprove = function () {


        if ($scope.SelectedBank == null) {
            return 1;
        }

        if ($scope.SelectedYear == "") {
            return 2;

        }
        if ($scope.SelectedMonth == "") {
            return 3;

        }

        return 0;

    }

    $scope.ValidateExistingApproval = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecApproval/ValidateExistingApproval",
            dataType: 'json',
            data: { Year: $scope.SelectedYear.Value, Month: $scope.SelectedMonth.Value, Bank: $scope.SelectedBank.ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ValidStatus = response.data;
            if ($scope.ValidStatus == 0) {
                $scope.ViewRecSummary();
            }
            else if ($scope.ValidStatus == 1) {
                $scope.MSGAlert("",
                    "Pending Approval Exist !",
                    false,
                    "red",
                    "btn-red");
            }
            else if ($scope.ValidStatus == 2) {
                $scope.MSGAlert("",
                    "Approved Report Exist !",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {

        });

    }

    $scope.ValidateAndApprove = function (approval) {



        if ($scope.ItemId == 0) {
            $scope.MSGAlert("",
                "Please Select Item to Process !",
                false,
                "red",
                "btn-red");

        }

        else {
            $scope.ProcessApproval(approval);
        }

    }

    $scope.ValidatAndSubmit = function () {

        //if ($scope.DIFFERENCE != 0) {
        //    $scope.MSGAlert("",
        //        "Report not Tallied !",
        //        false,
        //        "red",
        //        "btn-red");
        //}

        $scope.SubmitApproval();

    }

  $scope.ClearData = function () {

           $scope.ItemId = 0;
            $scope.LE_BAL = 0;
            $scope.URAMOUNT = 0;
            $scope.CNPAMOUNT = 0;
            $scope.INTER_BANK_ADJ_BANK = 0;
            $scope.VALUECHANGTOT = 0;
            $scope.PLUSTOTAL = 0;
            $scope.DNRAMOUNT = 0;
            $scope.UPAMOUNT = 0;
            $scope.INTER_BANK_ADJ_CASHBOOK = 0;
            $scope.COMMISIONAMOUNT = 0;
            $scope.MINUSTOTAL = 0;
            $scope.LESSMINADDPLUSBALANCE = 0;
            $scope.BANKBALANCE = 0;
            $scope.DIFFERENCE = 0;

    }

    $scope.SubmitApproval = function () {
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecApproval/SubmitApproval",
            dataType: 'json',
            data: { itemId: $scope.ItemId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.MSGAlert("",
                "Successfully Submitted !",
                false,
                "green",
                "btn-green");
          $scope.ClearData();
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    $scope.ViewRecSummary = function () {
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecApproval/ViewRecSummary",
            dataType: 'json',
            data: { Year: $scope.SelectedYear.Value, Month: $scope.SelectedMonth.Value, Bank: $scope.SelectedBank.ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            $scope.RecSummery = response.data;
            $scope.ItemId = $scope.RecSummery.ItemId;
            $scope.LE_BAL = $scope.RecSummery.LE_BAL;
            $scope.URAMOUNT = $scope.RecSummery.URAMOUNT;
            $scope.CNPAMOUNT = $scope.RecSummery.CNPAMOUNT;
            $scope.INTER_BANK_ADJ_BANK = $scope.RecSummery.INTER_BANK_ADJ_BANK;
            $scope.VALUECHANGTOT = $scope.RecSummery.VALUECHANGTOT;
            $scope.PLUSTOTAL = $scope.RecSummery.PLUSTOTAL;
            $scope.DNRAMOUNT = $scope.RecSummery.DNRAMOUNT;
            $scope.UPAMOUNT = $scope.RecSummery.UPAMOUNT;
            $scope.INTER_BANK_ADJ_CASHBOOK = $scope.RecSummery.INTER_BANK_ADJ_CASHBOOK;
            $scope.COMMISIONAMOUNT = $scope.RecSummery.COMMISIONAMOUNT;
            $scope.MINUSTOTAL = $scope.RecSummery.MINUSTOTAL;
            $scope.LESSMINADDPLUSBALANCE = $scope.RecSummery.LESSMINADDPLUSBALANCE;
            $scope.BANKBALANCE = $scope.RecSummery.BANKBALANCE;
            $scope.DIFFERENCE = $scope.RecSummery.DIFFERENCE;
            $scope.submitted = false;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.ClearForm = function () {
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RecApproval/ClearForm",
            dataType: 'json',
            data: { itemId: $scope.ItemId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.MSGAlert("",
                "Successfully Submitted !",
                false,
                "green",
                "btn-green");
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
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

    $scope.init();


});