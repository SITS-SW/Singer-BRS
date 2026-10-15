app.controller('TransactionMatchingCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {

    $scope.SelectedAccount = null;
    $scope.SelectedMode = null;
    $scope.selectedRslPeriod = null;
    $scope.SelectedSite = null;
    $scope.Submitted = false;
    $scope.TransactionTypeList = [{ id: "1", type: "All" }, { id: "2", type: "Matched" }, { id: "3", type: "Not Matched" }];
    $scope.ActiveBankList = [];
    $scope.PaymentTypeList = [];
    $scope.RSLPeriodList = [];
    $scope.ActiveSiteList = [];
    $scope.MatchingTransactionList = [];
    $scope.TransactionMatchingEntityList = [];
    $scope.ToAmount = 0;
    $scope.FromAmount = 0;
    $scope.DisableProcess = true;
    $scope.disableParam = false;
    $scope.ReconDate = "";
    $scope.BankBalance = "";
    $scope.Note = "";
    $scope.TransactionMatching = false;
    $scope.ValidView = false;
    $scope.ReserveEnable = false;
    $scope.DocImages = [];
    $scope.ItemImages = [];
    $scope.TotalAmount = 0.0;
    $scope.ReconDetailId = 0;
    $scope.selectedRow = null;
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.DocUrl = "";
 $scope.IsUnmatchable = false;
$scope.zoomLevel = 1;
$scope.rotation = 0;
    var init = function () {




        runJs();
        var url = window.location.href;
        var type = url.split('/');
        $scope.DocUrl = WebApiBaseUri + "DocInquiry/DocInquiry";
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
            $scope.TransactionMatching = response.data.TransactionMatching;
            if ($scope.TransactionMatching === true) {
                $scope.ValidView = true;
                $scope.CheckIsUnmatchable();
                $scope.GetActiveBankMaster();
            }
            else {
                $scope.ValidView = false;
                $scope.MSGAlert("", "Access Denied !", false, "red", "btn-red");
            }

        });
        post.error(function (data, status) {

        });


    };


    window.onbeforeunload = function (event) {
        var confirmationMessage = 'if you leave this page you are going to lose all unsaved changes, are you sure you want to leave?';
        $scope.ClearReservation();
        (event || window.event).returnValue = confirmationMessage;
        return confirmationMessage;
    }

$scope.zoomLevel = 1;
$scope.rotation = 0;

$scope.posX = 0;
$scope.posY = 0;

$scope.dragging = false;
$scope.startX = 0;
$scope.startY = 0;

$scope.zoomIn = function () {
    $scope.zoomLevel += 0.2;
};

$scope.zoomOut = function () {
    if ($scope.zoomLevel > 0.4)
        $scope.zoomLevel -= 0.2;
};

$scope.rotateLeft = function () {
    $scope.rotation -= 90;
};

$scope.rotateRight = function () {
    $scope.rotation += 90;
};

$scope.resetImage = function () {
    $scope.zoomLevel = 1;
    $scope.rotation = 0;
    $scope.posX = 0;
    $scope.posY = 0;
};

$scope.startDrag = function (event) {
    $scope.dragging = true;
    $scope.startX = event.clientX - $scope.posX;
    $scope.startY = event.clientY - $scope.posY;
};

$scope.dragImage = function (event) {
    if ($scope.dragging) {
        $scope.posX = event.clientX - $scope.startX;
        $scope.posY = event.clientY - $scope.startY;
    }
};

