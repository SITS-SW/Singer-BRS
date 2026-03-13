app.controller('AuditTrailerControl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedEvent = null;
    $scope.Submitted = false;
    $scope.AuditEventList = [];
    $scope.fromDate = "";
    $scope.toDate = "";
    $scope.itemId = 0;
    $scope.AuditList = [];

    var init = function () {

    };

 

    $scope.ClearForm = function () {
        $scope.SelectedEvent = null;
        $scope.Submitted = false;
        $scope.AuditEventList = [];
        $scope.fromDate = "";
        $scope.toDate = "";
    }

    $scope.ValidateViewAudit = function () {
        $("#report1").hide();


        switch ($scope.FormValidateViewAudit()) {
            case 0:
                $scope.ViewAuditTrailer();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select From Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Select To Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Invalid Date Range",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.ViewAuditTrailer = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "AuditTrailer/ViewAuditTrailer",
            dataType: 'json',
            data: { fromdate: $scope.fromDate, todate: $scope.toDate },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AuditEventList = [];
            $scope.AuditEventList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.ViewAuditTrailerInRDLC = function (x, y ) {

        $scope.fromDate = x;
        $scope.toDate = y;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "AuditTrailer/AuditTrailer",
            dataType: 'json',
            data: {
                fromDate: $scope.fromDate,
                toDate: $scope.toDate
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AuditList = response.data;       
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.FormValidateViewAudit = function () {
       
        if ($scope.fromDate == "") {
            return 1;

        }
        if ($scope.toDate == "") {
            return 2;

        }
        if (new Date($scope.toDate) <= new Date($scope.fromDate)) {
            return 3;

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

    $scope.ShowReport = function () {     
        $("#report1").show();
    };

    init();
});