app.controller('UserAllocationCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedUser = null;
    $scope.listUsers = [];
    $scope.SelectedRole = null;
    $scope.listRoles = [];
    $scope.SelectedBranch = null;
    $scope.listBranches = [];
    $scope.ISACTIVE = true;
    $scope.ISALLOCATE = true;

    $scope.UserId = 0;
    $scope.submitted = false;
    $scope.AddedUserAllocateList = [];

    $scope.init = function () {
        $scope.GetBrUsersList();
        $scope.GetUserRolesList();
        $scope.GetBranchesList();
    }

    $scope.GetBrUsersList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAllocation/GetActiveBrUsers",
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

    $scope.GetUserRolesList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAllocation/GetActiveUserRoles",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listRoles = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetBranchesList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAllocation/GetActiveBranchList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listBranches = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.ClearForm = function () {
        $scope.SelectedRole = null;
        $scope.SelectedUser = null;
        $scope.SelectedBranch = null;
        $scope.ISACTIVE = true;
        $scope.ISALLOCATE = true;
        $scope.UserId = 0;
        $scope.submitted = false;
        $scope.AddedUserAllocateList = [];
        $scope.Submitted = false;
    }

    $scope.ValidateAndAddUserAllocateList = function () {

        switch ($scope.FormValidateAddUserAllocate()) {
            case 0:
                $scope.AddUserList();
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
                    "Please Select Branch Name!",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Duplicate Role Allocate !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("Warning",
                    "Allocate only one branch per user!",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateAddUserAllocate = function () {

        if ($scope.SelectedUser == null) {
            return 1;
        }
        if ($scope.SelectedRole == null) {
            return 2;
        }
        if ($scope.SelectedBranch == null) {
            return 3;
        }
        if ($scope.CheckDuplicateAccess()) {
            return 4;
        }
        if ($scope.CheckDuplicateBranches()) {
            return 5;
        }

        return 0;
    }

    $scope.CheckDuplicateAccess = function () {
        //console.log($scope.SelectedUser.ID);
        //console.log($scope.SelectedRole.ROLENAME);
        //console.log($scope.SelectedBranch.ID);
        var ExistItemes = $filter('filter')($scope.AddedUserAllocateList, { 'USERID': $scope.SelectedUser.ID.toString(), 'ROLENAME': $scope.SelectedRole.ROLENAME, 'BRANCHID': $scope.SelectedBranch.ID }, true)
        if (ExistItemes.length == 0) {
            return false;
        }
        else {
            return true;
        }
    }

    $scope.CheckDuplicateBranches = function () {
        //console.log('length : '+ $scope.AddedUserAllocateList.length)
        for (var i = 0; i < $scope.AddedUserAllocateList.length; i++) {
            if ($scope.AddedUserAllocateList[i].BRANCHID != $scope.SelectedBranch.ID) {
                return true; // Found a duplicate, return true
            }
        }
        return false; // No duplicates found
    }



    $scope.AddUserList = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;

        var allocatestatus = "";
        if ($scope.ISALLOCATE == true)
            allocatestatus = 1;
        else
            allocatestatus = 0;

        //$scope.AddedUserAllocateList.push({ 'ID': $scope.UserId = 0, 'done': false, 'ROLEID': $scope.SelectedRole.ID, 'done': false, 'ROLENAME': $scope.SelectedRole.ROLENAME, 'done': false, 'USERNAME': $scope.SelectedUser.USERID, 'done': false, 'USERID': $scope.SelectedUser.ID, 'done': false })
        $scope.AddedUserAllocateList.push({
            'ID': $scope.UserId = 0, 'done': false,
            'USERID': $scope.SelectedUser.ID, 'done': false,
            'USERNAME': $scope.SelectedUser.USERID, 'done': false,
            'ROLEID': $scope.SelectedRole.ID, 'done': false,
            'ROLENAME': $scope.SelectedRole.ROLENAME, 'done': false,
            'BRANCHID': $scope.SelectedBranch.ID, 'done': false,
            'BRANCHNAME': $scope.SelectedBranch.NAME, 'done': false,
            'ISACTIVE': activestatus, 'done': false,
            'ISALLOCATE': allocatestatus, 'done': false
        })
        $scope.SelectedRole = null;
    }

    $scope.GetRoleAccesDetByUser = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAllocation/GetRoleAccessDetByUser",
            dataType: 'json',
            data: { UserId: $scope.SelectedUser.ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AddedUserAllocateList = response.data;
            console.log($scope.AddedUserAllocateList);
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.ValidatAndSaveUserRoleAllocate = function () {

        if ($scope.AddedUserAllocateList.length === 0) {
            $scope.MSGAlert("",
                "Please Allocate user roles !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.SaveUserRoleAllocate();
        }
    }

    $scope.SaveUserRoleAllocate = function () {

        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAllocation/SaveUserRoleAllocate",
            dataType: 'json',
            data: { AddedUserList: $scope.AddedUserAllocateList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;

            if (response.data === true) {
                $scope.MSGAlert("",
                    "Role Allocate Saved Successfully !",
                    false,
                    "green",
                    "btn-green");
                $scope.ClearForm();
            } else {
                $scope.MSGAlert("",
                    "Submit Failed !",
                    false,
                    "red",
                    "btn-red");
            }
        })
        .catch(function (error) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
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

    $scope.RemoveUserRoleAllocate = function (index) {

        var person = $scope.AddedUserAllocateList[index];
        console.log(person);
        if (person.ID == 0) {
            $scope.AddedUserAllocateList.splice(index, 1);
        }
        else {
            $scope.RemoveRoleAllocateById(person.ID);
            $scope.AddedUserAllocateList.splice(index, 1);
        }
    }

    $scope.RemoveRoleAllocateById = function (cpId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserAllocation/RemoveRoleAllocateById",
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