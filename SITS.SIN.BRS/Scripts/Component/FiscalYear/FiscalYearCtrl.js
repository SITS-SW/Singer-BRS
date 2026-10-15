app.controller('FiscalYearCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedSTYear = null;
    $scope.SelectedSTMonth = null;
    $scope.SelectedSTDay = null;
    $scope.SelectedEndYear = null;
    $scope.SelectedEndMonth = null;
    $scope.SelectedEndDate = null;
    $scope.AllFiscalYearList = [];
    $scope.Note = "";
    $scope.ISACTIVE = true;
    $scope.ID = 0;
    $scope.Submitted = false;
    $scope.IsSTMonthDisable = true;
    $scope.StartYearList = [{ id: "1", year: "2014" }, { id: "2", year: "2015" }, { id: "3", year: "2016" }, { id: "4", year: "2017" },
        { id: "5", year: "2018" }, { id: "6", year: "2019" }, { id: "7", year: "2020" }, { id: "8", year: "2021" }, { id: "9", year: "2022" }, { id: "10", year: "2023" }, { id: "11", year: "2024" }, { id: "12", year: "2025" }, { id: "13", year: "2026" }];

    $scope.StartMonthList = [{ id: "1", month: "01" }, { id: "2", month: "04" }];
    $scope.StartDayList = [{ id: "1", day: "01" }];

    $scope.EndYearList = [{ id: "1", year: "2014" }, { id: "2", year: "2015" }, { id: "3", year: "2016" }, { id: "4", year: "2017" },
    { id: "5", year: "2018" }, { id: "6", year: "2019" }, { id: "7", year: "2020" }, { id: "8", year: "2021" }, { id: "9", year: "2022" }, { id: "10", year: "2023" }, { id: "11", year: "2024" }, { id: "12", year: "2025" },{ id: "13", year: "2026" },{ id: "14", year: "2027" }];

    $scope.EndMonthList = [{ id: "1", month: "03" }, { id: "2", month: "12" }];
    $scope.EndDayList = [{ id: "1", day: "31" }];

    var init = function () {

        $scope.GetAllFiscalYears();

    };


    $scope.StartYearChange = function (year) {
        $scope.SelectedSTMonth = null;
        $scope.SelectedSTDay = null;
        $scope.SelectedEndYear = null;
        $scope.SelectedEndMonth = null;
        $scope.SelectedEndDate = null;
        if ($scope.SelectedSTYear != null) {
            $scope.IsSTMonthDisable = false;
        }
        else {
            $scope.SelectedSTMonth = null
            $scope.IsSTMonthDisable = true;
        }
    }
    $scope.StartMonthChange = function (month) {
        if ($scope.SelectedSTMonth != null) {
            var stYear = $scope.SelectedSTYear.year;
            var stMonth = $scope.SelectedSTMonth.month;
            var endYear = "";
            var endMonth = "";
            if (stMonth=="01") {
                endMonth = "12";
                endYear = $scope.SelectedSTYear.year;
                $scope.SelectedSTDay = $filter('filter')($scope.StartDayList, { day: "01"})[0];
                $scope.SelectedEndYear = $filter('filter')($scope.EndYearList, { year: endYear })[0];
                $scope.SelectedEndMonth = $filter('filter')($scope.EndMonthList, { month: endMonth })[0];
                $scope.SelectedEndDate = $filter('filter')($scope.EndDayList, { day: "31" })[0];
            }
            if (stMonth=="04") {
                endMonth = "03";
                endYear = (parseInt($scope.SelectedSTYear.year) + 1).toString();
                $scope.SelectedSTDay = $filter('filter')($scope.StartDayList, { day: "01" })[0];
                $scope.SelectedEndYear = $filter('filter')($scope.EndYearList, { year: endYear })[0];
                $scope.SelectedEndMonth = $filter('filter')($scope.EndMonthList, { month: endMonth })[0];
                $scope.SelectedEndDate = $filter('filter')($scope.EndDayList, { day: "31" })[0];
            }
        }
        else {
            $scope.SelectedEndYear = null;
            $scope.SelectedEndMonth = null;
            $scope.SelectedEndDate = null;
        }
    }
    


    $scope.GetAllFiscalYears = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "FiscalYear/GetAllFiscalYears",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AllFiscalYearList = [];
            $scope.AllFiscalYearList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetFiscalYearById = function (x) {
        $scope.DetailId = x;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "FiscalYear/GetFiscalYearById",
            dataType: 'json',
            data: { fiscalYearId: $scope.DetailId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ID = response.data.ID;
            var startDate = new Date(parseInt(response.data.STARTDATE.substr(6)));
            var stMonth = (startDate.getMonth() + 1) + ""; if (stMonth.length == 1) stMonth = "0" + stMonth;
            var stDay = startDate.getDate() + ""; if (stDay.length == 1) stDay = "0" + stDay;
            var stYear = startDate.getFullYear();

            var endDate = new Date(parseInt(response.data.ENDDATE.substr(6)));
            var endMonth = (endDate.getMonth() + 1) + ""; if (endMonth.length == 1) endMonth = "0" + endMonth;
            var endDay = endDate.getDate() + ""; if (endDay.length == 1) endDay = "0" + endDay;
            var endYear = endDate.getFullYear();
            $scope.Note = response.data.NOTE;

            $scope.SelectedSTYear = $filter('filter')($scope.StartYearList, { year: stYear })[0];
            $scope.SelectedSTMonth = $filter('filter')($scope.StartMonthList, { month: stMonth })[0];
            $scope.SelectedSTDay = $filter('filter')($scope.StartDayList, { day: stDay })[0];

            $scope.SelectedEndYear = $filter('filter')($scope.EndYearList, { year: endYear })[0];
            $scope.SelectedEndMonth = $filter('filter')($scope.EndMonthList, { month: endMonth })[0];
            $scope.SelectedEndDate = $filter('filter')($scope.EndDayList, { day: endDay })[0];
            if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
            else $scope.ISACTIVE = false;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

   
    function parseJsonDate(jsonDate) {

        var fullDate = new Date(parseInt(jsonDate.substr(6)));
        var twoDigitMonth = (fullDate.getMonth() + 1) + ""; if (twoDigitMonth.length == 1) twoDigitMonth = "0" + twoDigitMonth;

        var twoDigitDate = fullDate.getDate() + ""; if (twoDigitDate.length == 1) twoDigitDate = "0" + twoDigitDate;
        var currentDate = twoDigitMonth + "/" + twoDigitDate + "/" + fullDate.getFullYear();

        return currentDate;
    };

    $scope.SaveFiscalYear = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;

        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "FiscalYear/SaveFiscalYear",
            dataType: 'json',
            data: {
                ID: $scope.ID, StartYear: $scope.SelectedSTYear.year, StartMonth: $scope.SelectedSTMonth.month, StartDay: $scope.SelectedSTDay.day,
                EndYear: $scope.SelectedEndYear.year, EndMonth: $scope.SelectedEndMonth.month, EndDay: $scope.SelectedEndDate.day, Note: $scope.Note, IsActive: activestatus
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.GetAllFiscalYears();
            $scope.MSGAlert("",
                "Fiscal Year Saved Successfully !",
                false,
                "green",
                "btn-green");

            $scope.ClearForm();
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


    $scope.CheckFiscalYearValidity = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;

        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "FiscalYear/CheckFiscalYearValidity",
            dataType: 'json',
            data: {
                ID: $scope.ID, StartYear: $scope.SelectedSTYear.year, StartMonth: $scope.SelectedSTMonth.month, StartDay: $scope.SelectedSTDay.day,
                EndYear: $scope.SelectedEndYear.year, EndMonth: $scope.SelectedEndMonth.month, EndDay: $scope.SelectedEndDate.day, Note: $scope.Note, IsActive: activestatus
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            if (response.data == "CountOver") {
                $scope.MSGAlert("",
                    "Can not enter more than 2 Open Fiscal Years !",
                    false,
                    "red",
                    "btn-red");
            }
            else if (response.data == "InvalidRange") {
                $scope.MSGAlert("",
                    "Invalid Date Range !",
                    false,
                    "red",
                    "btn-red");
            }
            else if (response.data == "YearExist") {
                $scope.MSGAlert("",
                    "Year Already Exists !",
                    false,
                    "red",
                    "btn-red");
            }
            else if (response.data == "") {
                $scope.SaveFiscalYear();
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
    $scope.ClearForm = function () {
        $scope.SelectedSTYear = null;
        $scope.SelectedSTMonth = null;
        $scope.SelectedSTDay = null;
        $scope.SelectedEndYear = null;
        $scope.SelectedEndMonth = null;
        $scope.SelectedEndDate = null;
        $scope.Note = "";
        $scope.ISACTIVE = true;
        $scope.ID = 0;
        $scope.Submitted = false;
    }
    $scope.ValidatAndSaveFiscalYear = function () {

        switch ($scope.FormValidateFiscalYear()) {
            case 0:
                $scope.CheckFiscalYearValidity();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select Start Year !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Select Start Month !",
                    false,
                    "red",
                    "btn-red");
                break;

        }
    }

    $scope.FormValidateFiscalYear = function () {
        if ($scope.SelectedSTYear == null) {
            return 1;

        }
        if ($scope.SelectedSTMonth == null) {
            return 2;

        }
        return 0;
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