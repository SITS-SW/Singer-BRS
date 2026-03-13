app.controller('UserPasswordCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.CurrentPassword = "";
    $scope.NewPassword = "";
    $scope.ConfirmPassword = "";
    $scope.isDisableUserIdTextBox = true;
    $scope.CurrentStatus = true;
    $scope.Submitted = false;
    $scope.PasswordConfigList = [];

    $scope.init = function (username) {
        $scope.UserIdx = username;
        $scope.GetPasswordConfigDetails();
    };

    $scope.SaveNewPassword = function () {
        $scope.Submitted = true;

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserPassword/ChangeUserPassword",
            dataType: 'json',
            data: { userId: $scope.UserIdx, newPassword: $scope.NewPassword },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            if (response.data.emailFailed) {
                $scope.MSGAlert("Warning", response.data.message, true, "orange", "btn-orange");
            } else if (response.data.success) {
                $scope.MSGAlert("Success", response.data.message, true, "green", "btn-green");
            } else {
                $scope.MSGAlert("Fail", response.data.message, false, "red", "btn-red");
            }
            $scope.ClearForm();
        }, function (error) {
            $scope.submitted = false;
            $scope.MSGAlert("Error", "Submit Failed!", false, "red", "btn-red");
        });
    }


    $scope.ValidatAndSavePassword = function () {
        $scope.FormValidatePasswordDatails().then(function (result) {
            switch (result) {
                case 0:
                    $scope.SaveNewPassword();
                    break;
                case 1:
                    $scope.MSGAlert("",
                        "Please Enter Current Password !",
                        false,
                        "red",
                        "btn-red");
                    break;
                case 2:
                    $scope.MSGAlert("",
                        "Incorrect Current Password !",
                        false,
                        "red",
                        "btn-red");
                    break;
                case 3:
                    $scope.MSGAlert("",
                        "Please Enter Valid New Password !",
                        false,
                        "red",
                        "btn-red");
                    break;
                case 4:
                    $scope.MSGAlert("",
                        "Please Enter Confirm Password Correctly !",
                        false,
                        "red",
                        "btn-red");
                    break;
            }
        }).catch(function (error) {
            console.error("Error occurred during password validation:", error);
            // Handle error if necessary
        });
    };

    //$scope.FormValidatePasswordDatails = function (actionEvent) {
    //    var passwordregexp = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*])[A-Za-z\d!@#$%^&*]{8,}$/;

    //    if ($scope.CurrentPassword == "") {
    //        return Promise.resolve(1);
    //    } else {
    //        return $scope.checkCurrentPassword().then(function (isCorrect) {
    //            if (!isCorrect) {
    //                return 2;
    //            }

    //            if ($scope.NewPassword == "" || !passwordregexp.test($scope.NewPassword)) {
    //                return 3;
    //            }
    //            if ($scope.ConfirmPassword == "" || $scope.ConfirmPassword != $scope.NewPassword) {
    //                return 4;
    //            }

    //            return 0;
    //        });
    //    }
    //};


    $scope.FormValidatePasswordDatails = function (actionEvent) {
        // First, ensure that the PasswordConfigList is available
        if (!$scope.PasswordConfigList || $scope.PasswordConfigList.length === 0) {
            console.error('Password configuration not loaded');
            return Promise.resolve(1);
        }

        // Extract configuration (assuming the first entry is the current one)
        var config = $scope.PasswordConfigList[0];

        // Construct dynamic regex based on the password config
        var regexParts = [];
        if (config.REQUIRELOWERCASE) regexParts.push("(?=.*[a-z])");
        if (config.REQUIREUPPERCASE) regexParts.push("(?=.*[A-Z])");
        if (config.REQUIRENUMBERS) regexParts.push("(?=.*[0-9])");
        if (config.REQUIRESYMBOLS) regexParts.push("(?=.*[!@#$%^&*])");

        // Create regex for length
        var lengthRegex = ".{" + config.MINLENGTH + "," + config.MAXLENGTH + "}";

        // Combine all parts into a single regex
        var passwordregexp = new RegExp("^" + regexParts.join('') + lengthRegex + "$");

        // Begin validation
        if ($scope.CurrentPassword == "") {
            return Promise.resolve(1); // Current password is empty
        } else {
            return $scope.checkCurrentPassword().then(function (isCorrect) {
                if (!isCorrect) {
                    return 2; // Current password is incorrect
                }

                // Check if new password is empty or doesn't meet regex
                if ($scope.NewPassword == "") {
                    return 3;
                } else {
                    // Check for spaces in the new password
                    if (/\s/.test($scope.NewPassword)) {
                        $scope.MSGAlert("",
                            "Password cannot contain spaces!",
                            false,
                            "red",
                            "btn-red");
                        return;
                    }

                    // Check password length
                    if ($scope.NewPassword.length < config.MAXLENGTH) {
                        $scope.MSGAlert("",
                            `Password must be at least ${config.MAXLENGTH} characters long!`,
                            false,
                            "red",
                            "btn-red");
                        return ;
                    }

                    // Check for lowercase requirement
                    if (config.REQUIRELOWERCASE && !/[a-z]/.test($scope.NewPassword)) {
                        $scope.MSGAlert("",
                            "Password must contain at least one lowercase letter!",
                            false,
                            "red",
                            "btn-red");
                        return ;
                    }

                    // Check for uppercase requirement
                    if (config.REQUIREUPPERCASE && !/[A-Z]/.test($scope.NewPassword)) {
                        $scope.MSGAlert("",
                            "Password must contain at least one uppercase letter!",
                            false,
                            "red",
                            "btn-red");
                        return ;
                    }

                    // Check for number requirement
                    if (config.REQUIRENUMBERS && !/[0-9]/.test($scope.NewPassword)) {
                        $scope.MSGAlert("",
                            "Password must contain at least one number!",
                            false,
                            "red",
                            "btn-red");
                        return ;
                    }

                    // Check for symbol requirement
                    if (config.REQUIRESYMBOLS && !/[!@#$%^&*]/.test($scope.NewPassword)) {
                        $scope.MSGAlert("",
                            "Password must contain at least one special character (!@#$%^&*)!",
                            false,
                            "red",
                            "btn-red");
                        return ;
                    }
                }



                // Check if confirm password matches the new password
                if ($scope.ConfirmPassword == "" || $scope.ConfirmPassword != $scope.NewPassword) {
                    return 4; // Confirm password does not match new password
                }

                return 0; // All checks passed
            });
        }
    };



    $scope.checkCurrentPassword = function () {
        return new Promise(function (resolve, reject) {
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "UserPassword/ValidateUser",
                dataType: "json",
                data: { UserName: $scope.UserIdx, Password: $scope.CurrentPassword },
                headers: { "Content-Type": "application/json" }
            });

            post.then(function (response) {
                //console.log("Is Correct Current PW: " + response.data);
                $scope.CurrentStatus = response.data;
                resolve(response.data);
            }).catch(function (error) {
                // Handle error
                console.error("Error occurred:", error);
                reject(error);
            });
        });
    };


    $scope.ClearForm = function () {
        $scope.CurrentPassword = "";
        $scope.NewPassword = "";
        $scope.ConfirmPassword = "";
        $scope.Submitted = false;
        // Reset input types to password and icon classes to default (fa-eye)
        var inputIds = ['CurrentPasswordTextBox', 'NewPasswordTextBox', 'ConfirmPasswordTextBox'];
        var iconIds = ['CurrentPasswordIcon', 'NewPasswordIcon', 'ConfirmPasswordIcon'];

        for (var i = 0; i < inputIds.length; i++) {
            var input = document.getElementById(inputIds[i]);
            var icon = document.getElementById(iconIds[i]);

            input.type = "password";
            icon.classList.remove('fa-eye-slash');
            icon.classList.add('fa-eye');
        }
    };

    $scope.ForgotPassword = function () {
        $scope.MSGAlert("",
            "Please Contact Administrator For Reset Your Password !",
            false,
            "red",
            "btn-red");
    };

    $scope.togglePasswordVisibility = function (inputId, iconId) {
        var input = document.getElementById(inputId);
        var icon = document.getElementById(iconId);
        if (input.type === "password") {
            input.type = "text";
            icon.classList.remove('fa-eye');
            icon.classList.add('fa-eye-slash');
        } else {
            input.type = "password";
            icon.classList.remove('fa-eye-slash');
            icon.classList.add('fa-eye');
        }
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
                            //$scope.RedirectToHome();
                            $window.location.pathname = WebApiBaseUri + 'Authentication/Index';
                        return true;
                    }
                }
            }
        });
    };

    $scope.GetPasswordConfigDetails = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserPassword/GetPasswordConfig",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.PasswordConfigList = [];
            $scope.PasswordConfigList = response.data;
            console.log($scope.PasswordConfigList);
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });
    };

});