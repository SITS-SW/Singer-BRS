app.controller('UserAccessCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedUserRole = null;
    $scope.SelectedSystem = null;
    $scope.ISACTIVE = true;
    $scope.ID = 0;
    $scope.Submitted = false;
    $scope.SystemModuleList = [];
    $scope.UserRoleList = [];
    $scope.listSystems=[];

    var init = function () {
        $scope.Submitted = false;
        $scope.GetSystemList();
    };

    $scope.GetActiveUserRole = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAccess/GetActiveUserRole",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.UserRoleList = [];
            $scope.UserRoleList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

  $scope.GetSystemList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAccess/GetActiveSystems",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listSystems = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

 $scope.SystemChange = function () {
  $scope.UserRoleList = [];
        $scope.SelectedUserRole = null;
 $scope.SystemModuleList = [];
    
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAccess/GetRolesBySystem",
            dataType: 'json',
            data: { SystemId: $scope.SelectedSystem.ID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.UserRoleList = [];
            $scope.UserRoleList = response.data;
           
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

 

    $scope.GetSystemModuleByRole = function (id) {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAccess/GetSystemModuleByRole",
            dataType: 'json',
            data: { ID: id,SystemId: $scope.SelectedSystem.ID  },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            //console.log(response.data);
            if (response.data != "") {
                $scope.SystemModuleList = [];
                $scope.SystemModuleList = response.data;
            }
            else
            {
                $scope.SystemModuleList = [];
            }

        });
        post.error(function (data, status) {

        });
    }

    $scope.SaveUserAccess = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAccess/SaveUserAccess",
            dataType: 'json',
            data: { SystemModuleList: $scope.SystemModuleList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;

            $scope.MSGAlert("",
                "Module Access Saved Successfully !",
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
        $scope.SelectedUserRole = null;
        $scope.SystemModuleList = [];
        $scope.Submitted = false;
    }
    $scope.ValidatAndSaveUserAccess = function () {

        switch ($scope.FormValidateUserAccess()) {
            case 0:
                $scope.SaveUserAccess();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select a User Role !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateUserAccess = function () {
        if ($scope.SelectedUserRole == null) {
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