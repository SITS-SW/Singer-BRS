app.controller('ModeChangeCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.DocumentNo = "";
    $scope.VoucherNo = "";
    $scope.TransactionList = [];
    $scope.CurrentModeList = [];
    $scope.FilterdTransList = [];
    $scope.NewModeList = [];
    $scope.CurrentMode = null;
    $scope.NewMode = null;
    $scope.Amount = 0;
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
            $scope.GetActivePaymentMode();

        });
        post.error(function (data, status) {

        });


    };


    $scope.GetActivePaymentMode = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "ModeChange/GetPaymentModeList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.CurrentModeList = response.data;
            $scope.NewModeList = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }
    $scope.ValidateAndSearch = function () {
      
        if ($scope.CurrentMode == null) {
            $scope.MSGAlert("",
                "Please Select Current Mode !",
                false,
                "red",
                "btn-red");
        }

        else if ($scope.NewMode == null) {
            $scope.MSGAlert("",
                "Please Select New Mode !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.CurrentMode.ID == $scope.NewMode.ID) {
            $scope.MSGAlert("",
                "Current Mode and  New Mode are Same !",
                false,
                "red",
                "btn-red");
        }

        else if ($scope.DocumentNo == "" && $scope.VoucherNo == "") {
            $scope.MSGAlert("",
                "Please Enter Document No or Voucher No !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "ModeChange/RetrieveRecItems",
                dataType: 'json',
                data: {ModeId: $scope.CurrentMode.ID, DocumentNo: $scope.DocumentNo, VoucherNo: $scope.VoucherNo},
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                $scope.TransactionList = [];
                $scope.TransactionList = response.data;
                if ($scope.TransactionList.length > 0) {
                  
                }
                else {
                    $scope.MSGAlert("",
                        "No Data Found !",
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
    }


    $scope.ClearButtonClicked = function () {

        $scope.Submitted = false;
        $scope.DocumentNo = "";
        $scope.VoucherNo = "";
        $scope.TransactionList = [];
        $scope.FilterdTransList = [];
        $scope.CurrentMode = null;
        $scope.NewMode = null;
    }
    $scope.ModeChange = function () {

        $scope.Submitted = false;
        $scope.DocumentNo = "";
        $scope.VoucherNo = "";
        $scope.TransactionList = [];
        $scope.FilterdTransList = [];
    }
    

    $scope.SourceChange = function () {
        $scope.DocumentNo = "";
        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.TransactionInquiryList = [];
        $scope.Amount = 0;
    }

    

    $scope.ValidateAndSave = function () {
        $scope.FilterdTransList = $filter('filter')($scope.TransactionList, { IsSelected: true });

        if ($scope.FilterdTransList.length > 0) {
           
             
                $scope.Submitted = true;
                var post = $http({
                    method: "POST",
                    url: WebApiBaseUri + "ModeChange/SaveModeChange",
                    dataType: 'json',
                    data: { ModeChangeList: $scope.FilterdTransList, CurrentModeId: $scope.CurrentMode.ID, NewModeId: $scope.NewMode.ID },
                    headers: { "Content-Type": "application/json" }
                });
                post.then(function (response) {
                    $scope.Submitted = false;
                    if (response.data == true) {

                        $scope.MSGAlert("",
                            "Successfully Processed !",
                            false,
                            "green",
                            "btn-green");
                        $scope.ClearButtonClicked();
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
        else {
            $scope.MSGAlert("",
                "Please Select Transaction(s) !",
                false,
                "red",
                "btn-red");
        }
       
       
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