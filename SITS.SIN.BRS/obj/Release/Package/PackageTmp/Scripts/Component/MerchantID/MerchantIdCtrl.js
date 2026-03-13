app.controller('MerchantIdCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedSiteCode = null;
    $scope.SelectedMachine = null;
    $scope.SelectedBank = null;
    $scope.MerchantID = "";
    $scope.MercahantName = "";
    $scope.CommisionPercentage = 0;
    $scope.ISACTIVE = true;
    $scope.Note = "";
    $scope.ID = 0;
    $scope.Submitted = false;
    $scope.SiteMasterList = [];
    $scope.BankMasterList = [];
    $scope.MachineTypeList = [];
    $scope.AllMerchantIdList = [];
    $scope.ISINSFREE = false;
    $scope.INFeeMonthList = [];
    $scope.SelectedMonths = null;
    $scope.insMonths = 0;
    
    var init = function () {

        $scope.GetSiteMasterList();
        $scope.GetBankMasterList();
        $scope.GetMachineTypeList();
        $scope.GetAllMerchants();

    };

    $scope.GetSiteMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "MerchantID/GetSiteMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.SiteMasterList = [];
            $scope.SiteMasterList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    

    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "MerchantID/GetBankMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.BankMasterList = [];
            $scope.BankMasterList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    $scope.GetAllMerchants = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "MerchantID/GetAllMerchants",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AllMerchantIdList = [];
            $scope.AllMerchantIdList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }
    

    $scope.InfeeSelectChange = function () {

        if ($scope.ISINSFREE == false) {
            $scope.SelectedMonths = null;
        }
    }
    $scope.GetMachineTypeList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "MerchantID/GetMachineTypeList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.MachineTypeList = [];
            $scope.MachineTypeList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.SelectedBankChange = function (bankId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "MerchantID/GetInfeeMonths",
            dataType: 'json',
            data: { BankId: bankId},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.INFeeMonthList = [];
            $scope.INFeeMonthList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.SelectedBankChangeSel = function (bankId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "MerchantID/GetInfeeMonths",
            dataType: 'json',
            data: { BankId: bankId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.INFeeMonthList = [];
            $scope.INFeeMonthList = response.data;

            var selectMonth = $filter('filter')($scope.INFeeMonthList, { INFREEMONTHS: $scope.insMonths });

            $scope.SelectedMonths = selectMonth[0];
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetMerchantIdDetailById = function (x) {
        $scope.selctedId = x;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "MerchantID/GetMerchantIdDetailById",
            dataType: 'json',
            data: { SelectedId: $scope.selctedId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ID = response.data.ID;
            $scope.SelectedSiteCode = response.data.TBL_SITEMASTER;
            $scope.SelectedMachine = response.data.TBL_MERCHANTMACHINETYPE;
            $scope.SelectedBank = response.data.TBL_BANKMASTER;
            $scope.MerchantID = response.data.MERCHANTID;
            $scope.MercahantName = response.data.NAME;
            $scope.CommisionPercentage = response.data.COMMISSIONRATE;

            $scope.Note = response.data.NOTE;
            if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
            else $scope.ISACTIVE = false;
           
            if (response.data.ISINSFREE == 1) $scope.ISINSFREE = true;
            else $scope.ISINSFREE = false;
            $scope.insMonths = response.data.INSFREEMONTHS;
            $scope.SelectedBankChangeSel($scope.SelectedBank.ID);
           

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.CheckandSaveMerchantID = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;

       
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "MerchantID/CheckMerchantID",
            dataType: 'json',
            data: { ID: $scope.ID, IsActive: activestatus, MerchantID: $scope.MerchantID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            if (response.data == "MerchantIDDuplicate") {
                $scope.MSGAlert("",
                    "Merchant ID can not be Duplicated !",
                    false,
                    "red",
                    "btn-red");
            }
            if (response.data == "") {
                $scope.SaveMerchantId();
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

    $scope.SaveMerchantId = function () {
        $scope.CommisionPercentage = 0;
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;

        var InfeeStatus = "";
        if ($scope.ISINSFREE == true)
            InfeeStatus = 1;
        else
            InfeeStatus = 0;

        var infreeMonths = 0;
        if ($scope.SelectedMonths == null)
            infreeMonths = 0;
        else
            infreeMonths = $scope.SelectedMonths.INFREEMONTHS;
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "MerchantID/SaveMerchantId",
            dataType: 'json',
            data: { ID: $scope.ID, SiteId: $scope.SelectedSiteCode.ID, BankID: $scope.SelectedBank.ID, TypeID: $scope.SelectedMachine.ID, MerchantID: $scope.MerchantID, MercahantName: $scope.MercahantName, CommisionPercentage: $scope.CommisionPercentage, Note: $scope.Note, IsActive: activestatus, InFreeStatus: InfeeStatus, InfreeMonths: infreeMonths },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.GetAllMerchants();
            if (response.data == true) {
                $scope.MSGAlert("",
                    "Merchant Detail Saved Successfully !",
                    false,
                    "green",
                    "btn-green");
                $scope.ClearForm();
            }
            else {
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

    $scope.ClearForm = function () {
        $scope.SelectedSiteCode = null;
        $scope.SelectedMachine = null;
        $scope.SelectedBank = null;
        $scope.MerchantID = "";
        $scope.MercahantName = "";
        $scope.CommisionPercentage = 0;
        $scope.ISACTIVE = true;
        $scope.Note = "";
        $scope.ID = 0;
        $scope.Submitted = false;
    }
    $scope.ValidatAndSaveMerchantId = function () {

        switch ($scope.FormValidateMerchantId()) {
            case 0:
                $scope.CheckandSaveMerchantID();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select a Site !",
                    false,
                    "red",
                    "btn-red");
                break;
          
            case 2:
                $scope.MSGAlert("",
                    "Please Select a Bank !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select a Machine Type !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter Merchant ID !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Enter Merchant Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 8:
                $scope.MSGAlert("",
                    "Please select Interest Free Months !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateMerchantId = function () {
        var Commisionregexp = /^(100|([0-9][0-9]?(\.[0-9]+)?))$/;
        if ($scope.SelectedSiteCode == null) {
            return 1;
        }
        if ($scope.SelectedBank == null) {
            return 2;
        }
        if ($scope.SelectedMachine == null) {
            return 3;
        }
        if ($scope.MerchantID == "") {
            return 4;
        }
        if ($scope.MercahantName == "") {
            return 5;
        }
        if ($scope.ISINSFREE == true) {
            if ($scope.SelectedMonths == null) {
                return 8;
            }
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