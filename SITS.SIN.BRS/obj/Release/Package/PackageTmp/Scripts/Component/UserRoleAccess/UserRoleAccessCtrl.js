app.controller('UserRoleAccessCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedRole = null;
    $scope.SelectedSystem = null;
    $scope.listRoles = [];
    $scope.listSystems = [];
    $scope.SelectedUser = null;
    $scope.listUsers = [];
    $scope.UserId = 0;
    $scope.submitted = false;
    $scope.AddedBrUserList = [];

    $scope.init = function () {
        $scope.GetBrUsersList();
        $scope.GetSystemList();
    }

    $scope.GetBrUsersList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoleAccess/GetActiveBrUsers",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listUsers = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetSystemList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoleAccess/GetActiveSystems",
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
  $scope.listRoles = [];
        $scope.SelectedRole = null;
    
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoleAccess/GetRolesBySystem",
            dataType: 'json',
            data: { SystemId: $scope.SelectedSystem.ID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listRoles = [];
            $scope.listRoles = response.data;
           
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }


   

    $scope.ValidateAndAddBrUserList = function () {

        switch ($scope.FormValidateAddUserRoleAccess()) {
            case 0:
                $scope.AddBrUserList();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select User Name!",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Select Role Name!",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Duplicate Role Access !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateAddUserRoleAccess = function () {

        if ($scope.SelectedUser == null) {
            return 1;
        }
        if ($scope.SelectedRole == null) {
            return 2;
        }
        if ($scope.CheckDuplicateAccess()) {
            return 3;
        }

        return 0;
    }

    $scope.CheckDuplicateAccess = function () {
        var ExistItemes = $filter('filter')($scope.AddedBrUserList, { 'USERID': $scope.SelectedUser.ID, 'ROLEID': $scope.SelectedRole.ID }, true)
        if (ExistItemes.length == 0) {
            return false;
        }
        else {
            return true;
        }
    }

    $scope.AddBrUserList = function () {
        $scope.AddedBrUserList.push({ 'ID': $scope.UserId = 0, 'done': false, 'ROLEID': $scope.SelectedRole.ID, 'done': false, 'ROLENAME': $scope.SelectedRole.ROLENAME, 'done': false, 'USERNAME': $scope.SelectedUser.USERID, 'done': false, 'USERID': $scope.SelectedUser.ID, 'done': false,'SYSNAME': $scope.SelectedSystem.NAME, 'done': false })
        $scope.SelectedRole = null;
    }

    $scope.GetRoleAccesDetByUser = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoleAccess/GetRoleAccessDetByUser",
            dataType: 'json',
            data: { UserId: $scope.SelectedUser.ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AddedBrUserList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.ClearForm = function () {
        $scope.SelectedRole = null;
        $scope.SelectedUser = null;
        $scope.UserId = 0;
        $scope.submitted = false;
        $scope.AddedBrUserList = [];
        $scope.Submitted = false;
    }

    $scope.RemoveUserRoleAccess = function (index) {

        var person = $scope.AddedBrUserList[index];
        if (person.ID == 0) {
            $scope.AddedBrUserList.splice(index, 1);
        }
        else {
            $scope.RemoveRoleAccessById(person.ID);
            $scope.AddedBrUserList.splice(index, 1);
        }
    }

    $scope.RemoveRoleAccessById = function (cpId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoleAccess/RemoveRoleAccessById",
            dataType: 'json',
            data: { CntcPId: cpId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });
    }

    $scope.ValidatAndSaveUserRoleAccess = function () {

        if ($scope.AddedBrUserList.length === 0) {
            $scope.MSGAlert("",
                "Please Add User Role Access !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.SaveUserRoleAccess();
        }
    }
    $scope.SaveUserRoleAccess = function () {

        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoleAccess/SaveUserRoleAccess",
            dataType: 'json',
            data: { AddedUserList: $scope.AddedBrUserList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;

            $scope.MSGAlert("",
                "Role Access Saved Successfully !",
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

});