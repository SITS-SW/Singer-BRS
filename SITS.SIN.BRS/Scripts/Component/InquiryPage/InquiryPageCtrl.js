app.controller('InquiryPageCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.recSubmitted = false;
    $scope.stmtSubmitted = false;
    $scope.SourceList = [{ id: "1", type: "Cash Book" }, { id: "2", type: "Bank Statement" }, { id: "3", type: "CC Statement" }];
    $scope.SelectedSource = null;
    $scope.DocumentNo = "";
    $scope.SelectedAccount = null;
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.TransactionInquiryList = [];
    $scope.Amount = 0;
    $scope.efTransSum = 0;
    $scope.efGlSum = 0;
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

        $scope.SelectedSource = null;
        $scope.DocumentNo = "";
        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.TransactionInquiryList = [];
        $scope.Amount = 0;
    }

    $scope.FindClick = function (index) {
        var TransactionEntity = $scope.TransactionInquiryList[index];
        $scope.GetMatchedTransaction(TransactionEntity.ItemId, TransactionEntity.StatusNo);
    }

    $scope.FindClickEF = function (index) {
        var TransactionEntityEF = $scope.TransactionInquiryList[index];
        $scope.GetMatchedTransactionEF(TransactionEntityEF.StatusNo, TransactionEntityEF.Mode, TransactionEntityEF.BatchNo, $scope.SelectedSource.type);
    }

    $scope.GetMatchedTransaction = function (itemId, statusNo) {


        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "InquiryPage/GetMatchedTransaction",
            dataType: 'json',
            data: { ItemId: itemId, StatusNo: statusNo, SelectedType: $scope.SelectedSource.type},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            //change goes here
         
            $scope.MatchedTransactionList = [];
            $scope.MatchedTransactionList = response.data;
           

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.GetMatchedTransactionEF = function (statusNo,mode,batchNo,seletcedtype) {

        $scope.RetrieveStatementTrans(statusNo, mode, batchNo, seletcedtype);
        $scope.RetrieveRecGLTrans(statusNo, mode, batchNo);
    }

    $scope.RetrieveStatementTrans = function (statusNo, mode, batchNo, seletcedtype) {
        
        $scope.stmtSubmitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "InquiryPage/RetrieveStatementTrans",
                dataType: 'json',
                data: { StatusNo: statusNo, Mode: mode, BatchNo: batchNo, SelectedType: seletcedtype},
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.stmtSubmitted = false;
                $scope.Submitted = false;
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

    $scope.RetrieveRecGLTrans = function (statusNo, mode, batchNo) {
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
            url: WebApiBaseUri + "InquiryPage/RetrieveRGLTransActions",
            dataType: 'json',
            data: { StatusNo: statusNo, Mode: mode, BatchNo: batchNo },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.recSubmitted = false;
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

    $scope.SourceChange = function () {
        $scope.DocumentNo = "";
        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.TransactionInquiryList = [];
        $scope.Amount = 0;
    }

    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "InquiryPage/GetActiveBankMaster",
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

        if ($scope.SelectedSource == null) {
            $scope.MSGAlert("",
                "Please Select Source Type !",
                false,
                "red",
                "btn-red");
        }
        else if ($scope.DocumentNo == "" && $scope.StartDate == "" && $scope.EndDate == "" && $scope.SelectedAccount == null && ($scope.Amount == 0 || $scope.Amount == "" || $scope.Amount == null)) {
            $scope.MSGAlert("",
                "Please Enter any Filter Criteria !",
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
        else {
            var bankid;
            if ($scope.SelectedAccount == null) {
                bankid = 0;
            }
            else {
                bankid = $scope.SelectedAccount.ID;
            }
          
            if ($scope.Amount == "" || $scope.Amount == null) {
                $scope.Amount = 0;
            }
            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "InquiryPage/RetrieveTransActions",
                dataType: 'json',
                data: { Source: $scope.SelectedSource.type, DocumentNo: $scope.DocumentNo, StartDate: $scope.StartDate, EndDate: $scope.EndDate, BankId: bankid, Amount: $scope.Amount },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                var tot = 0;
                $scope.TransactionInquiryList = [];
                $scope.TransactionInquiryList = response.data;
               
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