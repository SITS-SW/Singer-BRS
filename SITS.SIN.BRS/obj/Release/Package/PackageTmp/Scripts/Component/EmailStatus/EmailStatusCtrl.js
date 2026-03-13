app.controller('EmailStatusCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.NotFoundTnxList = [];
    $scope.submitted = false;


    $scope.init = function () {
        $scope.GetNotFoundTransaction();
    }

    $scope.GetNotFoundTransaction = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "EmailStatus/GetTransactionsForEmailUpdate",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.NotFoundTnxList = [];
            $scope.NotFoundTnxList = response.data;
            if (response.data.length === 0) {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Retrive Failed !", false, "red", "btn-red");
        });
    }

    $scope.FormValidateApproval = function () {

        if ($filter('filter')($scope.NotFoundTnxList, { IsSelected: true }).length === 0) {
            return 1;
        }
        return 0;
    }

    $scope.UpdateEmailStatusUpdate = function () {

        switch ($scope.FormValidateApproval()) {
            case 0:
                $scope.SaveApproval();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select any Transaction !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.SaveApproval = function () {
        $scope.submitted = true;
        $scope.FilTeredList = $filter('filter')($scope.NotFoundTnxList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "EmailStatus/UpdateEmailStatus",
            dataType: 'json',
            data: { listTnxEmail: $scope.FilTeredList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.GetNotFoundTransaction();
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "EmailStatus/GetTransactionsForEmailUpdate",
                dataType: 'json',
                data: {},
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.submitted = false;
                $scope.NotFoundTnxList = [];
                $scope.NotFoundTnxList = response.data;
            });
            post.error(function (data, status) {
                $scope.submitted = false;
                $scope.MSGAlert("", "Retrive Failed !", false, "red", "btn-red");
            });
            $scope.MSGAlert("", "Email Status Successfully Saved !", false, "green", "btn-green");
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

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