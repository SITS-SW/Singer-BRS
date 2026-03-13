app.controller('TransRemAppCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.Remarks = "";
    $scope.ApprovalList = [];
    $scope.ItemDetailList = [];
    $scope.IsAuthorized = false;
    $scope.FilterdApprovalList = [];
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
            $scope.CheckAuthorized();
            $scope.GetPendingApproval();

        });
        post.error(function (data, status) {

        });


    };

    $scope.ViewClick = function (index) {
        var ApproveEntity = $scope.ApprovalList[index];
        $scope.GetDetailList(ApproveEntity.ID, ApproveEntity.Source);

    }


    $scope.GetDetailList = function (ID, Source) {


        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransRemApp/GetDetailList",
            dataType: 'json',
            data: { ItemId: ID, Source: Source },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ItemDetailList = [];
            $scope.ItemDetailList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.ClearButtonClicked = function () {


        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.FilterdApprovalList = [];
    }

    $scope.CheckAuthorized = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransRemApp/CheckAuthorized",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.IsAuthorized = true;

            }
            else {
                $scope.IsAuthorized = false;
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

    $scope.GetPendingApproval = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransRemApp/GetPendingApproval",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.ApprovalList = [];
            $scope.ApprovalList = response.data;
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

    $scope.ValidateAndApprove = function (approval) {


        $scope.FilterdApprovalList = $filter('filter')($scope.ApprovalList, { IsSelected: true });
        if ($scope.FilterdApprovalList.length < 1) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }
        else if ($scope.Remarks == "") {

            $scope.MSGAlert("",
                "Please Enter Note !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.ProcessApproval(approval);
        }

    }


  

    

    $scope.ProcessApproval = function (approval) {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransRemApp/ApproveTransRemove",
            dataType: 'json',
            data: { Approval: approval, FilterdApprovalList: $scope.FilterdApprovalList, Remarks: $scope.Remarks },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.Remarks = "";
            $scope.FilterdApprovalList = [];
            $scope.ApprovalList = [];
            $scope.GetPendingApproval();
            $scope.MSGAlert("",
                "Successfully Approved !",
                false,
                "green",
                "btn-green");

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Process Unsuccessfull !",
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





    init();



    /**
     * Redirect the browser to the URL given.
     * Used to download the image by passing a dataURL string
     */

});