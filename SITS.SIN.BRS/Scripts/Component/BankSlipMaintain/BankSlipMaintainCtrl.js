app.controller('BankSlipMaintainCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.ID = 0;
    $scope.SelectedSite = null;
    $scope.SelectedBank = null;
    $scope.Note = "";
    $scope.StartNo = "";
    $scope.EndNo = "";
    $scope.NoOfSlips = 0;
    $scope.Submitted = false;
    $scope.ActiveSiteList = [];
    $scope.ActiveBankList = [];
    $scope.AllBankSlipList = [];
    $scope.ISACTIVE = true;
    $scope.init = function () {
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
        $scope.ID = 0;
        $scope.GetActiveSites();
        $scope.GetActiveBanks();
        $scope.GetAllBankSlipDetail();


    }

    $scope.GetActiveSites = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankSlipMaintain/GetActiveSites",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ActiveSiteList = [];
            $scope.ActiveSiteList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetActiveBanks = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankSlipMaintain/GetActiveBankMaster",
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
    $scope.GetAllBankSlipDetail = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankSlipMaintain/GetAllBankSlipDetail",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AllBankSlipList = [];
            $scope.AllBankSlipList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    
 

    $scope.GetSlipDetailById = function (x) {
        $scope.DetailId = x;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankSlipMaintain/GetSlipDetailById",
            dataType: 'json',
            data: { SlipMasterId: $scope.DetailId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ID = response.data.ID;
            $scope.SelectedSite = response.data.TBL_SITEMASTER;
            $scope.SelectedBank = response.data.TBL_BANKMASTER;
            $scope.StartNo = response.data.STARTNO;
            $scope.EndNo = response.data.ENDNO;
            $scope.Note = response.data.NOTE;
            if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
            else $scope.ISACTIVE = false;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }


   
    $scope.StartNoChange = function () {
        $scope.NoOfSlips = 0;
        $scope.NoOfSlips = parseInt($scope.EndNo) - parseInt($scope.StartNo) + 1;
    }

    $scope.EndNoChange = function () {
        $scope.NoOfSlips = 0;
        $scope.NoOfSlips = parseInt($scope.EndNo) - parseInt($scope.StartNo) + 1;
    }

    $scope.ClearForm = function () {
        $scope.SelectedSite = null;
        $scope.SelectedBank = null;
        $scope.StartNo = "";
        $scope.EndNo = "";
        $scope.Note = "";
        $scope.ID = 0;
        $scope.ISACTIVE = true;
        $scope.Submitted = false;
    }

    $scope.ValidateAndSaveBankSlipMaster = function () {
        
        switch ($scope.FormValidateBankSlipMaster()) {
            case 0:
                $scope.CheckAndSaveBankSlip();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select Site Code !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Select Bank !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter Start No !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter End No !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Enter Valid Start No !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Enter Valid End No !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Start No should be Less than to End No !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateBankSlipMaster = function () {
        var SlipNoFormatExp = /^[0-9]*$/;
        if ($scope.SelectedSite == null) {
            return 1;

        }
        if ($scope.SelectedBank == null) {
            return 2;
        }
        if ($scope.StartNo == "") {
            return 3;
        }
        if ($scope.EndNo == "") {
            return 4;
        }
        if (!SlipNoFormatExp.test($scope.StartNo)) {
            return 5;
        }
        if (!SlipNoFormatExp.test($scope.EndNo)) {
            return 6;
        }

        var stNo = parseInt($scope.StartNo);
        var endNo = parseInt($scope.EndNo);
        if (stNo >= endNo) {
            return 7; 
        }

        return 0;
    }

    $scope.CheckAndSaveBankSlip = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankSlipMaintain/CheckAndSaveBankSlip",
            dataType: 'json',
            data: {
                ID: $scope.ID,BankId: $scope.SelectedBank.ID, StartNo: $scope.StartNo, EndNo: $scope.EndNo, IsActive: activestatus
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data!=false) {
                $scope.SaveBankSlipMaster();
            }
            else {

                $scope.Submitted = false;
                $scope.MSGAlert("",
                    "Start No and End No Range is Not Valid !",
                    false,
                    "red",
                    "btn-red");
            }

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
    $scope.SaveBankSlipMaster = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "BankSlipMaintain/SaveBankSlipMaster",
            dataType: 'json',
            data: {
                ID: $scope.ID,SiteId:$scope.SelectedSite.ID,BankId:$scope.SelectedBank.ID, StartNo: $scope.StartNo, EndNo: $scope.EndNo,Note:$scope.Note, IsActive: activestatus
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.Submitted = false;
                $scope.GetAllBankSlipDetail();
                $scope.MSGAlert("",
                    "Bank Slip Maintain Detail Saved Successfully !",
                    false,
                    "green",
                    "btn-green");

                $scope.ClearForm();
            }
            else {
                $scope.Submitted = false;
                $scope.MSGAlert("",
                    "Submit Failed !",
                    false,
                    "red",
                    "btn-red");

            }
          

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