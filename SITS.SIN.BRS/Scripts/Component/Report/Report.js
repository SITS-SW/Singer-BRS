app.controller('report', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {
    $scope.names = [];
    $scope.fromDate = "";
    $scope.toDate = "";
    $scope.SelectedBank = null;
    $scope.SelectedYear = null;
    $scope.SelectedMonth = null;
    $scope.SelectedURType = null;
    $scope.SelectedCBTranType = null;
    $scope.listbankAccount = [];
    $scope.SelectPaymentMode = null;
    $scope.listPaymentMode = [];
    $scope.timePeriod = [];
    $scope.DetailId = 0;
    $scope.PaymentId = 0;
    $scope.typesDropDown = null;
    $scope.StatementDropDown = null;
    $scope.BookedLocationDropDown = null;
    $scope.Statements = [];
    $scope.BookedLocations = [];
    $scope.MerchantTypes = [];
    $scope.MerchantTypeDropDown = null;
    $scope.Merchantid = "";
    $scope.listMerchant = [];
    $scope.MerchantID = null;
    $scope.listUserList = [];
    $scope.TresuryUserList = [];
    $scope.ActiveSiteList = [];
    $scope.CBTranTypes = [];
    $scope.AreaList = [];
    $scope.DistrictListByArea = [];
    $scope.SiteListByDist = [];
    $scope.ListChannel = [];
    $scope.URTypes = [];
    $scope.Submitted = false;

    $scope.init = function (id) {
        //  $scope.GetBankMasterList();
        $scope.GetPaymentModeList();
        $scope.GetBankById(id);
        $scope.GetBankMasterList();
        $scope.GetUserList();
       
        $scope.GetMerchantList();
        $scope.GetActiveSiteList();
        $scope.GetAreaList();
        $scope.GetChannelList();
        $scope.GetActiveRslPeriodList();
    }
    $scope.loadSBType = function (type) {
        $scope.typesDropDown = $scope.types[type];
    }

    $scope.loadType = function (type) {
        $scope.typesDropDown = $scope.types[type];
    }
    $scope.loadType = function (type) {
        $scope.StatementDropDown = $scope.Statements[Statement];
    }
    $scope.loadType = function (type) {
        $scope.BookedLocationDropDown = $scope.BookedLocations[BookedLocation];
    }

    $scope.loadPaymentMode = function (mode) {
        $scope.GetPaymentModeById(mode);
    }
    $scope.loadMerchantType = function (type) {
        $scope.MerchantTypeDropDown = $scope.MerchantTypes[MerchantType];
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

    $scope.YearList = [{ Id: 0, Value: 2018 }, { Id: 1, Value: 2019 }, { Id: 2, Value: 2020 }, { Id: 3, Value: 2021 }, { Id: 4, Value: 2022 }, { Id: 5, Value: 2023 }, { Id: 6, Value: 2024 },{ Id: 7, Value: 2025 },{ Id: 8, Value: 2026 }]

    $scope.MonthList = [{ Name: "JANUARY", Value: 1 }, { Name: "FEBRUARY", Value: 2 }, { Name: "MARCH", Value: 3 }, { Name: "APRIL", Value: 4 }, { Name: "MAY", Value: 5 }, { Name: "JUNE", Value: 6 }, { Name: "JULY", Value: 7 }, { Name: "AUGUEST", Value: 8 }, { Name: "SEPTEMBER", Value: 9 }, { Name: "OCTOBER", Value: 10 }, { Name: "NOVEMBER", Value: 11 }, { Name: "DECEMBER", Value: 12 }]

    $scope.PaymentMode = [{ Id: 0, Value: "All" }, { Id: 1, Value: "Credit Card" }, { Id: 2, Value: "Cheque" }, { Id: 3, Value: "Bank Slip" }, { Id: 4, Value: "Western Union" }]

    $scope.DocMode = [{ Id: 1, Value: "Credit Card" }, { Id: 2, Value: "Cheque" }, { Id: 3, Value: "Bank Slip" }, { Id: 4, Value: "Western Union" }]

    $scope.names = ["DNR", "UR", "CNP", "UP", "DNR CC", "UR CC"];

    $scope.types = [{ Id: 0, Value: "DNR" }, { Id: 1, Value: "DNR CC" }, { Id: 2, Value: "CNP" }, { Id: 3, Value: "UP" }, { Id: 4, Value: "UR" }, { Id: 5, Value: "UR CC" }];

    $scope.timePeriod = ["ALL", "0-3 month", "3-6 month", "6-12 month", "Over 1 year"];

    $scope.URTypes = [{ Id: 1, Value: "All" }, { Id: 2, Value: "Outstanding UR" }];

    $scope.CBTranTypes = [{ Id: 1, Value: "All" }, { Id: 2, Value: "Not Reconciled" }];

    $scope.Statements = [{ Id: 1, Value: "CC Statement" }, { Id: 2, Value: "Bank Statement" }];

    $scope.TranStmt = [{ Id: 1, Value: "Bank Statement" },{ Id: 2, Value: "CC Statement" }, { Id: 3, Value: "Merchant Statement" }];

    $scope.RemoveStatus = [{ Id: 1, Value: "Pending" }, { Id: 2, Value: "Approved" }];

    $scope.OverSixStatus = [{ Id: 1, Value: "Not Matched" }, { Id: 2, Value: "Matched" }, { Id: 3, Value: "P/L Transferd" }];

    $scope.AllStatements = [{ Id: 1, Value: "Cash Book" }, { Id: 2, Value: "Bank Statement" }, { Id: 3, Value: "CC Statement" }, { Id: 4, Value: "Merchant Statement" }];

    $scope.TrMoveStatements = [{ Id: 1, Value: "Cash Book" }];
    //{ Id: 2, Value: "Bank Statement" }, { Id: 3, Value: "CC Statement" }

    $scope.BookedLocations = [{ Id: 1, Value: "All" }, { Id: 2, Value: "Admin" }, { Id: 3, Value: "Treasury" }, { Id: 4, Value: "Finance" }];
    $scope.BankWiseCCType = [{ Id: 1, Value: "Bin Wise"}, { Id: 2, Value: "Merchant Wise"}];

    $scope.MerchantTypes = [{ Id: 1, Value: "Bank to Merchant Not Match" }, { Id: 2, Value: "Merchant to CC Not Match" }];

    $scope.AttendedTypes = [{ Id: 1, Value: "Treasury Attended" }, { Id: 2, Value: "Finance Attended" }];

    $scope.SentBankType = [{ Id: 1, Value: "Manual Punch" }, { Id: 2, Value: "Issued Cheque" }, { Id: 3, Value: "HO Deposit" }, { Id: 4, Value: "CC Offline" }];
    $scope.SourceList = [{ id: 1, type: "Cheque" }, { id: 2, type: "Bank Slip" }, { id: 3, type: "Cheque Slip" }, { id: 4, type: "Credit Card" }, { id: 5, type: "Credit Card Settlement" }, { id: 6, type: "Western Union" }, { id: 7, type: "Settlement" }, { id: 8, type: "Others" }];
    $scope.getReport = function () {


        var from = $("#fromDate").val();
        var to = $("#toDate").val();
        var searchText = $("#searchText").val();

        //ASPX page URL to load report
        var src = '../Reports/Accounts_Division/BankRecSummary.aspx?';
        //We can add parameters here
        src = src + "searchText=" + searchText + "&fromDate=" + from + "&toDate=" + to;

        //We can append more than one parameter like below
        //var companyId = 1
        //src = src + "compnayID=" + companyId

        //Create a dynamic iframe here and append this to div tag
        var iframe = '<iframe id="reportFrame" width="100%" height="800px" scrolling="no" frameborder="0" src="' + src + '" allowfullscreen></iframe>';
        $("#divReport").html(iframe);

    },

        $scope.GetBankMasterList = function () {

            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "Report/GetBankMasterList",
                dataType: 'json',
                data: {},
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.listbankAccount = response.data;
            });
            post.error(function (data, status) {
                $scope.submitted = false;

            });

        }

    $scope.GetChannelList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetChannelList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ListChannel = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetActiveRslPeriodList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetActiveRslPeriodList",
            dataType: 'json',
            data: {},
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

    $scope.GetActiveSiteList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetActiveSiteList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ActiveSiteList = [];
            $scope.ActiveSiteList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.GetAreaList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetAreaList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AreaList = [];
            $scope.AreaList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }


    $scope.GetAreaByChannel = function (id) {


        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetAreaByChannel",
            dataType: 'json',
            data: { Id: id },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AreaListByChannel = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
    }


    $scope.GetDistByArea = function (id) {


        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetDistByArea",
            dataType: 'json',
            data: { Id: id },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.DistrictListByArea = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
    }

    $scope.GetSiteByDist = function (id) {


        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetSiteByDist",
            dataType: 'json',
            data: { Id: id },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.SiteListByDist = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
    }

    $scope.IsOtherStSelect = function (id) {

        if (id == 1) {
            $scope.SetOffMethods = [{ Id: 1, Value: "Auto Setoff" }, { Id: 2, Value: "Manual Setoff" }, { Id: 3, Value: "UR Setoff" }];
        }
        else {
            $scope.SetOffMethods = [{ Id: 1, Value: "Auto Setoff" }, { Id: 2, Value: "Manual Setoff" }];
        }

    }

    $scope.GetBankById = function (id) {
        $scope.DetailId = id;

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/BankById",
            dataType: 'json',
            data: { Id: $scope.DetailId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.SelectedBank = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });        
    }

    $scope.GetPaymentModeList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetPaymentMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listPaymentMode = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
    }




    $scope.loadPaymentModeForAdjSum = function (mode) {
        if (mode == 0){
            $scope.SelectPaymentMode = $scope.PaymentMode[0];
        } else if (mode == 1) {
            $scope.SelectPaymentMode = $scope.PaymentMode[1];

        } else if (mode == 2) {
            $scope.SelectPaymentMode = $scope.PaymentMode[2];

        } else if (mode == 3) {
            $scope.SelectPaymentMode = $scope.PaymentMode[3];

        } else if (mode == 4) {
            $scope.SelectPaymentMode = $scope.PaymentMode[4];

        }
    }

    $scope.GetPaymentModeById = function (id) {
        $scope.PaymentId = id;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/PaymentModeById",
            dataType: 'json',
            data: { Pid: $scope.PaymentId},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.SelectPaymentMode = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetUserList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetUserList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listUserList = response.data;
            $scope.TresuryUserList = $filter('filter')($scope.listUserList, { Group: 'Tresury' });
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    } 


    $scope.GetTresuryUsers = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetTresuryUsers",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.TresuryUserList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    } 
    $scope.GetMerchantList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetMerchantList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listMerchant = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetMerchantIdByBank = function (bankId) {
        var BankID = 0;

        if (typeof bankId == 'undefined') {
            BankID = 0;
        }
        else {
            BankID = bankId
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetMerchantListByBank",
            dataType: 'json',
            data: { bankID: BankID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listMerchan = [];
            $scope.listMerchant = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }
    $scope.FormValidateRec = function () {


        if ($scope.SelectedBank != "" && $scope.SelectedYear != null && $scope.SelectedMonth != null)
        {
            $scope.Submitted = true;
        }

        

    }

    
});