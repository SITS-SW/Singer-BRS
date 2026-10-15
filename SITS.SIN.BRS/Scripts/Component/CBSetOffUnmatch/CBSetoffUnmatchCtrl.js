app.controller('CBSetoffUnmatchCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.DocumentNo = "";
    $scope.SelectedAccount = null;
    $scope.SourceList = [{ id: 1, type: "UR Set-off" }, { id: 2, type: "CB Set-off" },{ id: 4, type: "CB Set-off Manual" }, { id: 5, type: "BS Set-off Upload" }, { id: 6, type: "BS Set-off Manual" }, { id: 7, type: "CC Set-off Upload" }, { id: 8, type: "CC Set-off Manual" }, { id: 9, type: "Merchant Set-off Upload" }, { id: 10, type: "Merchant Set-off Manual" }];
    $scope.SelectedSource = null;
    $scope.Remarks = "";
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.TransactionGLList = [];
    $scope.Amount = 0;
    $scope.CBTotal = 0;
    $scope.STMTTotal = 0;
    $scope.FilterdGLTransList = [];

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


    $scope.ClearButtonClicked = function () {


        $scope.SelectedAccount = null;
        $scope.SelectedSource = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.TransactionInquiryList = [];
        $scope.SelectedMode = null;
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.Amount = 0;
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
    }

  
   
    $scope.ClearAllButtonClicked = function () {
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
        $scope.CBTotal = 0;
        $scope.STMTTotal = 0;
        $scope.FilterdGLTransList = [];
        $scope.FilterdSTMTTransList = [];
        $scope.ClearReservation();
    }
   

    $scope.BankChange = function () {
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.CBTotal = 0;
        $scope.FilterdGLTransList = [];
    }

    $scope.SourceChange = function () {
        $scope.Remarks = "";
        $scope.TransactionGLList = [];
        $scope.CBTotal = 0;
        $scope.FilterdGLTransList = [];
    }

   
    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CBSetOffUnmatch/GetActiveBankMaster",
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

    

    $scope.ValidateAndProcess = function () {


        if ($scope.StartDate == "") {
            $scope.MSGAlert("",
                "Please Enter Start Date !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.EndDate == "") {
            $scope.MSGAlert("",
                "Please Enter End Date !",
                false,
                "red",
                "btn-red");
        }
        else if (new Date($scope.EndDate) < new Date($scope.StartDate)) {
            $scope.MSGAlert("",
                "Invalid Date Range !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedAccount == null) {
            $scope.MSGAlert("",
                "Please Select a Bank !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.SelectedSource == null) {
            $scope.MSGAlert("",
                "Please Select a Type !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.DocumentNo == "") {
            $scope.MSGAlert("",
                "Please Enter Document No !",
                false,
                "red",
                "btn-red");
        }

        else {
            
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "CBSetOffUnmatch/RetrieveRGLTransActions",
                dataType: 'json',
                data: { BankId: $scope.SelectedAccount.ID, TypeId: $scope.SelectedSource.id, DocumentNo: $scope.DocumentNo, StartDate: $scope.StartDate, EndDate: $scope.EndDate },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                var tot = 0;
                $scope.TransactionGLList = [];
                $scope.TransactionGLList = response.data;
                if ($scope.TransactionGLList.length > 0) {

                }
                else {
                    $scope.MSGAlert("",
                        "No Data Found In Cash Book !",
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



  

    //$scope.ChangeGLIsSelected = function (selectGl) {
    //    $scope.CBTotal = 0;
    //    $scope.FilterdGLTransList = $filter('filter')($scope.TransactionGLList, { IsSelected: true });
    //    if ($scope.FilterdGLTransList.length > 0) {

    //        for (var i = 0; i < $scope.FilterdGLTransList.length; i++) {
    //            $scope.CBTotal = $scope.CBTotal + $scope.FilterdGLTransList[i].Amount;
    //        }
    //    }
    //    else {
    //        $scope.CBTotal = 0;
    //    }
    //}

    //$scope.ChangeSTMTIsSelected = function (selectSTMT) {
    //    $scope.STMTTotal = 0;
    //    $scope.FilterdSTMTTransList = $filter('filter')($scope.TransactionStatementList, { IsSelected: true });
    //    if ($scope.FilterdSTMTTransList.length > 0) {

    //        for (var i = 0; i < $scope.FilterdSTMTTransList.length; i++) {
    //            $scope.STMTTotal = $scope.STMTTotal + $scope.FilterdSTMTTransList[i].Amount;
    //        }
    //    }
    //    else {
    //        $scope.STMTTotal = 0;
    //    }
    //}

    $scope.ValidateAndSave = function () {
       

        $scope.FilterdGLTransList = $filter('filter')($scope.TransactionGLList, { IsSelected: true });
        //$scope.CBTot = $filter('number')($scope.CBTotal, 2)
        if ($scope.FilterdGLTransList.length < 1) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }
      
        //else if ($scope.CBTot != 0.00) {
        //    $scope.MSGAlert("",
        //        "Cash Book Amount should be 0.00 !",
        //        false,
        //        "red",
        //        "btn-red");
        //}
        else {
            $scope.ProcessTransActions();
        }

    }

    $scope.ProcessTransActions = function () {
        $scope.Submitted = true;
        var SelectedModeId;
        if ($scope.SelectedMode == null) {
            SelectedModeId = 0;
        }
        else {
            SelectedModeId = $scope.SelectedMode.ID;
        }
        
        //var ChangeAmount = $scope.CBTotal - $scope.STMTTotal;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "CBSetOffUnmatch/ProcessTransActions",
            dataType: 'json',
            data: { TypeId: $scope.SelectedSource.id, GLTransactioList: $scope.FilterdGLTransList},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.Submitted = false;
            $scope.Remarks = "";
            $scope.TransactionGLList = [];
            $scope.CBTotal = 0;
            $scope.FilterdGLTransList = [];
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