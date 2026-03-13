app.controller('UserRolesCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.ID = 0;
    $scope.RoleName = "";
    $scope.Note = "";
    $scope.SelectedSystem = null;
    $scope.BrSystemList = [];
    $scope.UserRolesList = [];

    $scope.ISACTIVE = true;
    $scope.Submitted = false;

    $scope.ClearForm = function () {
        $scope.ID = 0;
        $scope.RoleName = "";
        $scope.Note = "";
        $scope.SelectedSystem = null;
        $scope.ISACTIVE = true;
        $scope.Submitted = false;
        
    }

    $scope.SaveRole = function () {
        var activestatus = "";
        if ($scope.ISACTIVE == true)
            activestatus = 1;
        else
            activestatus = 0;

        $scope.Submitted = true;

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoles/SaveUserRoles",
            dataType: 'json',
            data: { ID: $scope.ID, RoleName: $scope.RoleName, Note: $scope.Note, SystemId: $scope.SelectedSystem.ID, IsActive: activestatus },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            //$scope.init();
            if ($scope.ID === 0) {
                $scope.MSGAlert("",
                    "User Role Saved Successfully !",
                    false,
                    "green",
                    "btn-green");
            } else {
                $scope.MSGAlert("",
                    "User Role Updated Successfully !",
                    false,
                    "green",
                    "btn-green");
            }

            $scope.GetActiveUserRolesList();
            $scope.ClearForm();
        });
        post.error(function (data, status) {

            $scope.submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }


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
        $scope.GetActiveBrSystemsList();
        $scope.GetActiveUserRolesList();


    };

    $scope.GetActiveBrSystemsList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoles/GetActiveSystems",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.BrSystemList = [];
            $scope.BrSystemList = response.data;
            //console.log(response.data);
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetActiveUserRolesList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoles/GetActiveUserRoles",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.UserRolesList = [];
            $scope.UserRolesList = response.data;
            //console.log(response.data);
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.getSystemName = function (systemId) {

        //console.log('systemId: '+systemId);
        // Find the system with the given ID in the BrSystemList array
        var system = $scope.BrSystemList.find(function (item) {
            return item.ID === systemId; // Assuming system ID property is 'id'
        });

        // If system is found, return its name, otherwise return an empty string
        return system ? system.NAME : '';
    };

    
    //$scope.GetRolesById = function (Id) {
    //    if (typeof (Id) == "undefined")
    //        Id = 0;
    //    var post = $http({
    //        method: "POST",
    //        url: WebApiBaseUri + "UserRoles/GetSelectedRoleById",
    //        dataType: 'json',
    //        data: { RoleId: Id },
    //        headers: { "Content-Type": "application/json" }
    //    });
    //    post.then(function (response) {
    //        $scope.ID = response.data.ID;
    //        $scope.RoleName = response.data.ROLENAME;
    //        $scope.Note = response.data.NOTE;
    //        $scope.SelectedSystem.ID = response.data.SYSTEMID;
           
    //        if (response.data.ISACTIVE == 1) $scope.ISACTIVE = true;
    //        else $scope.ISACTIVE = false;

    //    });
    //    post.error(function (data, status) {
    //        $scope.Submitted = false;

    //    });
    //};

    $scope.GetRolesById = function (Id) {
        if (typeof (Id) === "undefined") {
            Id = 0;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "UserRoles/GetSelectedRoleById",
            dataType: 'json',
            data: { RoleId: Id },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ID = response.data.ID;
            $scope.RoleName = response.data.ROLENAME;
            $scope.Note = response.data.NOTE;

            // Initialize SelectedSystem if it's null
            if (!$scope.SelectedSystem) {
                $scope.SelectedSystem = {};
            }

            // Assign the whole object to SelectedSystem
            $scope.SelectedSystem.ID = response.data.SYSTEMID;
            $scope.SelectedSystem.NAME = response.data.SYSTEMNAME;

            $scope.ISACTIVE = response.data.ISACTIVE === 1;
        })
            .catch(function (error) {
                console.error('Error fetching role by ID:', error);
            });
    };


    $scope.ValidatAndSaveRole = function () {

        switch ($scope.FormValidateUserRoles()) {
            case 0:
                $scope.SaveRole();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Enter Role Name !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Enter Note !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select A System Name !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.FormValidateUserRoles = function (actionEvent) {

        if ($scope.RoleName == "") {
            return 1;
        }
        if ($scope.Note == "") {
            return 2;
        }
        if ($scope.SelectedSystem == null) {
            return 3;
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

});
