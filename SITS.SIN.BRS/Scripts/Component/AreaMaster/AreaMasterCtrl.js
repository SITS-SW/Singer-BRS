app.controller('AreaMasterCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter)
{

    $scope.SelectedAreaCode = "";
    $scope.AreaCode = "";
    $scope.AreaName = "";
    $scope.mangerName = "";
    $scope.mEmail = "";
    $scope.ContactNo1 = "";
    $scope.ContactNo2 = "";
    $scope.ISACTIVE = true;
    $scope.Note = "";
    $scope.ID = 0;
    $scope.Submitted = false;
    $scope.IsDuplicate = false;
    $scope.AllAreaMasterList = [];
    $scope.AllItemList = [];

    $scope.CurrentUserId = "";
    $scope.CurrentUserName = "";
    $scope.CurrentUserEmployeeType = "";
    $scope.CurrentUserDept = "";
    $scope.MasterFiles = "";

    $scope.SourceList = [{ id: 1, type: "Channel" }, { id: 2, type: "Area" }, { id: 3, type: "District" }];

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
            $scope.MasterFiles = response.data.MasterFiles;
        });
        post.error(function (data, status) {

        });
      

    };


    $scope.SourceChange = function (id) {
        $scope.SelectedCode = null;
        $scope.AreaCode = "";
        $scope.AreaName = "";
        $scope.Note = "";
        $scope.ID = 0;
        $scope.mangerName = "";
        $scope.mEmail = "";
        $scope.ContactNo1 = "";
        $scope.ContactNo2 = "";
        $scope.AllItemList = [];
        $scope.GetItemList(id);
      
    }

    $scope.GetItemList = function (id) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "AreaMaster/GetItemList",
            dataType: 'json',
            data: {Id:id},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.AllItemList = [];
            $scope.AllItemList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }


    
    
    $scope.AreaChange = function (id) {

        $scope.AreaCode = "";
        $scope.AreaName = "";
        $scope.Note = "";
        $scope.ID = 0;
        $scope.mangerName = "";
        $scope.mEmail = "";
        $scope.ContactNo1 = "";
        $scope.ContactNo2 = "";
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "AreaMaster/GetAreaMasterByID",
            dataType: 'json',
            data: { HId: $scope.SelectedSource.id, ItemId: id },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data !="") {
                $scope.AreaCode = response.data.Code;
                $scope.AreaName = response.data.Name;
                $scope.mangerName = response.data.MangerName;
                $scope.mEmail = response.data.MangerEmail;
                $scope.ContactNo1 = response.data.ContactNo1;
                $scope.ContactNo2 = response.data.ContactNo2;
                if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
                else $scope.ISACTIVE = false;
                $scope.Note = response.data.NOTE;
                $scope.ID = response.data.ID;
            }
            else {
                $scope.AreaCode = "";
                $scope.AreaName = "";
                $scope.Note = "";
                $scope.ID = 0;
                $scope.mangerName = "";
                $scope.mEmail = "";
                $scope.ContactNo1 = "";
                $scope.ContactNo2 = "";
            }
           
        });
        post.error(function (data, status) {

        });
    }

    $scope.SaveAreaMaster = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "AreaMaster/SaveAreaMaster",
            dataType: 'json',
            data: { Hid: $scope.SelectedSource.id, ID: $scope.SelectedCode.ID, AreaCode: $scope.AreaCode, AreaName: $scope.AreaName, MangerName: $scope.mangerName, MangerEmail: $scope.mEmail, contactNo1: $scope.ContactNo1, contactNo2: $scope.ContactNo2, Note: $scope.Note},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Hierachy Detail Saved Successfully !",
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

    $scope.CheckAreaCodeDuplicate = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "AreaMaster/CheckAreaCodeDuplicate",
            dataType: 'json',
            data: { ID: $scope.ID, AreaCode: $scope.AreaCode},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == false) {
                $scope.SaveAreaMaster();
            }
            else {
                $scope.MSGAlert("",
                    "Area Code Already Exists !",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {

            $scope.IsDuplicate = false;
        });

    }

    $scope.ClearForm = function () {

        $scope.AreaCode = "";
        $scope.AreaName = "";
        $scope.mangerName = "";
        $scope.mEmail = "";
        $scope.ContactNo1 = "";
        $scope.ContactNo2 = "";
        $scope.Note = "";
        $scope.ID = 0;
        $scope.SelectedSource = null;
        $scope.SelectedCode = null;
    }
    $scope.ValidatAndSaveAreaMaster = function () {

        switch ($scope.FormValidateAreaMaster()) {
            case 0:
               $scope.SaveAreaMaster();
               break;
            case 9:
                $scope.MSGAlert("",
                    "Please Select a Hierachy !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 10:
                $scope.MSGAlert("",
                    "Please Select a Code !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Enter Manger Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Enter Manger Email !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter Contact No1 !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Enter Contact No2 !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Contact No1 Inavlid Format !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Contact No2 Inavlid Format !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Email Inavlid Format !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 8:
                $scope.MSGAlert("",
                    "Please Enter Note !",
                    false,
                    "red",
                    "btn-red");
                break;
           
        }
    }

    $scope.FormValidateAreaMaster = function () {
        var mobileregexp = /^[\s()+-]*([0-9][\s()+-]*){6,20}$/;
        var emailregexp = /^[a-zA-Z0-9.!#$%&’*+/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$/;

        if ($scope.SelectedSource == null) {
            return 9;

        }
        if ($scope.SelectedCode == null) {
            return 10;

        }
        if ($scope.mangerName == "") {
            return 1;

        }
        if ($scope.mEmail == "") {
            return 2;

        }
        if ($scope.ContactNo1 == "") {
            return 3;
        }
        
        if ($scope.ContactNo2 == "") {
            return 4;
        }
     
        if (!mobileregexp.test($scope.ContactNo1)) {
            return 5;
        }
        if (!mobileregexp.test($scope.ContactNo2)) {
            return 6;
        }
        if ($scope.cpEmail !== "" && !emailregexp.test($scope.mEmail)) {
            return 7;
        }
        if ($scope.Note == "") {
            return 8;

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