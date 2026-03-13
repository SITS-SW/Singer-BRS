app.controller('RSLPeriodCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedYear = null;
    $scope.RSLPeriodID = "";
    $scope.ISACTIVE = true;
    $scope.ID = 0;
    $scope.Submitted = false;
    $scope.Note = "";
    $scope.ActiveFiscalYearList = [];
    $scope.TempFisacalYearList = [];
    $scope.RSLPeriodList = [];
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.itemId = 0;

    var init = function () {
        $scope.GetActiveFiscalYears();

    };

    $scope.GetActiveFiscalYears = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RSLPeriod/GetActiveFiscalYears",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.TempFisacalYearList = [];
            $scope.TempFisacalYearList = response.data;
            if ($scope.TempFisacalYearList.length != 0) {
                for (var i = 0; i < $scope.TempFisacalYearList.length; i++) {
                    var FiscalYear = $scope.TempFisacalYearList[i];
                    var stDate = new Date(parseInt(FiscalYear.STARTDATE.substr(6)));
                    var stMonth = (stDate.getMonth() + 1) + ""; if (stMonth.length == 1) stMonth = "0" + stMonth;
                    var stDay = stDate.getDate() + ""; if (stDay.length == 1) stDay = "0" + stDay;
                    var stYear = stDate.getFullYear();
                    var startDate = stYear + "-" + stMonth + "-" + stDay;
                    var eDate = new Date(parseInt(FiscalYear.ENDDATE.substr(6)));
                    var eMonth = (eDate.getMonth() + 1) + ""; if (eMonth.length == 1) eMonth = "0" + eMonth;
                    var eDay = eDate.getDate() + ""; if (eDay.length == 1) eDay = "0" + eDay;
                    var eYear = eDate.getFullYear();
                    var endDate = eYear + "-" + eMonth + "-" + eDay;
                    $scope.TempFisacalYearList[i].STARTDATE = startDate
                    $scope.TempFisacalYearList[i].ENDDATE = endDate;
                }
            }
            $scope.ActiveFiscalYearList = $scope.TempFisacalYearList;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    
   
    $scope.GetRSLByYear = function (fyId) {
        if (typeof (fyId) == "undefined")
            fyId = 0;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RSLPeriod/GetRSLByYear",
            dataType: 'json',
            data: { FYId: fyId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.RSLPeriodList = [];
            $scope.RSLPeriodList = response.data;
            $scope.RSLPeriodID = "";
            $scope.ID = 0;
            $scope.Submitted = false;
            $scope.Note = "";
            $scope.StartDate = "";
            $scope.EndDate = "";
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    $scope.GetRslPeriodById = function (Id) {
        if (typeof (Id) == "undefined")
            Id = 0;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RSLPeriod/GetRslPeriodById",
            dataType: 'json',
            data: { RId: Id },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ID = response.data.ID;
         
            var startDate = new Date(parseInt(response.data.STARTDATE.substr(6)));
            var stMonth = (startDate.getMonth() + 1) + ""; if (stMonth.length == 1) stMonth = "0" + stMonth;
            var stDay = startDate.getDate() + ""; if (stDay.length == 1) stDay = "0" + stDay;
            var stYear = startDate.getFullYear();
            $scope.StartDate = stYear + "-" + stMonth + "-" + stDay;

            var EndDate = new Date(parseInt(response.data.ENDDATE.substr(6)));
            var eMonth = (EndDate.getMonth() + 1) + ""; if (eMonth.length == 1) eMonth = "0" + eMonth;
            var eDay = EndDate.getDate() + ""; if (eDay.length == 1) eDay = "0" + eDay;
            var eYear = EndDate.getFullYear();
            $scope.EndDate = eYear + "-" + eMonth + "-" + eDay;
            if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
            else $scope.ISACTIVE = false;
            $scope.RSLPeriodID = response.data.RSLPERIODID;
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

    $scope.AddHoliday = function () {

        $scope.AllHolidayList.push({ 'ID': $scope.ID, 'done': false, 'DATE': $scope.Holiday, 'done': false, 'NOTE': $scope.Note, 'done': false })

        $scope.Holiday = "";
        $scope.Note = "";
    }

    function convertToJSONDate(strDate) {
        var splitted = strDate.split("-");
        var newDate = new Date(Date.UTC(splitted[0], (splitted[1] - 1), splitted[2]));
        return '/Date(' + newDate.getTime() + ')/';
    }

    $scope.CheckRslPeriodMaster = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;


        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RSLPeriod/CheckRslPeriodMaster",
            dataType: 'json',
            data: { ID: $scope.ID, yearId: $scope.SelectedYear.ID, startDate: $scope.StartDate, endDate: $scope.EndDate, fiscalStDate: $scope.SelectedYear.STARTDATE, fiscalEndDate: $scope.SelectedYear.ENDDATE, IsActive:activestatus},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data != false) {
                $scope.SaveRSLPeriodMaster();
            }
            else {

                $scope.Submitted = false;
                $scope.MSGAlert("",
                    "RSL Period is not Valid !",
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
    $scope.SaveRSLPeriodMaster = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;


        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "RSLPeriod/SaveRSLPeriodMaster",
            dataType: 'json',
            data: { ID :$scope.ID, yearId: $scope.SelectedYear.ID, startDate: $scope.StartDate, endDate: $scope.EndDate, fiscalStDate: $scope.SelectedYear.STARTDATE, fiscalEndDate: $scope.SelectedYear.ENDDATE,Note:$scope.Note, IsActive: activestatus },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.MSGAlert("",
                "RSL Period Saved Successfully !",
                false,
                "green",
                "btn-green");
            $scope.GetRSLByYear($scope.SelectedYear.ID);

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
        $scope.SelectedYear = null;
        $scope.RSLPeriodID = "";
        $scope.ISACTIVE = true;
        $scope.ID = 0;
        $scope.Submitted = false;
        $scope.Note = "";
        $scope.RSLPeriodList = [];
        $scope.StartDate = "";
        $scope.EndDate = "";
    }

    $scope.ValidateAndSaveRSLPeriod = function () {
        switch ($scope.FormValidateRSLPeriodMaster()) {
            case 0:
                $scope.CheckRslPeriodMaster();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select the Fiscal Year !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Select the Start Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select the End Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Start Date and End Date not Valid !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Check the Start Date with fiscal Year",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Check the End Date with fiscal Year !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Please Check the Start Date with fiscal Year !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 8:
                $scope.MSGAlert("",
                    "Please Check the End Date with fiscal Year !",
                    false,
                    "red",
                    "btn-red");
                break;

        }
    }

    $scope.FormValidateRSLPeriodMaster = function () {
        if ($scope.SelectedYear == null) {
            return 1;

        }
        if ($scope.StartDate== "") {
            return 2;

        }
        if ($scope.EndDate == "") {
            return 3;

        }
        if (new Date($scope.EndDate) <= new Date($scope.StartDate) ) {
            return 4;

        }
        if ((new Date($scope.SelectedYear.STARTDATE) > new Date($scope.StartDate)) || (new Date($scope.SelectedYear.STARTDATE) > new Date($scope.EndDate) )) {
            return 5;

        }
        if ((new Date($scope.SelectedYear.ENDDATE) <= new Date($scope.StartDate)) || (new Date($scope.SelectedYear.ENDDATE) < new Date($scope.EndDate))) {
            return 6;

        }
        if ((new Date($scope.SelectedYear.STARTDATE) > new Date($scope.StartDate)) && (new Date($scope.SelectedYear.ENDDATE) < new Date($scope.StartDate))) {
            return 7;

        }
        if ((new Date($scope.SelectedYear.STARTDATE) >= new Date($scope.EndDate)) && (new Date($scope.SelectedYear.ENDDATE) < new Date($scope.EndDate))) {
            return 8;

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