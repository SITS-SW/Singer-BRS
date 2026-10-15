app.controller('EFUnmatchCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.disableEfId = false;

    $scope.SelectedMode = null;
    $scope.DocumentNo = "";
  
    $scope.TransactionGLList = [];
    $scope.TransactionStatementList = [];
    $scope.CBTotal = 0;
    $scope.STMTTotal = 0;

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
        $scope.Submitted = false;
        $scope.disableEfId = false;

        $scope.DocumentNo = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];
       
    }

    $scope.ClearAllButtonClicked = function () {
        $scope.Submitted = false;
        $scope.disableEfId = false;
        $scope.DocumentNo = "";
        $scope.TransactionGLList = [];
        $scope.TransactionStatementList = [];

    }

   

    $scope.SearchDataByEFId = function (statusNo, mode, batchNo, seletcedtype) {

        $scope.RetrieveStatementTrans(statusNo, mode, batchNo, seletcedtype);
        $scope.RetrieveRecGLTrans(statusNo, mode, batchNo);
    }
  

    $scope.SearchDataByEFId = function () {
        var EFIdReg = /^\d*$/;
        if ($scope.DocumentNo == "") {
            $scope.MSGAlert("",
                "Please Enter Matched ID !",
                false,
                "red",
                "btn-red");
        }
        else if (!EFIdReg.test($scope.DocumentNo)) {
            $scope.MSGAlert("",
                "Invalid Matched Id !",
                false,
                "red",
                "btn-red");
        }
        else {
            $scope.Submitted = true;
            $scope.RetrieveStatementTrans($scope.DocumentNo);
            $scope.RetrieveRecGLTrans($scope.DocumentNo);
        }
    }




    $scope.RetrieveStatementTrans = function (docno) {

    
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "EFUnmatch/RetrieveStatementTrans",
            dataType: 'json',
            data: { EFMatchId: docno },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
           
            $scope.Submitted = false;
            $scope.disableEfId = true;
            var tot = 0;
            $scope.TransactionStatementList = [];
            $scope.TransactionStatementList = response.data;
            $scope.efTransSum = $scope.TransactionStatementList.reduce(function (accumulator, transcation) {
                return accumulator + transcation.Amount;
            }, 0);

        });
        post.error(function (data, status) {
            $scope.stmtSubmitted = false;
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }

    $scope.RetrieveRecGLTrans = function (docno) {
        $scope.recSubmitted = true;
        var SelectedModeId;
        if ($scope.SelectedMode == null) {
            SelectedModeId = 0;
        }
        else {
            SelectedModeId = $scope.SelectedMode.ID;
        }
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "EFUnmatch/RetrieveRGLTransActions",
            dataType: 'json',
            data: { EFMatchId: docno },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.disableEfId = true;

            $scope.Submitted = false;
            var tot = 0;
            $scope.TransactionGLList = [];
            $scope.TransactionGLList = response.data;
            $scope.efGlSum = $scope.TransactionGLList.reduce(function (accumulator, transcation) {
                return accumulator + transcation.Amount;
            }, 0);

        });
        post.error(function (data, status) {
            $scope.recSubmitted = false;
            $scope.Submitted = false;
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }
    $scope.ProcessTransActions = function () {
        $scope.Submitted = true;
        if ($scope.TransactionStatementList.count < 0 || $scope.TransactionGLList < 0) {
            $scope.MSGAlert("",
                "Incorrect Data !",
                false,
                "green",
                "btn-green");
        }
        else if ($scope.DocumentNo == "") {
            $scope.MSGAlert("",
                "Document No is Empty",
                false,
                "green",
                "btn-green");
        }
        else {

           
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "EFUnmatch/ProcessUnmatch",
                dataType: 'json',
                data: { efMatchId: $scope.DocumentNo},
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {

                if (response.data == true) {
                    $scope.Submitted = false;
                    $scope.disableEfId = false;
                    $scope.DocumentNo = "";
                    $scope.TransactionGLList = [];
                    $scope.TransactionStatementList = [];
                 
                    $scope.MSGAlert("",
                        "Successfully Processed !",
                        false,
                        "green",
                        "btn-green");
                }
                else {
                    $scope.Submitted = false;
                    $scope.disableEfId = false;
                    $scope.DocumentNo = "";
                    $scope.TransactionGLList = [];
                    $scope.TransactionStatementList = [];
                  
                    $scope.MSGAlert("",
                        "Process Unsuccessfull !",
                        false,
                        "red",
                        "btn-red");
                }


            });
            post.error(function (data, status) {
                $scope.Submitted = false;
                $scope.disableEfId = false;
                $scope.DocumentNo = "";
                $scope.TransactionGLList = [];
                $scope.TransactionStatementList = [];
                $scope.MSGAlert("",
                    "Process Unsuccessfull !",
                    false,
                    "red",
                    "btn-red");
            });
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