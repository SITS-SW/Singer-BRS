app.controller('UserLoginManageCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedUser = null;
    $scope.listUsers = [];
    $scope.Submitted = false;
    //$scope.date = new Date().toISOString().substring(0, 10);



    $scope.init = function () {
        $scope.GetBrUsersList();
    }

    $scope.GetBrUsersList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserLoginManage/GetActiveBrUsers",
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

    };

    $scope.ClearForm = function () {
        console.log($scope.SelectedUser);
        $scope.SelectedUser = null;
    };


    $scope.resetPassword = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserLoginManage/ResetUserPassword",
            dataType: 'json',
            data: { userId: $scope.SelectedUser.USERID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            if (response.data.emailFailed) {
                $scope.MSGAlert("Warning", response.data.message, false, "orange", "btn-orange");
            } else if (response.data.success) {
                $scope.MSGAlert("Success", response.data.message, false, "green", "btn-green");
            } else {
                $scope.MSGAlert("Fail", "Failed to reset password!", false, "red", "btn-red");
            }
            $scope.ClearForm();
        }, function (error) {
            $scope.Submitted = false;
            $scope.MSGAlert("Error", "Submit Failed!", false, "red", "btn-red");
        });
    };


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