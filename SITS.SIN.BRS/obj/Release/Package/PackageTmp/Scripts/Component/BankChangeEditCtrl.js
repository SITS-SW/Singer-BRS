app.controller('BankChangeEditCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.StatusNumber = "";


    $scope.ProcessBankChange = function () {

        if ($scope.StatusNumber != "") {

            $scope.ProcessBankChangeEdit();
        }
        else {

            $scope.MSGAlert("",
                "Status No Invalid !",
                false,
                "red",
                "btn-red");
        }
    }

    $scope.ProcessBankChangeEdit = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankChangeEdit/ProcessBankChangeEdit",
            dataType: 'json',
            data: { SatausNo: $scope.StatusNumber },
            headers: { "Content-Type": "application/json" }
        });

        post.then(function (response) {
            $scope.MSGAlert("",
                "Successfully Processed !",
                false,
                "green",
                "btn-green");
        });
        post.error(function (data, status) {
            $scope.MSGAlert("",
                "Process Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    $scope.init = function () {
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


