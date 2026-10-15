app.controller('ReasonSetupCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    SelectedReasonID = null;
    $scope.Reason = "";
    $scope.ISACTIVE = true;
    $scope.ISEMAIL = true;
    $scope.ID = 0;
    $scope.DetailId = 0;
    $scope.Submitted = false;
    $scope.AllReasonList = [];

    var init = function () {

        $scope.GetAllReasonSetup();

    };

    $scope.GetAllReasonSetup = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReasonSetup/GetAllReasonSetup",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AllReasonList = [];
            $scope.AllReasonList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.ReasonIdChange = function (id) {
        if (typeof id == 'undefined') {
            $scope.DetailId = 0;
        }
        else {
            $scope.DetailId = id;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ReasonSetup/GetReasonSetupByID",
            dataType: 'json',
            data: { ID: $scope.DetailId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data != "") {
                $scope.Reason = response.data.REASON;
                if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
                else $scope.ISACTIVE = false;
                if (response.data.ISEMAIL == 1) $scope.ISEMAIL = true;
                else $scope.ISEMAIL = false;
                $scope.Note = response.data.NOTE;
                $scope.ID = response.data.ID;
            }
            else {
                $scope.Reason = "";
                $scope.ISACTIVE = true;
                $scope.ISEMAIL = true;
                $scope.Note = "";
                $scope.ID = 0;
            }

        });
        post.error(function (data, status) {

        });
    }

    $scope.SaveReasonSetup = function () {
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
            url: WebApiBaseUri + "ReasonSetup/SaveReasonSetup",
            dataType: 'json',
            data: { ID: $scope.ID, Reason: $scope.Reason, Note: $scope.Note, IsEmail: emailStatus, IsActive: activestatus },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.GetAllReasonSetup();
            $scope.MSGAlert("",
                "Reason Saved Successfully !",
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

    $scope.ClearForm = function () {
        $scope.SelectedReasonID = null;
        $scope.Reason = "";
        $scope.ISACTIVE = true;
        $scope.ISEMAIL = true;
        $scope.ID = 0;
        $scope.DetailId = 0;
        $scope.Submitted = false;
        $scope.Note = "";
    }
    $scope.ValidatAndSavReasonMaster = function () {

        switch ($scope.FormValidateReasonMaster()) {
            case 0:
                $scope.SaveReasonSetup();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Enter Reason !",
                    false,
                    "red",
                    "btn-red");
                break;
            
        }
    }

    $scope.FormValidateReasonMaster = function () {
        if ($scope.Reason == "") {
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