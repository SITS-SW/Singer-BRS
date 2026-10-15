app.controller('report', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {
    $scope.names = [];
    $scope.fromDate = "";
    $scope.toDate = "";
    $scope.SelectedBank = null;
    $scope.listbankAccount = [];
    $scope.SelectPaymentMode = null;
    $scope.listPaymentMode = [];
    $scope.timePeriod = [];
    $scope.DetailId = 0;
    $scope.PaymentId = 0;
    $scope.typesDropDown = null;

    $scope.init = function (id) {
        $scope.loadDisableDates();

        $scope.GetBankMasterList();
        $scope.GetPaymentModeList();
        $scope.GetBankById(id);
    }

    $scope.loadDisableDates = function (type) {
        var today = new Date();
        var dd = today.getDate();

        var mm = today.getMonth() + 1;
        var yyyy = today.getFullYear();
        if (dd < 10) {
            dd = '0' + dd;
        }

        if (mm > 6) {
            mm = '0' + mm;
        } else {
            mm = '0' + (12 - mm);
            yyyy = yyyy - 1;
        }

        today = yyyy + '/' + mm + '/' + dd;    

        $scope.maxDate = today;
        $scope.initialDate = today;
    }

    $scope.loadType = function (type) {
        $scope.typesDropDown = $scope.types[type];
    }

    $scope.loadPaymentMode = function (mode) {
        $scope.GetPaymentModeById(mode);
    }

    $scope.PaymentMode = [{ Id: 0, Value: "All" }, { Id: 1, Value: "Credit Card" }, { Id: 2, Value: "Cheque" }, { Id: 3, Value: "Bank Slip" }, { Id: 4, Value: "Western Union" }]

    $scope.names = ["DNR", "UR", "CNP", "UP", "DNR CC", "UR CC"];

    $scope.types = [{ Id: 0, Value: "DNR" }, { Id: 1, Value: "DNR CC" }, { Id: 2, Value: "CNP" }, { Id: 3, Value: "UP" }, { Id: 4, Value: "UR" }, { Id: 5, Value: "UR CC" }];

    $scope.timePeriod = ["ALL", "0-3 month", "3-6 month", "6-12 month", "Over 1 year"];


        $scope.GetBankMasterList = function () {

            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "Report/GetBankMasterList",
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

    $scope.GetBankById = function (id) {
        $scope.DetailId = id;

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/BankById",
            dataType: 'json',
            data: { Id: $scope.DetailId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.SelectedBank = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });
    }

    $scope.GetPaymentModeList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/GetPaymentMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listPaymentMode = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }
    $scope.loadPaymentModeForAdjSum = function (mode) {
        if (mode == 0) {
            $scope.SelectPaymentMode = $scope.PaymentMode[0];
        } else if (mode == 1) {
            $scope.SelectPaymentMode = $scope.PaymentMode[1];

        } else if (mode == 2) {
            $scope.SelectPaymentMode = $scope.PaymentMode[2];

        } else if (mode == 3) {
            $scope.SelectPaymentMode = $scope.PaymentMode[3];

        } else if (mode == 4) {
            $scope.SelectPaymentMode = $scope.PaymentMode[4];

        }
    }

    $scope.GetPaymentModeById = function (id) {
        $scope.PaymentId = id;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Report/PaymentModeById",
            dataType: 'json',
            data: { Pid: $scope.PaymentId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.SelectPaymentMode = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }


});