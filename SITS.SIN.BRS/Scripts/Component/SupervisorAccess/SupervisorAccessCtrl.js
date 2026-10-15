app.controller('SupervisorAccessCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    
    $scope.SelectedModule = null;
    $scope.listRoles = [];
    $scope.listSystems = [];
    $scope.SelectedUser = null;
    $scope.listUsers = [];
    $scope.UserId = 0;
    $scope.submitted = false;
    $scope.AddedSupervisorList = [];
    $scope.ApproverType = "";
    $scope.ApproverLevel = "";


    $scope.init = function () {
        $scope.GetBrUsersList();
    }
  $scope.listModules = [{ Id: 1, Name: "Transaction Matching" }, { Id: 2, Name: "Transaction Booking" }];


    $scope.GetBrUsersList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SupervisorAccess/GetActiveBrUsers",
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

   

 

   

    $scope.ValidateAndAddSupervisorList = function () {
            


        switch ($scope.FormValidateAddSupervisorAccess()) {
            case 0:
                $scope.AddBrUserList();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select a User !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Select a Module!",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Duplicate Access !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateAddSupervisorAccess = function () {
   

        if ($scope.SelectedUser == null) {
            return 1;
        }
        if ($scope.SelectedModule == null) {
            return 2;
        }

           if($scope.SelectedModule.Id == 1)
           {
              $scope.ApproverType = "UNMATCH";
              $scope.ApproverLevel = "TM";
           }
           else
           {
                $scope.ApproverType = "UNBOOK";
                $scope.ApproverLevel = "TB";
           }
        if ($scope.CheckDuplicateAccess()) {
            return 3;
        }

        return 0;
    }

    $scope.CheckDuplicateAccess = function () {
        var ExistItemes = $filter('filter')($scope.AddedSupervisorList, { 'USERID': $scope.SelectedUser.Name,'APPROVERLEVEL':$scope.ApproverLevel }, true)
        if (ExistItemes.length == 0) {
            return false;
        }
        else {
            return true;
        }
    }

    $scope.AddBrUserList = function () {

        $scope.AddedSupervisorList.push({ 'ID': $scope.UserId = 0, 'done': false, 'USERID': $scope.SelectedUser.USERID, 'done': false, 'APPROVERLEVEL':  $scope.ApproverLevel, 'done': false, 'APPROVERTYPE': $scope.ApproverType, 'done': false })
        $scope.SelectedRole = null;
    }

    $scope.GetSupervisorAccessByUser = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SupervisorAccess/GetSupervisorAccessByUser",
            dataType: 'json',
            data: { UserId: $scope.SelectedUser.USERID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AddedSupervisorList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.ClearForm = function () {
        $scope.SelectedUser = null;
        $scope.UserId = 0;
        $scope.submitted = false;
        $scope.ApproverType = "";
        $scope.ApproverLevel = "";
        $scope.AddedSupervisorList = [];
        $scope.SelectedModule = null;
    }

    $scope.RemoveSupervisorAccess = function (index) {

        var person = $scope.AddedSupervisorList[index];
        if (person.ID == 0) {
            $scope.AddedSupervisorList.splice(index, 1);
        }
        else {
            $scope.RemoveSupervisorById(person.ID);
            $scope.AddedSupervisorList.splice(index, 1);
        }
    }

    $scope.RemoveSupervisorById = function (cpId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SupervisorAccess/RemoveSupervisorById",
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

    $scope.ValidatAndSaveSupervisorAccess = function () {

        if ($scope.AddedSupervisorList.length === 0) {
            $scope.MSGAlert("",
                "Please Add Supervisor Access !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.SaveSupervisorAccess();
        }
    }
    $scope.SaveSupervisorAccess = function () {

        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SupervisorAccess/SaveSupervisorAccess",
            dataType: 'json',
            data: { AddedUserList: $scope.AddedSupervisorList },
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