app.controller('SystemsCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.ID = 0;
    $scope.SystemName = "";
    $scope.BrSystemList = [];
    $scope.ISACTIVE = true;
    $scope.Submitted = false;

    $scope.init = function () {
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
        $scope.ID = 0;
        $scope.GetSystemsList();


    };

    $scope.GetSystemsList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Systems/GetAllBrSystems",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.BrSystemList = [];
            $scope.BrSystemList = response.data;
            //console.log(response.data);
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.SaveSystem = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;

        $scope.Submitted = true;

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Systems/SaveSystemDetails",
            dataType: 'json',
            data: { ID: $scope.ID, SystemName: $scope.SystemName,  IsActive: activestatus },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            //$scope.init();
            if ($scope.ID === 0) {
                $scope.MSGAlert("",
                    "System Saved Successfully !",
                    false,
                    "green",
                    "btn-green");
            } else {
                $scope.MSGAlert("",
                    "System Updated Successfully !",
                    false,
                    "green",
                    "btn-green");
            }

            $scope.GetSystemsList();
            $scope.ClearForm();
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

    $scope.ValidatAndSaveSystem = function () {

        switch ($scope.FormValidateSystems()) {
            case 0:
                $scope.SaveSystem();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Enter System Name !",
                    false,
                    "red",
                    "btn-red");
                break;

        }
    }

    $scope.FormValidateSystems = function (actionEvent) {

        if ($scope.SystemName == "") {
            return 1;
        }

        return 0;
    }

    $scope.ClearForm = function () {
        $scope.ID = 0;
        $scope.SystemName = "";
        $scope.ISACTIVE = true;
        $scope.Submitted = false;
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

    $scope.GetSystemById = function (Id) {
        if (typeof (Id) === "undefined") {
            Id = 0;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Systems/GetSelectedBrSystemById",
            dataType: 'json',
            data: { Id: Id },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ID = response.data.ID;
            $scope.SystemName = response.data.NAME;

            $scope.ISACTIVE = response.data.ISACTIVE === 1;
        })
            .catch(function (error) {
                console.error('Error fetching role by ID:', error);
            });
    };

});