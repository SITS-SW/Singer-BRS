app.controller('SiteMasterCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.ID = 0;
    $scope.SelectedAreaCode = null;
    $scope.SelectedDistrict = null;
    $scope.SiteCode = "";
    $scope.SiteName = "";
    $scope.BranchManagerEmail = "";
    $scope.AreaManagerEmail = "";
    $scope.DistrictManagerEmail = "";
    $scope.Note = "";
   
    $scope.Submitted = false;
    $scope.AreaMasterList = [];
    $scope.DistrictMasterList = [];
    $scope.AllSiteList = [];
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
        $scope.GetActiveAreaMaster();
        $scope.GetActiveDistrictMaster();
        $scope.GetAllSites();


    }

    $scope.GetAllSites = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SiteMaster/GetAllSites",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AllSiteList = [];
            $scope.AllSiteList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetActiveAreaMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SiteMaster/GetActiveAreaMaster",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AreaMasterList = [];
            $scope.AreaMasterList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetActiveDistrictMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SiteMaster/GetActiveDistrictMaster",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.DistrictMasterList = [];
            $scope.DistrictMasterList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetSiteDetailById = function (x) {
        $scope.siteId = x;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SiteMaster/GetSiteDetailById",
            dataType: 'json',
            data: { SiteId: $scope.siteId},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ID = response.data.ID;
            $scope.SelectedAreaCode = response.data.TBL_AREAMASTER;
            $scope.SelectedDistrict = response.data.TBL_DISTRICTMASTER;
            $scope.SiteCode = response.data.SITECODE;
            $scope.SiteName = response.data.NAME;
            $scope.BranchManagerEmail = response.data.BRANCHMEMAIL;
            $scope.AreaManagerEmail = response.data.AREAMEMAIL;
            $scope.DistrictManagerEmail = response.data.DISTRICTMEMAIL;
            $scope.Note = response.data.NOTE;
            if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
            else $scope.ISACTIVE = false;
             
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

 

   

    $scope.ClearForm = function () {
        $scope.SelectedAreaCode = null;
        $scope.SelectedDistrict = null;
        $scope.SiteCode = "";
        $scope.SiteName = "";
        $scope.BranchManagerEmail = "";
        $scope.AreaManagerEmail = "";
        $scope.DistrictManagerEmail = "";
        $scope.Note = "";
        $scope.ID = 0;
        $scope.ISACTIVE = true;
        $scope.Submitted = false;
    }
    $scope.ValidatAndSaveSiteMaster = function () {

        switch ($scope.FormValidateSiteMaster()) {
            case 0:
                $scope.CheckNSaveSiteMaster();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select Area Code !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Select District !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter Site Code !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter Site Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Enter Branch Manager Email !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Enter Area Manager Email !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Please Enter District Manager Email !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 8:
                $scope.MSGAlert("",
                    "Branch Manager Email is Invalid !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 9:
                $scope.MSGAlert("",
                    "Area Manager Email is Invalid !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 10:
                $scope.MSGAlert("",
                    "District Manager Email is Invalid !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateSiteMaster = function () {
        var emailregexp = /^[a-zA-Z0-9.!#$%&’*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/;
        if ($scope.SelectedAreaCode == null) {
            return 1;

        }
        if ($scope.SelectedDistrict == null) {
            return 2;
        }
        if ($scope.SiteCode == "") {
            return 3;
        }
        if ($scope.SiteName == "") {
            return 4;
        }
        if ($scope.BranchManagerEmail == "") {
            return 5;
        }
        if ($scope.AreaManagerEmail == "") {
            return 6;
        }
        if ($scope.DistrictManagerEmail == "") {
            return 7;
        }
        if ($scope.BranchManagerEmail !== "" && !emailregexp.test($scope.BranchManagerEmail)) {
            return 8;
        }
        if ($scope.AreaManagerEmail !== "" && !emailregexp.test($scope.AreaManagerEmail)) {
            return 9;
        }
        if ($scope.DistrictManagerEmail !== "" && !emailregexp.test($scope.DistrictManagerEmail)) {
            return 10;
        }

        return 0;
    }

    $scope.SaveSiteMaster = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SiteMaster/SaveSiteMaster",
            dataType: 'json',
            data: {ID: $scope.ID, SiteCode: $scope.SiteCode, SiteName: $scope.SiteName,AreaId: $scope.SelectedAreaCode.ID, DistrictId: $scope.SelectedDistrict.ID, BMEmail: $scope.BranchManagerEmail,
                AMEmail: $scope.AreaManagerEmail, DMEmail: $scope.DistrictManagerEmail, Note: $scope.Note, IsActive: activestatus
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;

            $scope.MSGAlert("",
                "Site Detail Saved Successfully !",
                false,
                "green",
                "btn-green");

            $scope.ClearForm();
            $scope.GetAllSites();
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

    $scope.CheckNSaveSiteMaster = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SiteMaster/CheckNSaveSiteMaster",
            dataType: 'json',
            data: {
                ID: $scope.ID, SiteCode: $scope.SiteCode,IsActive: activestatus
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            if (response.data == false) {
                $scope.SaveSiteMaster();
            }
            else {
                $scope.MSGAlert("",
                    "Site Code Already Exists !",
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