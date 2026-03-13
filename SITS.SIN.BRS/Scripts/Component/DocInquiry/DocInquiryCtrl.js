app.controller('DocInquiryCtrl', function ($scope, $http, $window, $location, $ngConfirm, $interval, $timeout, $filter) {


    $scope.Submitted = false;
    $scope.SourceList = [{ id: 1, type: "Cheque" }, { id: 2, type: "Bank Slip" }, { id: 3, type: "Cheque Slip" }, { id: 4, type: "Credit Card" }, { id: 5, type: "Credit Card Settlement" }, { id: 6, type: "Western Union" }, { id: 7, type: "Settlement" }, { id: 8, type: "Others" }];
    $scope.SelectedSource = null;
    $scope.DocumentNo = "";
    $scope.SelectedAccount = null;
    $scope.selectedRslPeriod = null;
    $scope.StartDate = "";
    $scope.EndDate = "";
    $scope.DocumentInquiryList = [];
    $scope.Amount = 0;
    $scope.SelectedSite = null;
$scope.zoomLevel = 1;
$scope.rotation = 0;
$scope.isDragging = false;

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
            $scope.GetActiveRslPeriodList();
            $scope.GetActiveSiteList();
        });
        post.error(function (data, status) {

        });


    };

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

    $scope.ClearButtonClicked = function () {

        $scope.SelectedSource = null;
        $scope.DocumentNo = "";
        $scope.SelectedAccount = null;
        $scope.StartDate = "";
        $scope.EndDate = "";
        $scope.TransactionInquiryList = [];
        $scope.Amount = 0;
    }
    $scope.RSLPeriodChange = function () {
        if ($scope.selectedRslPeriod != null) {
            $scope.StartDate = "";
            $scope.EndDate = "";
        }
    }

    $scope.GetActiveSiteList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DocInquiry/GetActiveSiteList",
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


    $scope.GetActiveRslPeriodList = function () {

        var post = $http({
            method: "POST",
            url: WebApiBaseUri + "DocInquiry/GetAllRslPeriods",
            dataType: 'json',
            data: {},
            headers: { "Content-Type": "application/json" }
        });
        post.then(function (response) {
            $scope.RSLPeriodList = [];
            $scope.RSLPeriodList = response.data;

        });
        post.error(function (data, status) {
            $scope.Submitted = false;
        });

    }

    $scope.ShowImage = function (index) {
        var docItem = $scope.DocumentInquiryList[index];
        var rootUrl = docItem.rootUrl;
        var imageUrl = docItem.documentUrl;
        $scope.showImage = rootUrl + imageUrl;
    }

    $scope.ValidateAndProcess = function () {

        var rslId = "";
        var sourceType = "";
         if ($scope.selectedRslPeriod == null && $scope.StartDate == "" && $scope.EndDate == "") {
            $scope.MSGAlert("",
                "Please Select RSL Period or Date Range !",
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
          

            if ($scope.Amount == "" || $scope.Amount == null) {
                $scope.Amount = 0;
             }
            if ($scope.selectedRslPeriod == null) {
                rslId = 0;
            }
            else {
                rslId = $scope.selectedRslPeriod.ID;
            }
            if ($scope.SelectedSource == null) {
                sourceType = "";
            }
            else {
                sourceType = $scope.SelectedSource.type;
            }
            $scope.Submitted = true;
            var post = $http({
                method: "POST",
                url: WebApiBaseUri + "DocInquiry/RetrieveDocumentsAsync",
                dataType: 'json',
                data: { RslPeriodId: rslId, Source: sourceType, DocumentNo: $scope.DocumentNo, StartDate: $scope.StartDate, EndDate: $scope.EndDate, Amount: $scope.Amount },
                headers: { "Content-Type": "application/json" }
            });
            post.then(function (response) {
                $scope.Submitted = false;
                var tot = 0;
                $scope.DocumentInquiryList = [];
                if ($scope.SelectedSite == null) {
                    $scope.DocumentInquiryList = response.data;
                }
                else
                {
                    $scope.DocumentInquiryList = $filter('filter')(response.data, { branchCode: $scope.SelectedSite.SITECODE });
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