$scope.stopDrag = function () {
    $scope.dragging = false;
};

    //window.onbeforeunload = function (event) {
    //    if ($scope.ClearReservation()) {
    //        if (typeof event == 'undefined') {
    //            event = window.event;
    //        }
    //        if (event) {
    //            if ($scope.ClearReservation()) {
    //                // window.onbeforeunload = null;
    //                alert('yesss')
    //            }

    //        }
    //    }

    //}


    $scope.ClearReservation = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/ClearReservation",
            dataType: 'json',
            data: {},
            async: true,
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data) {
                $scope.TransactionMatchingEntityList = [];
            }
        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }


    $scope.GetActiveBankMaster = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/GetActiveBankMaster",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ActiveBankList = [];
            $scope.ActiveBankList = response.data;
            $scope.GetActivePaymentTypeList();

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetActivePaymentTypeList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/GetActivePaymentTypeList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.PaymentTypeList = [];
            $scope.PaymentTypeList = response.data;
            $scope.GetActiveRslPeriodList();

        });
        post.error(function (data, status) {
            $scope.Submitted = false;

        });

    }

    $scope.GetActiveRslPeriodList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/GetActiveRslPeriodList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.RSLPeriodList = [];
            $scope.RSLPeriodList = response.data;
            $scope.GetActiveSiteList();

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.GetActiveSiteList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/GetActiveSiteList",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.ActiveSiteList = [];
            $scope.ActiveSiteList = response.data;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.ClearButtonClicked = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/ClearButtonClicked",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.SelectedAccount = null;
            $scope.SelectedMode = null;
            $scope.selectedRslPeriod = null;
            $scope.SelectedSite = null;
            $scope.SelectedTransType = null;
            $scope.Submitted = false;
            $scope.TransactionMatchingEntityList = [];
            $scope.disableParam = false;
            $scope.DisableProcess = true;
            $scope.TotalAmount = 0.0;
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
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
                $scope.ReserveTransActions();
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

$scope.CheckIsUnmatchable = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/CheckIsUnmatchable",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {

            if (response.data == true) {
                $scope.IsUnmatchable = true;
            }
            else {

               $scope.IsUnmatchable = false;
            }
            $scope.setTransactionTypeList();
        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    };


