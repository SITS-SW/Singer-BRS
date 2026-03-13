app.controller('HolidaySetupCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.Holiday = "";
    $scope.ISACTIVE = true;
    $scope.ID = 0;
    $scope.Submitted = false;
    $scope.Note = "";
    $scope.AllHolidayList = [];
    $scope.TempHolidayList = [];

    var init = function () {

       $scope.GetAllHolidayList();

    };

    $scope.GetAllHolidayList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "HolidaySetup/GetAllHolidays",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.TempHolidayList = [];
            $scope.TempHolidayList = response.data;
            if ($scope.TempHolidayList.length!=0) {
                for (var i = 0; i < $scope.TempHolidayList.length; i++) {
                    var Holiday = $scope.TempHolidayList[i];
                    var holidayDate = new Date(parseInt(Holiday.DATE.substr(6)));
                    var stMonth = (holidayDate.getMonth() + 1) + ""; if (stMonth.length == 1) stMonth = "0" + stMonth;
                    var stDay = holidayDate.getDate() + ""; if (stDay.length == 1) stDay = "0" + stDay;
                    var stYear = holidayDate.getFullYear();
                    var strdate = stYear + "-" + stMonth + "-" + stDay;
                    $scope.TempHolidayList[i].DATE = strdate;
                }
            }
            $scope.AllHolidayList = $scope.TempHolidayList;
          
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

        $scope.AllHolidayList.push({ 'ID': $scope.ID, 'done': false, 'DATE': $scope.Holiday, 'done': false, 'NOTE': $scope.Note, 'done': false})
        $scope.Note = "";
    }

    function convertToJSONDate(strDate) {
        var splitted = strDate.split("-");
        var newDate = new Date(Date.UTC(splitted[0], (splitted[1] - 1), splitted[2]));
        return '/Date(' + newDate.getTime() + ')/';
    }

    $scope.SaveHolidayMaster = function () {
        var activestatus = "";
        var emailStatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;

        if ($scope.ISEMAIL == true)
            emailStatus = 1;
        else
            emailStatus = 0;


        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "HolidaySetup/SaveHolidayMaster",
            dataType: 'json',
            data: { HolidayList: $scope.AllHolidayList},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;

            $scope.MSGAlert("",
                "Holidays Saved Successfully !",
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
    $scope.RemoveHoliday = function (index) {

        var Holiday = $scope.AllHolidayList[index];
        if (Holiday.ID == 0) {
            $scope.AllHolidayList.splice(index, 1);
        }
        else {
            $scope.RemoveHolidayById(Holiday.ID);
            $scope.AllHolidayList.splice(index, 1);
        }


    }
    $scope.RemoveHolidayById = function (hId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "HolidaySetup/RemoveHolidayById",
            dataType: 'json',
            data: { HId: hId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.ClearForm = function () {
        $scope.Holiday = "";
        $scope.Note = "";
        $scope.ID = 0;
        $scope.GetAllHolidayList();
    }

    $scope.ValidateAndSaveHolidayMaster = function () {
        switch ($scope.FormValidateHolidayMaster()) {
            case 0:
                $scope.SaveHolidayMaster();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Add Holidays !",
                    false,
                    "red",
                    "btn-red");
                break;

        }
    }

    $scope.FormValidateHolidayMaster = function () {
        if ($scope.AllHolidayList.length === 0) {
            return 1;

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
app.directive("dateTimePicker", DatetimePicker);

function DatetimePicker() {
    return {
        restrict: "A",
        require: "ngModel",
        link: function (scope, element, attrs, ngModelCtrl) {
            var parent = $(element).parent();
            var dtp = parent.datetimepicker({
                format: "DD-MM-YYYY hh:mm",
                showTodayButton: true
                //pickTime: true  
            });
            dtp.on("dp.change", function (e) {
                ngModelCtrl.$setViewValue(moment(e.date).format("DD-MM-YYYY hh:mm"));
                scope.$apply();
            });
        }
    };
} 
