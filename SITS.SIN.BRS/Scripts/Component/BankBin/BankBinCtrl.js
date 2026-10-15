app.controller('BankBinCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.BIN = "";
    $scope.ISACTIVE = true;
    $scope.ID = 0;
    $scope.Submitted = false;
    $scope.BankBinList = [];
    $scope.SelectedAccount = null;

    var init = function () {

        var url = window.location.href;
        var type = url.split('/');
        var id = '';
        // alert(type.length);
        if (WebApiBaseUri === "/") {
            if (type.length > 1) {
                id = type[5];
            }
        } else {
            if (type.length > 1) {
                id = type[6];
            }
        }

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "Authentication/GetLayoutControlDetail",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });

        post.then(function (response) {

            $scope.CurrentUserId = response.data.UserId;
            $scope.CurrentUserName = response.data.FirstName;
            $scope.CurrentUserEmployeeType = response.data.EmployeeType;
            $scope.CurrentUserDept = response.data.Department;
            $scope.GetActiveBankMaster();

        });
        post.error(function (data, status) {

        });


    };

    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankBin/GetActiveBankMaster",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ActiveBankList = [];
            $scope.ActiveBankList = response.data;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.AddBankBin = function () {
        if ($filter('filter')($scope.BankBinList, { BIN: $scope.BIN,ISACTIVE:1 }).length != 0) {
          
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "BIN Exist !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.BankBinList.push({ 'ID': $scope.ID, 'done': false, 'BIN': $scope.BIN, 'done': false, 'ISACTIVE': 1, 'done': false });
        }
      

    }

   
    $scope.BankChange = function (bankid) {
        $scope.BIN = "";
    
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankBin/GetBankBinsById",
            dataType: 'json',
            data: { BankId: $scope.SelectedAccount.ID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.BankBinList = [];
            $scope.BankBinList = response.data;
           
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    
  

    $scope.SaveBinMaster = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankBin/SaveBinMaster",
            dataType: 'json',
            data: { BankBinlist: $scope.BankBinList, BankId : $scope.SelectedAccount.ID},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;

            $scope.MSGAlert("",
                "Bank Bins Saved Successfully !",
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
    $scope.RemoveBin = function (index) {

        var BankBin = $scope.BankBinList[index];
        if (BankBin.ID == 0) {
            $scope.BankBinList.splice(index, 1);
        }
        else {
            $scope.RemoveBinById(BankBin.ID);
            $scope.BankBinList.splice(index, 1);
        }


    }

    $scope.SelectBin = function (index) {

        var BankBin = $scope.BankBinList[index];
        $scope.BIN = BankBin.BIN;



    }
    $scope.RemoveBinById = function (hId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankBin/RemoveBinById",
            dataType: 'json',
            data: { HId: hId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
           
        });

    }

    $scope.ClearForm = function () {
        $scope.BIN = "";
        $scope.BankBinList = [];
        $scope.ID = 0;
        $scope.SelectedAccount = null;
    }

    $scope.ValidateSaveBankBinMaster = function () {
        switch ($scope.FormValidateBinMaster()) {
            case 0:
                $scope.SaveBinMaster();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Add Bins !",
                    false,
                    "red",
                    "btn-red");
                break;

        }
    }

    $scope.FormValidateBinMaster = function () {
        if ($scope.BankBinList.length === 0) {
            return 1;

        }
        return 0;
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

    init();
});

