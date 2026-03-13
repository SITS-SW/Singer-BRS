app.controller('UserBankAccessCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedBank = null;
    $scope.listbankAccount = [];
    $scope.SelectedUser = null;
    $scope.listUserList = [];
    $scope.UserId = 0;
    $scope.submitted = false;
    $scope.AddedLdapUserList = [];
    $scope.init = function () {
        $scope.GetBankMasterList();
        $scope.GetLdapUserList();
    }
    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserBankAccess/GetBankMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listbankAccount = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }

    $scope.GetLdapUserList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserBankAccess/GetAllLdapUserList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listUserList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }


    $scope.ValidateAndAddLdapUserList = function () {

        switch ($scope.FormValidateAddUser()) {
            case 0:
                $scope.AddLdapUserList();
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
                    "Please Select Bank Name!",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Duplicate Bank Access !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateAddUser = function () {

        if ($scope.SelectedUser == null) {
            return 1;
        }
        if ($scope.SelectedBank == null) {
            return 2;
        }
        if ($scope.CheckDuplicateAccess()) {
            return 3;
        }
       
        return 0;
    }

    $scope.CheckDuplicateAccess = function () {
        var ExistItemes = $filter('filter')($scope.AddedLdapUserList, { 'NAME': $scope.SelectedUser.UID, 'BANKMASTERID': $scope.SelectedBank.ID }, true)
        if (ExistItemes.length == 0) {
            return false;
        } 
        else {
            return true;
        }
    }

    $scope.AddLdapUserList = function () {
        $scope.AddedLdapUserList.push({ 'ID': $scope.UserId = 0, 'done': false, 'BANKMASTERID': $scope.SelectedBank.ID, 'done': false, 'BANKNAME': $scope.SelectedBank.NAME, 'done': false, 'NAME': $scope.SelectedUser.UID, 'done': false})
        $scope.SelectedBank = null;
    }

    $scope.GetBankAccesDetByUser = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserBankAccess/GetBankAccesDetByUser",
            dataType: 'json',
            data: {UserId: $scope.SelectedUser.UID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AddedLdapUserList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    $scope.ValidatAndSaveUserBankAccess = function () {

        if ($scope.AddedLdapUserList.length === 0)
        {
            $scope.MSGAlert("",
                "Please Add User Bank Access !",
                false,
                "red",
                "btn-red");
        }
        else
        {
            $scope.SaveUserBankAccess();
        }
    }
    $scope.SaveUserBankAccess = function () {
       
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserBankAccess/SaveUserBankAccess",
            dataType: 'json',
            data: { AddedUserList: $scope.AddedLdapUserList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;

            $scope.MSGAlert("",
                "Bank Access Saved Successfully !",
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

    $scope.RemoveUserBankAccess = function (index) {

        var person = $scope.AddedLdapUserList[index];
        if (person.ID == 0) {
            $scope.AddedLdapUserList.splice(index, 1);
        }
        else {
            $scope.RemoveBankAccessById(person.ID);
            $scope.AddedLdapUserList.splice(index, 1);
        }
    }

    $scope.RemoveBankAccessById = function (cpId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserBankAccess/RemoveBankAccessById",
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
    
    $scope.ClearForm = function () {
        $scope.SelectedBank = null;
        $scope.SelectedUser = null;
        $scope.UserId = 0;
        $scope.submitted = false;
        $scope.AddedLdapUserList = [];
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


});