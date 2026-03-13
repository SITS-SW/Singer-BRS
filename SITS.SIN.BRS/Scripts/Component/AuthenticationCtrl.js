app.controller('AuthenticationCtrl', function ($scope, $http, $window, $location) {
    $scope.username = "";
    $scope.password = "";
    $scope.Msg = "";
    $scope.Submitted = false;

    $scope.LoginClick = function () {

        $scope.Submitted = true;
        $scope.Msg = "";

        // Validate username & password
        $http({
            method: "POST",
            url: WebApiBaseUri + "Authentication/ValidateUser",
            dataType: 'json',
            data: {
                UserName: $scope.username,
                Password: $scope.password
            },
            headers: { "Content-Type": "application/json" }
        })
            .success(function (isValidUser) {

                if (isValidUser !== true) {
                    $scope.Submitted = false;
                    $scope.Msg = "Invalid User Id or User Password!";
                    return;
                }

                //Check password expiration
                $http({
                    method: "POST",
                    url: WebApiBaseUri + "Authentication/CheckPasswordExpiration",
                    dataType: 'json',
                    data: { UserId: $scope.username },
                    headers: { "Content-Type": "application/json" }
                })
                    .success(function (result) {

                        if (!result) {
                            $scope.Submitted = false;
                            $scope.Msg = "Password validation failed!";
                            return;
                        }

                        // Expired
                        if (result.IsExpired === true) {
                            $scope.Submitted = false;
                            $scope.Msg = "Password expired. Please contact admin!";
                            return;
                        }

                        // Show warning if within configured days
                        if (result.WarningDays > 0 &&
                            result.RemainingDays <= result.WarningDays) {

                            alert(
                                "⚠️ Your password will expire in " +
                                result.RemainingDays +
                                " day(s). Please change it soon."
                            );
                            //$scope.MSGAlert(
                            //    "Warning",
                            //    "Your password will expire in " + result.RemainingDays + " day(s). Please change it soon.",
                            //    false,        // if your function uses boolean for something (e.g., auto-close)
                            //    "red",
                            //    "btn-red"
                            //);

                        }

                        // Login success
                        $window.location.pathname = WebApiBaseUri + "Home/Index";
                    })
                    .error(function () {
                        $scope.Submitted = false;
                        $scope.Msg = "Error checking password expiration!";
                    });

            })
            .error(function () {
                $scope.Submitted = false;
                $scope.Msg = "Authentication service error!";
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
app.directive('ngEnter', function () {
    return function (scope, element, attrs) {
        element.bind("keydown keypress", function (event) {
            if (event.which === 13) {
                scope.$apply(function () {
                    scope.$eval(attrs.ngEnter);
                });
                event.preventDefault();
            }
        });
    };
});