$scope.setTransactionTypeList = function () {

        $scope.TransactionTypeList = $scope.IsUnmatchable
        ? [
            { id: "1", type: "All" },
            { id: "2", type: "Matched" },
            { id: "3", type: "Not Matched" }
          ]
        : [
            { id: "3", type: "Not Matched" }
          ];

    };


    $scope.ClearForm = function () {
        if ($scope.TransactionMatchingEntityList.length > 0) {
            $scope.ClearMSGAlert();
        }
        else {
            $scope.ClearButtonClicked();
        }


    }

    $("#SiteDetailsTable tr").click(function () {
        var selected = $(this).hasClass("highlight");
        $("#SiteDetailsTable tr").removeClass("highlight");
        if (!selected)
            $(this).addClass("highlight");
    });

    $scope.ValidateAndResreve = function () {
        switch ($scope.FormValidateTransactionResreve()) {
            case 0:
                $scope.ReserveTransActionsCheck();
                break;
            case 1:
                $scope.MSGAlert("",
                    "Please Select a Bank Account !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 2:
                $scope.MSGAlert("",
                    "Please Select a Site !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 3:
                $scope.MSGAlert("",
                    "Please Select a Payment Mode !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 4:
                $scope.MSGAlert("",
                    "Please Select a Transaction Type !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 5:
                $scope.MSGAlert("",
                    "Please Select a RSL Period !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 6:
                $scope.MSGAlert("",
                    "Please Select Start Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 7:
                $scope.MSGAlert("",
                    "Please Select End Date !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 8:
                $scope.MSGAlert("",
                    "Invalid Date Range !",
                    false,
                    "red",
                    "btn-red");
                break;
            case 9:
                $scope.MSGAlert("",
                    "Invalid Amount Range !",
                    false,
                    "red",
                    "btn-red");
                break;
           
        }
    }

    $scope.FormValidateTransactionResreve = function () {

        if ($scope.CurrentUserEmployeeType == "Tresury") {


            if ($scope.SelectedAccount == null) {
                return 1;
            }
            if ($scope.SelectedSite == null) {
                return 2;
            }
            if ($scope.SelectedMode == null) {
                return 3;
            }
            if ($scope.SelectedTransType == null) {
                return 4;
            }
            if ($scope.selectedRslPeriod == null) {
                return 5;
            }
            return 0;
        }
        if ($scope.CurrentUserEmployeeType == "Finance") {
            if ($scope.SelectedAccount == null) {
                return 1;
            }
            if ($scope.SelectedSite == null) {
                return 2;
            }
            if ($scope.SelectedMode == null) {
                return 3;
            }
            if ($scope.SelectedTransType == null) {
                return 4;
            }
            if ($scope.StartDate == "") {
                return 6;

            }
            if ($scope.EndDate == "") {
                return 7;

            }
            if (new Date($scope.EndDate) < new Date($scope.StartDate)) {
                return 8;

            }
            if ($scope.FromAmount > $scope.ToAmount)
            {
                    return 9;

             }
            
            
            return 0;
        }
    }
    $scope.ApproveClick = function (index) {

        var TransactionEntity = $scope.TransactionMatchingEntityList[index];
        if ($scope.CurrentUserEmployeeType == "Tresury") {
            TransactionEntity.STATUS = 130;
        }
        else if ($scope.CurrentUserEmployeeType == "Finance") {
            TransactionEntity.STATUS = 140;
        }
    }

    $scope.setClickedRow = function (index) {

        $scope.selectedRow = index;
    }

    $scope.UnmatchClick = function (index) {
        var TransactionEntity = $scope.TransactionMatchingEntityList[index];
        if ($scope.CurrentUserEmployeeType == "Tresury") {
            if (TransactionEntity.STATUS == 10 || TransactionEntity.STATUS == 15 || TransactionEntity.STATUS == 410 || TransactionEntity.STATUS == 415 || TransactionEntity.STATUS == 205 || TransactionEntity.STATUS == 210 || TransactionEntity.STATUS == 420 || TransactionEntity.STATUS == 425) {
                TransactionEntity.STATUS = 135;
            }
            else if (TransactionEntity.STATUS == 30 || TransactionEntity.STATUS == 35 || TransactionEntity.STATUS == 270 || TransactionEntity.STATUS == 275) {
                TransactionEntity.STATUS = 305;
            }
            else if (TransactionEntity.STATUS == 50 || TransactionEntity.STATUS == 260 || TransactionEntity.STATUS == 85 || TransactionEntity.STATUS == 265) {

                TransactionEntity.STATUS = 310;
            }
            else if (TransactionEntity.STATUS == 65 || TransactionEntity.STATUS == 70 || TransactionEntity.STATUS == 75 || TransactionEntity.STATUS == 165 || TransactionEntity.STATUS == 170 || TransactionEntity.STATUS == 175 || TransactionEntity.STATUS == 220 || TransactionEntity.STATUS == 225 || TransactionEntity.STATUS == 230 || TransactionEntity.STATUS == 235 || TransactionEntity.STATUS == 240 || TransactionEntity.STATUS == 245) {

                TransactionEntity.STATUS = 315;
            }
            else if (TransactionEntity.STATUS == 150 || TransactionEntity.STATUS == 350 || TransactionEntity.STATUS == 355 || TransactionEntity.STATUS == 360) {

                TransactionEntity.STATUS = 320;
            }
            else if (TransactionEntity.STATUS == 20 || TransactionEntity.STATUS == 40 || TransactionEntity.STATUS == 55 || TransactionEntity.STATUS == 80) {

                TransactionEntity.STATUS = 325;
            }
            else if (TransactionEntity.STATUS == 510) {

                TransactionEntity.STATUS = 505;
            }
            else if (TransactionEntity.STATUS == 130) {

                TransactionEntity.STATUS = 515;
                TransactionEntity.StatementID = 0;
            }
        }
        else if ($scope.CurrentUserEmployeeType == "Finance") {
            if (TransactionEntity.STATUS == 10 || TransactionEntity.STATUS == 15 || TransactionEntity.STATUS == 410 || TransactionEntity.STATUS == 415 || TransactionEntity.STATUS == 205 || TransactionEntity.STATUS == 210 || TransactionEntity.STATUS == 420 || TransactionEntity.STATUS == 425 || TransactionEntity.STATUS == 640 || TransactionEntity.STATUS == 645 || TransactionEntity.STATUS == 650 || TransactionEntity.STATUS == 655) {
                TransactionEntity.STATUS = 600;
            }
            else if (TransactionEntity.STATUS == 30 || TransactionEntity.STATUS == 35 || TransactionEntity.STATUS == 270 || TransactionEntity.STATUS == 275 || TransactionEntity.STATUS == 690 || TransactionEntity.STATUS == 695) {
                TransactionEntity.STATUS = 605;
            }
            else if (TransactionEntity.STATUS == 50 || TransactionEntity.STATUS == 260 || TransactionEntity.STATUS == 85 || TransactionEntity.STATUS == 265 || TransactionEntity.STATUS == 700 || TransactionEntity.STATUS == 705) {

                TransactionEntity.STATUS = 610;
            }
            else if (TransactionEntity.STATUS == 65 || TransactionEntity.STATUS == 70 || TransactionEntity.STATUS == 75 || TransactionEntity.STATUS == 165 || TransactionEntity.STATUS == 170 || TransactionEntity.STATUS == 175 || TransactionEntity.STATUS == 220 || TransactionEntity.STATUS == 225 || TransactionEntity.STATUS == 230 || TransactionEntity.STATUS == 235 || TransactionEntity.STATUS == 240 || TransactionEntity.STATUS == 245 || TransactionEntity.STATUS == 660 || TransactionEntity.STATUS == 665 || TransactionEntity.STATUS == 670 || TransactionEntity.STATUS == 675 || TransactionEntity.STATUS == 680 || TransactionEntity.STATUS == 685) {

                TransactionEntity.STATUS = 615;
            }
            else if (TransactionEntity.STATUS == 20 || TransactionEntity.STATUS == 40 || TransactionEntity.STATUS == 55 || TransactionEntity.STATUS == 80) {

                TransactionEntity.STATUS = 525;
            }
            else if (TransactionEntity.STATUS == 150 || TransactionEntity.STATUS == 350 || TransactionEntity.STATUS == 355 || TransactionEntity.STATUS == 360 || TransactionEntity.STATUS == 710 || TransactionEntity.STATUS == 715 || TransactionEntity.STATUS == 720 || TransactionEntity.STATUS == 725) {

                TransactionEntity.STATUS = 620;
            }
            else if (TransactionEntity.STATUS == 510 || TransactionEntity.STATUS == 625) {

                TransactionEntity.STATUS = 630;
            }
            else if (TransactionEntity.STATUS == 140) {

                TransactionEntity.STATUS = 515;
                TransactionEntity.StatementID = 0;
            }

        }
    }
    $scope.FindClick = function (index) {
        var TransactionEntity = $scope.TransactionMatchingEntityList[index];
        $scope.GetSuggestedTransList(TransactionEntity.AMOUNT, TransactionEntity.DOCUMENTNO, index);

    }

    $scope.ViewDoc = function (index) {
        $scope.showDocImage = "";
        var SAmount = 0;
        var SdocNo = "";
        var Smode = "";
        var TransactionDocEntity = $scope.TransactionMatchingEntityList[index];
        var curDocnNo = TransactionDocEntity.DOCUMENTNO;
        var newDocNo = TransactionDocEntity.NEWDOCUMENTNO;
        var Amount = TransactionDocEntity.AMOUNT;
        var NewAmount = TransactionDocEntity.NEWAMOUNT;
        var mode = $scope.SelectedMode.NAME;
       
        if (newDocNo == "" || newDocNo == null) {
            SdocNo = curDocnNo;
        }
        else {
            SdocNo = newDocNo;
        }

        if (NewAmount == "" || NewAmount == 0) {
            SAmount = Amount;
        }
        else {
            SAmount = NewAmount;
        }
      
        $scope.GetInquiryDocs(SdocNo, SAmount, mode);
    }
    $scope.GetInquiryDocs = function (SdocNo, SAmount, mode) {
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DocInquiry/RetrieveDocumentsAsync",
            dataType: 'json',
            data: { RslPeriodId: "", Source: mode, DocumentNo: SdocNo, StartDate: "", EndDate: "", Amount: SAmount },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.DocumentInquiryList = [];
            $scope.DocumentInquiryList = response.data;
            $scope.showDocImage = null;
        });
        post.error(function (data, status) {
            $scope.MSGAlert("",
                "Submit Failed !",
                false,
                "red",
                "btn-red");
        });

    }


    $scope.SelectTransaction = function (index) {
        var transActionChange = $scope.MatchingTransactionList[index];
        var transactionMatchEntity = $scope.TransactionMatchingEntityList[transActionChange.rawIndex];
        transactionMatchEntity.NEWDOCUMENTNO = transActionChange.DOCUMENTNO;
        transactionMatchEntity.NEWAMOUNT = transActionChange.AMOUNT;
        transactionMatchEntity.SelectedTransBank = transActionChange.SelectedBank;
        transactionMatchEntity.StatementID = transActionChange.StatementiD;
        if ($scope.CurrentUserEmployeeType == "Tresury") {
            transactionMatchEntity.STATUS = 130;
        }
        else if ($scope.CurrentUserEmployeeType == "Finance") {
            transactionMatchEntity.STATUS = 140;
        }
        $('#TransactionModel').modal('hide');
    }

    $scope.RemoveImage = function (index) {
        $scope.DocImages = $scope.DocImages;
        var ImageDetail = $scope.ItemImages[index];
        var image = ImageDetail.Image;
        var reconDetailId = ImageDetail.ReconDedailId;
        //var index = indexOfObjectArray(image, reconDetailId);
        //var index = $scope.DocImages.map(function (o) { return o.Image + o.ReconDedailId }).indexOf(image + ReconDedailId)
        var DocIndex = $scope.DocImages.findIndex(x => x.Image == image);
        $scope.ItemImages.splice(index, 1);
        $scope.DocImages.splice(DocIndex, 1);
        var ReconcileItem = $filter('filter')($scope.TransactionMatchingEntityList, { ReconcileGLId: reconDetailId });
        var reconIndex = ReconcileItem[0].ImageList.findIndex(x => x.Image == image);
        ReconcileItem[0].ImageList.splice(reconIndex, 1);

    }

    $scope.ShowDocImage = function (index) {
        $scope.showDocImage = "";
        var docItem = $scope.DocumentInquiryList[index];
        var rootUrl = docItem.rootUrl;
        var imageUrl = docItem.documentUrl;
        $scope.showDocImage = rootUrl + imageUrl;
         $scope.resetImage();
    }

    $scope.CaptureClick = function (index) {

        var ReconItem = $scope.TransactionMatchingEntityList[index];
        $scope.ReconDetailId = ReconItem.ReconcileGLId;
        $scope.ItemImages = $filter('filter')($scope.DocImages, { ReconDedailId: $scope.ReconDetailId });
    }
    $scope.ShowImage = function (image) {

        $scope.showImage = image;
    }

    $scope.GetSuggestedTransList = function (amount, docNo, index) {


        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/GetSuggestedTransList",
            dataType: 'json',
            data: { Amount: amount, DocumentNo: docNo, Index: index, PaymentModeId: $scope.SelectedMode.ID },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            //change goes here
            $scope.TransactionMatchingEntityList
            $scope.MatchingTransactionFullList = [];
            $scope.MatchingTransactionFullList = response.data;
            for (var i = 0; i < $scope.TransactionMatchingEntityList.length; i++) {
                var removeItem = $scope.TransactionMatchingEntityList[i].StatementID;
                if (removeItem != 0) {
                    //var RemoveIndex = $filter('filter')($scope.MatchingTransactionFullList, { StatementiD: removeItem })
                    //$scope.MatchingTransactionFullList = $filter('filter')($scope.MatchingTransactionFullList, { StatementiD: removeItem })
                    $scope.MatchingTransactionFullList = $filter('filter')($scope.MatchingTransactionFullList, function (value, index) { return value.StatementiD !== removeItem; });
                }
            }
            $scope.MatchingTransactionList = [];
            $scope.MatchingTransactionList = $scope.MatchingTransactionFullList;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.ReserveTransActions = function () {
        if ($scope.EmployeeType == "Tresury") {
            $scope.TotalAmount = 0.0;
            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "TransactionMatching/ReserveTransActions",
                dataType: 'json',
                data: { BankId: $scope.SelectedAccount.ID, SiteId: $scope.SelectedSite.ID, ModeId: $scope.SelectedMode.ID, RslPeriodId: $scope.selectedRslPeriod.ID, TransType: $scope.SelectedTransType.type, StartDate: $scope.StartDate, EndDate: $scope.EndDate, FromAmount:0, ToAmount:0 },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                var tot = 0;
                $scope.TransactionMatchingEntityList = [];
                $scope.TransactionMatchingEntityList = response.data;
                if ($scope.TransactionMatchingEntityList.length > 0) {
                    for (var i = 0; i < $scope.TransactionMatchingEntityList.length; i++) {
                        $scope.TotalAmount = $scope.TotalAmount + $scope.TransactionMatchingEntityList[i].AMOUNT;
                    }
                    $scope.DisableProcess = false;
                    $scope.Submitted = false;
                    $scope.disableParam = true;
                }
                else {
                    $scope.DisableProcess = true;
                    $scope.disableParam = false;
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
        else if ($scope.EmployeeType == "Finance") {

            if ($scope.FromAmount == "" || $scope.FromAmount == null) {
                $scope.FromAmount = 0;
            }
            if ($scope.ToAmount == "" || $scope.ToAmount == null) {
                $scope.ToAmount = 0;
            }
            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "TransactionMatching/ReserveTransActions",
                dataType: 'json',
                data: { BankId: $scope.SelectedAccount.ID, SiteId: $scope.SelectedSite.ID, ModeId: $scope.SelectedMode.ID, RslPeriodId: 0, TransType: $scope.SelectedTransType.type, StartDate: $scope.StartDate, EndDate: $scope.EndDate, FromAmount: $scope.FromAmount, ToAmount: $scope.ToAmount },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                $scope.TransactionMatchingEntityList = [];
                $scope.TransactionMatchingEntityList = response.data;
                if ($scope.TransactionMatchingEntityList.length > 0) {
                    for (var i = 0; i < $scope.TransactionMatchingEntityList.length; i++) {
                        $scope.TotalAmount = $scope.TotalAmount + $scope.TransactionMatchingEntityList[i].AMOUNT;
                    }
                    $scope.DisableProcess = false;
                    $scope.Submitted = false;
                    $scope.disableParam = true;
                }
                else {
                    $scope.DisableProcess = true;
                    $scope.disableParam = false;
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
    $scope.ValidateAndProcess = function () {
        $scope.SelectedMatchingList = $filter('filter')($scope.TransactionMatchingEntityList, { IsSelected: true });
        if ($filter('filter')($scope.TransactionMatchingEntityList, { IsSelected: true }).length === 0) {
            $scope.MSGAlert("",
                "Please Select Transaction(s) to Process !",
                false,
                "red",
                "btn-red");

        }
        else 
        {
          
                  var hasInvalidUnderRemittance = $scope.SelectedMatchingList.some(function (item) {
                   return item.UNDERREMITANCESTATUS === true &&
                       item.SelectedReason == null;
                    });

                 var hasInvalidAmountDifference = $scope.SelectedMatchingList.some(function (item) {
                 var amount = Number(item.AMOUNT);
                 var newAmount = Number(item.NEWAMOUNT);

                  return newAmount !== 0 &&
                 Math.abs(amount - newAmount) >= 5;
                  });

                if (hasInvalidUnderRemittance) {
             $scope.MSGAlert("",
                             "Please Check Under Remittance Transactions !",
                             false,
                             "red",
                            "btn-red");
                     }
               else if (hasInvalidAmountDifference) {
                         $scope.MSGAlert("",
                        "Amount difference cannot be 5 or more !",
                        false,
                       "red",
                       "btn-red");
                    }
                    else {
                          $scope.ProcessTransActions();
                         }
        }

    }

    $scope.ProcessTransActions = function () {
        $scope.Submitted = true;
        $scope.FilterdTransList = $filter('filter')($scope.TransactionMatchingEntityList, { IsSelected: true });
        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "TransactionMatching/ProcessTransActions",
            dataType: 'json',
            data: { TransactioList: $scope.FilterdTransList },
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            if (response.data == true) {
                $scope.Submitted = false;
                $scope.DisableProcess = true;
                $scope.disableParam = false;
                $scope.MSGAlert("",
                    "Successfully Processed !",
                    false,
                    "green",
                    "btn-green");

                $scope.Submitted = false;
                $scope.TransactionMatchingEntityList = [];
                $scope.TotalAmount = 0.0;
            }
            else {
                $scope.Submitted = false;
                $scope.TotalAmount = 0.0;
                $scope.MSGAlert("",
                    "Process Unsuccessfull !",
                    false,
                    "red",
                    "btn-red");
            }

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
            $scope.TotalAmount = 0.0;
            $scope.MSGAlert("",
                "Process Unsuccessfull !",
                false,
                "red",
                "btn-red");
        });
    }

    $scope.ResreveButtonClicked = function () {
        if ($scope.TransactionMatchingEntityList.length > 0) {
            $scope.ReserveMSGAlert();
        }
        else {
            $scope.ValidateAndResreve();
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

    $scope.ReserveMSGAlert = function () {
        $ngConfirm({
            title: '',
            icon: 'fa fa-info-circle',
            theme: 'material',
            content: 'Are you sure you want to reserve data ?',
            animation: 'RotateXR',
            type: 'red',
            closeAnimation: 'scale',
            buttons: {
                Yes: {
                    btnClass: 'btn-red',
                    action: function () {
                        $scope.ValidateAndResreve();
                        return true;
                    }
                },
                No: {
                    btnClass: 'btn-green',
                    action: function () {

                        return true;
                    }
                }
            }
        });
    };

    $scope.ClearMSGAlert = function () {
        $ngConfirm({
            title: '',
            icon: 'fa fa-info-circle',
            theme: 'material',
            content: 'Are you sure you want to clear data ?',
            animation: 'RotateXR',
            type: 'red',
            closeAnimation: 'scale',
            buttons: {
                Yes: {
                    btnClass: 'btn-red',
                    action: function () {
                        $scope.ClearButtonClicked();
                        return true;
                    }
                },
                No: {
                    btnClass: 'btn-green',
                    action: function () {

                        return true;
                    }
                }
            }
        });
    };

    init();

    var _video = null,
        patData = null;

    $scope.patOpts = { x: 0, y: 0, w: 25, h: 25 };

    // Setup a channel to receive a video property
    // with a reference to the video element
    // See the HTML binding in main.html
    $scope.channel = {};

    $scope.webcamError = false;
    $scope.onError = function (err) {
        $scope.$apply(
            function () {
                $scope.webcamError = err;
            }
        );
    };

    $scope.onSuccess = function () {
        // The video element contains the captured camera data
        _video = $scope.channel.video;
        $scope.$apply(function () {
            $scope.patOpts.w = _video.width;
            $scope.patOpts.h = _video.height;
            //$scope.showDemos = true;
        });
    };

    $scope.onStream = function (stream) {
        // You could do something manually with the stream.
    };

    $scope.makeSnapshot = function () {
        if (_video) {
            var patCanvas = document.querySelector('#snapshot');
            if (!patCanvas) return;

            patCanvas.width = _video.width;
            patCanvas.height = _video.height;
            var ctxPat = patCanvas.getContext('2d');

            var idata = getVideoData($scope.patOpts.x, $scope.patOpts.y, $scope.patOpts.w, $scope.patOpts.h);
            ctxPat.putImageData(idata, 0, 0);

            sendSnapshotToServer(patCanvas.toDataURL());

            patData = idata;
        }
    };

    /**
     * Redirect the browser to the URL given.
     * Used to download the image by passing a dataURL string
     */
    $scope.downloadSnapshot = function downloadSnapshot(dataURL) {
        window.location.href = dataURL;
    };

    var getVideoData = function getVideoData(x, y, w, h) {
        var hiddenCanvas = document.createElement('canvas');
        hiddenCanvas.width = _video.width;
        hiddenCanvas.height = _video.height;
        var ctx = hiddenCanvas.getContext('2d');
        ctx.drawImage(_video, 0, 0, _video.width, _video.height);
        return ctx.getImageData(x, y, w, h);
    };

    /**
     * This function could be used to send the image data
     * to a backend server that expects base64 encoded images.
     *
     * In this example, we simply store it in the scope for display.
     */
    var sendSnapshotToServer = function sendSnapshotToServer(imgBase64) {
        $scope.DocImages.push({ 'ReconDedailId': $scope.ReconDetailId, 'done': false, 'Image': imgBase64, 'done': false })
        $scope.ItemImages.push({ 'ReconDedailId': $scope.ReconDetailId, 'done': false, 'Image': imgBase64, 'done': false })
        var ReconcileItem = $filter('filter')($scope.TransactionMatchingEntityList, { ReconcileGLId: $scope.ReconDetailId });
        ReconcileItem[0].ImageList = $scope.ItemImages;
    };
});