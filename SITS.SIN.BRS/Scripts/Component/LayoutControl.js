app.controller('LayoutControl', function ($scope, $http, $window, $location) {
    
    $scope.FirstName = "";
    $scope.UserId = "";
    $scope.LastName = "";
    $scope.MobileNo = "";
    $scope.Department = "";
    $scope.Email = "";
    $scope.EmployeeType = "";
    $scope.MasterFiles = false;
    $scope.ReconcileStartUp = false;
    $scope.TransactionMatching = false;
    $scope.FileUpload = false;
    $scope.RecBankMerch = false;
    $scope.RecCreditCardMerch = false;
    $scope.TnxBooking = false;
    $scope.TnxFreezing = false;

    $scope.LayControlDetail = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Authentication/GetLayoutControlDetail",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });

        post.success(function (data, status) {

            $scope.FirstName = data.FirstName;
            $scope.UserId = data.UserId;
            $scope.LastName = data.LastName;
            $scope.MobileNo = data.MobileNo;
            $scope.Department = data.Department;
            $scope.Email = data.Email;
            $scope.EmployeeType = data.EmployeeType;
            $scope.MasterFiles = data.MasterFiles;
            $scope.ReconcileStartUp = data.ReconcileStartUp;
            $scope.TransactionMatching = data.TransactionMatching;
            $scope.FileUpload = data.FileUpload;
            $scope.RecBankMerch = data.RecBankMerch;
            $scope.RecCreditCardMerch = data.RecCreditCardMerch; 
            $scope.TnxBooking = data.TnxBooking;
            $scope.TnxFreezing = data.TnxFreezing;
            
        });
        post.error(function (data, status) {

        });

    }

    $scope.LogOut = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Authentication/LogOut",
            dataType: 'json',
            data: { UserId: $scope.userid },
            headers: { "Content-Type": "application/json" }
        });

        post.success(function (data, status) {

            if (data === true) {
                $window.location.pathname = WebApiBaseUri + 'Authentication/Index';
            }

        });
        post.error(function (data, status) {

        });

    }
    var init = function () {

        $scope.LayControlDetail();

    };
    init();
});