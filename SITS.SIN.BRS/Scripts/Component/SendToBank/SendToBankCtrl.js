app.controller('SendToBankCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SelectedMode = null;
    $scope.ModeList = [{ id: 1, type: "Send to Bank" }, { id: 2, type: "HO Deposit Cheque" }, { id: 3, type: "Issue Cheque" }];
    $scope.BatchNo = "";
    $scope.BatchApprovalList = [];
    $scope.Remarks = "";
    $scope.BatchMId = 0;
    $scope.ApprovedList = [];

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

        });
        post.error(function (data, status) {

        });


    };



    $scope.ClearButtonClicked = function () {

        $scope.BatchMId = 0;
        $scope.EndDate = "";
        var fileElement = angular.element('#dataFile');
        angular.element(fileElement).val(null);
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.BatchApprovalList = [];
        $scope.BatchNo = "";
    }




    $scope.SelectedModeChange = function (id) {

        $scope.GetPendingApproval(id);
        $scope.BatchMId = 0;
        $scope.EndDate = "";
        var fileElement = angular.element('#dataFile');
        angular.element(fileElement).val(null);
        $scope.Remarks = "";
        $scope.BatchApprovalList = [];
        $scope.BatchNo = "";
    }



    $scope.SelectBatch = function (index) {

        var SentToBank = $scope.BatchApprovalList[index];
        $scope.BatchNo = SentToBank.BatchNo;
        $scope.BatchMId = SentToBank.ID;


    }


    $scope.SBValidateAndSearch = function () {


        if ($scope.StartDate == "") {
            $scope.MSGAlert("",
                "Please Enter From Date !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SEndDate == "") {
            $scope.MSGAlert("",
                "Please Enter To Date !",
                false,
                "red",
                "btn-red");
        }
        else if (new Date($scope.SEndDate) < new Date($scope.StartDate)) {
            $scope.MSGAlert("",
                "Invalid Date Range !",
                false,
                "red",
                "btn-red");
        }


        else {

            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "SendToBank/RetrieveApprovedTrans",
                dataType: 'json',
                data: { StartDate: $scope.StartDate, EndDate: $scope.SEndDate },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                $scope.ApprovedList = [];
                $scope.ApprovedList = response.data;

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
    }

    $scope.ShowImage = function (image) {

        $scope.showImage = image;
    }

    $scope.SBClearButtonClicked = function () {

        $scope.SEndDate = "";
        $scope.ApprovedList = [];
    }
    

    $scope.GetPendingApproval = function (modeId) {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SendToBank/GetPendingApproval",
            dataType: 'json',
            data: { ModeId: modeId },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.BatchApprovalList = [];
            $scope.BatchApprovalList = response.data;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }







    $scope.ValidateAndProcess = function () {
        var doc = document.getElementById("dataFile");
        var sss = doc.files[0].name;
        var types = sss.substr(sss.lastIndexOf('.') + 1);
        var type = types.toLowerCase();
        if ($scope.BatchMId == 0) {

            $scope.MSGAlert("",
                "Please Select a Batch !",
                false,
                "red",
                "btn-red");
        }
        else if (!doc.files[0]) {
            $scope.MSGAlert("",
                "Please Add a Reference Image !",
                false,
                "red",
                "btn-red");

        }
        else if (type != "jpg" && type != "jpeg" && type != "png" ) {
            $scope.MSGAlert("",
                "Please Add an Image File (jpg,jpeg,png) !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.Remarks == "") {

            $scope.MSGAlert("",
                "Please Enter Remarks !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.EndDate == "") {

            $scope.MSGAlert("",
                "Please Enter Bank Date !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.ProcessTransActions();
        }

    }


    $scope.ValidateAndCancel = function () {


        if ($scope.BatchMId == 0) {

            $scope.MSGAlert("",
                "Please Select a Batch !",
                false,
                "red",
                "btn-red");
        }

        else if ($scope.Remarks == "") {

            $scope.MSGAlert("",
                "Please Enter Remarks !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.CancelBatch();
        }

    }

    $scope.CancelBatch = function () {
        $scope.Submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SendToBank/CancelBatch",
            dataType: 'json',
            data: { BatchId: $scope.BatchMId, Remarks: $scope.Remarks},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.ClearButtonClicked();
            $scope.MSGAlert("",
                "Successfully Processed !",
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

    $scope.ProcessTransActions = function () {
        $scope.submitted = true;
        var y = document.getElementById("dataFile");
        var formdata = new FormData();

        formdata.append("test", y.files[0]);
        formdata.append("BatchId", $scope.BatchMId);
        formdata.append("BatchNo", $scope.BatchNo);
        formdata.append("BankDate", $scope.EndDate);
        formdata.append("Remarks", $scope.Remarks);

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "SendToBank/ProcessTransActions",
            dataType: 'json',
            data: formdata,
            headers: { "Content-Type": undefined }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.submitted = false;
                var fileElement = angular.element('#dataFile');
                angular.element(fileElement).val(null);
                $scope.ClearButtonClicked();
                $scope.MSGAlert("", "Successfully Processed !", false, "green", "btn-green");

            }
            else {
                $scope.submitted = false;
                $scope.MSGAlert("", "Process Unsuccessfull !", false, "red", "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("","Process Unsuccessfull !", false, "red", "btn-red");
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