app.controller('TestCtrl', function ($scope, $http, $window, $location, $interval, $timeout, $filter) {
    $scope.SaveData = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Test/TestSave",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            
        });
        post.error(function (data, status) {
          

        });

    }
    $scope.init = function () {

        $scope.test1 = 5;
    }

    $scope.init();
});