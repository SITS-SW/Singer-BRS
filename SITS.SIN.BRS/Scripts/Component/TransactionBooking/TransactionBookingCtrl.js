app.controller('TransactionBookingCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedBank = null;
    $scope.listbankAccount = [];
    $scope.UnmatchTnxList = [];
    $scope.POINumber = "";
    $scope.Comment = "";
    $scope.Count = [];
    $scope.submitted = false;
    $scope.DocumentNo = "";
    $scope.fromDate = "";
    $scope.toDate = "";
    $scope.fromAmount = 0;
    $scope.toAmount = 0;
    $scope.AuthCode = "";
    $scope.LastPOI = "";
    $scope.ExistDocumentNo = "";
    $scope.ExistingBookingList = [];
    $scope.FilTereRemoveList = [];
    $scope.IsUnbookable = true;

    $scope.init = function () {
      $scope.CheckIsUnbookable();
        $scope.GetBankMasterList();
        //$scope.GetUnMatchTransaction();
    }

    $scope.GetBankMasterList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionBooking/GetBankMasterList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.listbankAccount = response.data;
        });
        post.error(function (data, status) {
            $scope.submitted = false;

        });

    }
    $scope.GetUnMatchTransaction = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionBooking/GetUnmatchTransactionDetails",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            //$scope.UnmatchTnxList = [];
            $scope.UnmatchTnxList = response.data;
            if (response.data.length === 0) {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Retrive Failed !", false, "red", "btn-red");
        });
    }

    $scope.SaveApproval = function () {
        $scope.submitted = true;
        $scope.FilTeredTnxBookinglList = $filter('filter')($scope.UnmatchTnxList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionBooking/UpdateTnxBookingDetails",
            dataType: 'json',
            data: { listTnxUnmatch: $scope.FilTeredTnxBookinglList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data != "Error") {
                $scope.submitted = false;
                var post = $http({
                    method: "POST",
                    url: WebApiBaseUri + "TransactionBooking/GetUnmatchTnxDetailsByBankID",
                    dataType: 'json',
                    data: {
                        bankID: $scope.SelectedBank.ID, DocumentNo: $scope.DocumentNo, fromDate: $scope.fromDate, toDate: $scope.toDate,
                        fromAmount: $scope.fromAmount, toAmount: $scope.toAmount, AuthCode: $scope.AuthCode
                    },
                    headers: { "Content-Type": "application/json" }
                });
                post.then(function (response) {
                    $scope.submitted = false;
                    $scope.UnmatchTnxList = [];
                    $scope.UnmatchTnxList = response.data;
                   
                });
                $scope.LastPOI = response.data;
                $scope.MSGAlert("", "Transaction Booking Successfully Saved ! " + response.data , false, "green", "btn-green");
            }
            else {
                $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");
            }
           
        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

        });

    }

