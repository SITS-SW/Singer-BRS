app.controller('DataMigrationUploadCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {
    $scope.submitted = false;
    $scope.init = function () {
       
    }
    $scope.UploadFile = function () {
        $scope.submitted = true;
        var y = document.getElementById("dataFile");
        var formdata = new FormData();
        formdata.append("test", y.files[0]);
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DataMigrationUpload/UploadStatement",
            dataType: 'json',
            data: formdata,
            headers: { "Content-Type": undefined }
        });
        post.success(function (data, status) {
            if (data.ErrorStatus === 100) {
                $scope.submitted = false;
                var fileElement = angular.element('#dataFile');
                angular.element(fileElement).val(null);
                $scope.MSGAlert("", "file Successfully Uploaded !", false, "green", "btn-green");

            }
            else {
                $scope.submitted = false;
                $scope.MSGAlert("", data.ErrorDescription, false, "red", "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", data.ErrorDescription, false, "red", "btn-red");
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