$scope.CheckIsUnbookable = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionBooking/CheckIsUnbookable",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.IsUnbookable = true;
            }
            else {

               $scope.IsUnbookable = false;
            }
           
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    };


    $scope.SearchUnMatchedListByBank = function () {
        $scope.submitted = true;
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionBooking/GetUnmatchTnxDetailsByBankID",
            dataType: 'json',
            data: {
                bankID: $scope.SelectedBank.ID, DocumentNo: $scope.DocumentNo, fromDate: $scope.fromDate, toDate: $scope.toDate,
                fromAmount: $scope.fromAmount, toAmount: $scope.toAmount, AuthCode: $scope.AuthCode
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.UnmatchTnxList = [];
            $scope.UnmatchTnxList = response.data;
            if (response.data.length === 0) {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Retrive Failed !", false, "red", "btn-red");
        });
    }

    $scope.ReserveTransActionsCheck = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/ReserveTransActionsCheck",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.SearchUnMatchedListByBank();
            }
            else {

                $scope.MSGAlert("",
                    "Please Try Again Later, Outo Process is Ongoing!",
                    false,
                    "red",
                    "btn-red");
            }
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.SerachExistingBooking = function () {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionBooking/SerachExistingBooking",
            dataType: 'json',
            data: {
                 DocumentNo: $scope.ExistDocumentNo
            },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.submitted = false;
            $scope.ExistingBookingList = [];
            $scope.ExistingBookingList = response.data;
            if (response.data.length === 0) {
                $scope.MSGAlert("",
                    "No Data Found!",
                    false,
                    "red",
                    "btn-red");
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Retrive Failed !", false, "red", "btn-red");
        });
    }

    

    $scope.UpdateTransactionBooking = function () {

        switch ($scope.FormValidateApproval()) {
            case 0:
                $scope.FilTeredTnxBookinglList = $filter('filter')($scope.UnmatchTnxList, { IsSelected: true });
                $scope.CheckSaveApproval();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select any Transaction Booking !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 2:
                $scope.MSGAlert("",
                    "POI Number Required !",
                    false,
                    "red",
                    "btn-red");
                break;

            //case 3:
            //    $scope.MSGAlert("",
            //        "Comment Required !",
            //        false,
            //        "red",
            //        "btn-red");
            //    break;
        }
    }

    $scope.RemoveTransactionBooking = function () {

        $scope.FilTereRemoveList = $filter('filter')($scope.ExistingBookingList, { IsSelected: true });
        if ($filter('filter')($scope.ExistingBookingList, { IsSelected: true }).length === 0) {
            $scope.MSGAlert("",
                "Please Select any Transaction to Remove !",
                false,
                "red",
                "btn-red");

        }
        else {
            $scope.RemoveSelectedTrans();
        }
    }
    $scope.RemoveSelectedTrans = function () {
        $scope.submitted = true;
        $scope.FilTereRemoveList = $filter('filter')($scope.ExistingBookingList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionBooking/RemoveSelectedTrans",
            dataType: 'json',
            data: { listTnxRemove: $scope.FilTereRemoveList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.submitted = false;
                $scope.ClearRemove();
                $scope.MSGAlert("", "Transaction Booking Successfully Removed !", false, "green", "btn-green");

            }
            else {
                $scope.submitted = false;
                $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

        });

    }


   

    $scope.CheckSaveApproval = function () {
        $scope.submitted = true;
        $scope.FilTeredTnxBookinglList = $filter('filter')($scope.UnmatchTnxList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionBooking/CheckSaveApproval",
            dataType: 'json',
            data: { listTnxUnmatch: $scope.FilTeredTnxBookinglList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.submitted = false;
                $scope.SaveApproval();
            }
            else {
                $scope.MSGAlert("", "Matched POI No Exist in the List !", false, "red", "btn-red");
                $scope.submitted = false;
            }

        });
        post.error(function (data, status) {
            $scope.submitted = false;
            $scope.MSGAlert("", "Submit Failed !", false, "red", "btn-red");

        });

    }
    
    $scope.FormValidateApproval = function () {

        $scope.FilTeredTnxBookinglList = $filter('filter')($scope.UnmatchTnxList, { IsSelected: true });
        if ($filter('filter')($scope.UnmatchTnxList, { IsSelected: true }).length === 0) {
            return 1;

        }
        //if ($filter('filter')($scope.UnmatchTnxList, { IsSelected: true }).length > 0) {

        //    for (var i = 0; i < $scope.FilTeredTnxBookinglList.length; i++) {

        //        var poi_Number = $scope.FilTeredTnxBookinglList[i].POINumber;
        //        //var Remarks = $scope.FilTeredTnxBookinglList[i].Comment;

        //        if (poi_Number === "") {

        //            return 2;
        //        }
        //        //if (Remarks === "") {

        //        //    return 3;
        //        //}
        //    }
       // }
        return 0;
    }

    $scope.SearchValidate = function () {
        var AmountRegex = /-?[0-9]+/;
        if ($scope.SelectedBank === null) {
            return 1;
        }
        if ($scope.fromAmount == null) {
            return 2;
        }
        if ($scope.toAmount == null) {
            return 3;
        }
        if (!AmountRegex.test($scope.fromAmount)) {
            return 4;
        }
        if (!AmountRegex.test($scope.toAmount)) {
            return 5;
        }
        if ($scope.toAmount == 0) {
            return 6;
        }
        if ($scope.fromDate != "" && $scope.toDate != "") {
            if (new Date($scope.fromDate) > new Date($scope.toDate)) {
                return 7;
            }
        }

        return 0;
    }

    $scope.ValidatAndSearch = function () {
        $scope.LastPOI = "";
        switch ($scope.SearchValidate()) {
            case 0:
                $scope.ReserveTransActionsCheck();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select Bank !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 2:
                $scope.MSGAlert("",
                    "Please Enter From Amount !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Enter To Amount !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 4:
                $scope.MSGAlert("",
                    "Please Enter Valid From Amount !",
                    false,
                    "red",
                    "btn-red");
                break;

            case 5:
                $scope.MSGAlert("",
                    "Please Enter Valid To Amount !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "To amount should be greater than Zero !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "To Date should be greater than From Date !",
                    false,
                    "red",
                    "btn-red");
                break;
        }
    }

    $scope.ClearForm = function () {
        $scope.GetBankMasterList();
        //$scope.GetUnMatchTransaction();
        $scope.SelectedBank = null;
        $scope.DocumentNo = "";
        $scope.fromDate = "";
        $scope.toDate = "";
        $scope.fromAmount = 0;
        $scope.toAmount = 0;
        $scope.AuthCode = "";
        $scope.UnmatchTnxList = [];
        $scope.LastPOI = "";
    }
    $scope.ClearRemove = function () {
        $scope.ExistDocumentNo = "";
        $scope.ExistingBookingList = [];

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